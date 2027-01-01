using System;
using System.IO;
using System.Linq;
using System.Threading;
using Broiler.Native.Linux.OpenGL;
using static Broiler.Native.OpenGLES.EglConstants;
using static Broiler.Native.OpenGLES.GlesConstants;

namespace Broiler.Native.OpenGLES.Tests;

/// <summary>Displays, contexts, fences and shared pictures with the driver of the system.</summary>
internal sealed class EglTests(GlesLibrary library, EglDisplay display)
{
    public (string Name, Action Run)[] All =>
    [
        ("a display says what it is", Display),
        ("the same code makes contexts of both kinds", BothKinds),
        ("a display belongs to a screen", Screen),
        ("a context draws to a surface outside the screen", Surface),
        ("EGL says what is wrong", Errors),
        ("a thread gives its context back", Threads),
        ("a fence of one context is waited for in another", Fence),
        ("two contexts share a picture", Image),
        ("the driver can come from a folder", Folder),
    ];

    /// <summary>EGL only offers configurations for windows unless it is asked for others.</summary>
    private static ReadOnlySpan<int> AnyConfig => [EGL_RENDERABLE_TYPE, EGL_OPENGL_ES3_BIT, EGL_SURFACE_TYPE, EGL_PBUFFER_BIT];

    private void Display()
    {
        Check.That(display.Handle != 0 && display.Version >= new Version(1, 4), $"EGL {display.Version} is too old.");
        Check.That(display.QueryString(EGL_VERSION)!.StartsWith(display.Version.ToString(), StringComparison.Ordinal), "eglInitialize and EGL_VERSION differ.");
        Check.That(display.QueryString(EGL_CLIENT_APIS)!.Contains("OpenGL_ES", StringComparison.Ordinal), "There is no OpenGL ES.");
        Check.That(display.Extensions.Contains("EGL_KHR_surfaceless_context"), "The names of the extensions are missing.");
        Check.That(library.Egl.ClientExtensions.Contains("EGL_EXT_platform_base"), "The names of EGL's own extensions are missing.");
        Check.That(display.ChooseConfig(AnyConfig, [], out int count) && count > 0, "There is no configuration.");
        var configs = new nint[count];
        Check.That(display.ChooseConfig(AnyConfig, configs, out int written) && written == count && !configs.Contains(0), "The list of configurations has gaps.");
        Check.That(display.GetConfigAttrib(configs[0], EGL_CONFIG_ID, out int id) && id > 0, "A configuration has no number.");
    }

    private void BothKinds()
    {
        foreach (bool isDesktop in new[] { false, true })
        {
            using var context = new TestContext(library, display, isDesktop);
            Check.Same((uint)(isDesktop ? EGL_OPENGL_API : EGL_OPENGL_ES_API), library.Egl.QueryAPI(), "The interface");
            Check.Same(context.Handle, library.Egl.GetCurrentContext(), "The current context");
            Check.Same(display.Handle, library.Egl.GetCurrentDisplay(), "The current display");
            Check.Same(isDesktop, context.Gl.IsDesktop, "The kind of the context");
            Check.Same(GL_NO_ERROR, context.Gl.GetError(), "The error");
            if (!TestContext.CanBeRobust(display))
            {
                Console.WriteLine("  not tested: the driver cannot create robust contexts");
                continue;
            }

            Check.That(context.Gl.HasRobustness, "The context does not report a reset.");
            var values = new int[1];
            context.Gl.GetIntegerv(0x90F3, values); // GL_CONTEXT_ROBUST_ACCESS
            Check.Same(1, values[0], "Robust access");
            context.Gl.GetIntegerv(0x8256, values); // GL_RESET_NOTIFICATION_STRATEGY
            Check.Same(0x8252, values[0], "The strategy, GL_LOSE_CONTEXT_ON_RESET,");
            Check.Same(GL_NO_ERROR, context.Gl.GetError(), "The error");
        }

        Check.Same(0, library.Egl.GetCurrentContext(), "The context after the end");
    }

    private void Screen()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DISPLAY")))
        {
            Console.WriteLine("  not tested: there is no X11 server");
            return;
        }

        nint connection = LinuxX11Native.OpenDisplay(0);
        Check.That(connection != 0, "The X11 server does not answer.");
        foreach (EglDisplay screen in new[] { library.Egl.OpenPlatformDisplay(EGL_PLATFORM_X11_KHR, connection), library.Egl.OpenDisplay(connection) })
        {
            using var context = new TestContext(library, screen, isDesktop: false, surfaceSize: [4, 4]);
            Check.Same(GL_NO_ERROR, context.Gl.GetError(), "The error");
        }

        // The driver keeps the connection, so it stays open.
    }

    private void Surface()
    {
        using var context = new TestContext(library, display, isDesktop: false, surfaceSize: [16, 8]);
        Check.Same(context.Surface, library.Egl.GetCurrentSurface(EGL_DRAW), "The surface to draw to");
        Check.Same(context.Surface, library.Egl.GetCurrentSurface(EGL_READ), "The surface to read from");
        var viewport = new int[4];
        context.Gl.GetIntegerv(GL_VIEWPORT, viewport);
        Check.Same([0, 0, 16, 8], viewport, "The viewport");
        context.Gl.ClearColor(0, 1, 0, 1);
        context.Gl.Clear(GL_COLOR_BUFFER_BIT);
        var pixel = new byte[4];
        context.Gl.ReadPixels(15, 7, 1, 1, GL_RGBA, GL_UNSIGNED_BYTE, pixel);
        Check.Same([0, 255, 0, 255], pixel, "The last pixel");
    }

    private void Errors()
    {
        library.Egl.BindAPI(EGL_OPENGL_ES_API);
        var configs = new nint[1];
        display.ChooseConfig(AnyConfig, configs, out _);
        Check.Same(EGL_SUCCESS, library.Egl.GetError(), "The error");
        Check.Same(0, display.CreateContext(configs[0], 0, [EGL_RED_SIZE, 1]), "A context with a wrong attribute");
        Check.Same(EGL_BAD_ATTRIBUTE, library.Egl.GetError(), "The error");
        Check.That(!display.DestroySurface(0) && library.Egl.GetError() == EGL_BAD_SURFACE, "No surface was destroyed.");
        Check.Fails<ArgumentException>(() => display.CreateContext(configs[0], 0, [EGL_CONTEXT_MAJOR_VERSION]), "followed by its value");
        Check.Fails<GlesException>(() => library.Egl.OpenPlatformDisplay(0x1234), "found no display", "0x3");
    }

    private void Threads()
    {
        using var context = new TestContext(library, display, isDesktop: false);
        bool wasRefused = false;
        bool worked = false;
        Run(() => wasRefused = !display.MakeCurrent(0, 0, context.Handle) && library.Egl.GetError() == EGL_BAD_ACCESS && library.Egl.ReleaseThread());
        Check.That(wasRefused, "A context was current on two threads.");
        display.MakeCurrent(0, 0, 0);
        Run(() =>
        {
            context.MakeCurrent();
            worked = context.Gl.GetError() == GL_NO_ERROR && library.Egl.ReleaseThread() && library.Egl.GetCurrentContext() == 0;
        });
        Check.That(worked, "The context did not work on another thread.");
        context.MakeCurrent();

        static void Run(ThreadStart action)
        {
            var thread = new Thread(action);
            thread.Start();
            thread.Join();
        }
    }

    private void Fence()
    {
        Check.That(display.HasSync, "The driver has no fences.");
        using var reader = new TestContext(library, display, isDesktop: true);
        using var writer = new TestContext(library, display, isDesktop: false);
        nint fence = display.CreateSync(EGL_SYNC_FENCE);
        Check.That(fence != 0, "There is no fence.");
        writer.Gl.Flush();
        reader.MakeCurrent();
        Check.That(display.WaitSync(fence), "The driver does not wait.");
        reader.Gl.Finish();
        Check.Same(EGL_CONDITION_SATISFIED, display.ClientWaitSync(fence, EGL_SYNC_FLUSH_COMMANDS_BIT, EGL_FOREVER), "The end of the wait");
        Check.That(display.DestroySync(fence), "The fence is still there.");
    }

    private void Image()
    {
        Check.That(display.HasImages, "The driver has no shared pictures.");
        using var painter = new TestContext(library, display, isDesktop: false);
        uint texture = NewTexture(painter.Gl);
        painter.Gl.TexStorage2D(GL_TEXTURE_2D, 1, GL_RGBA8, 2, 2);
        painter.Gl.TexSubImage2D(GL_TEXTURE_2D, 0, 0, 0, 2, 2, GL_RGBA, GL_UNSIGNED_BYTE, [.. Enumerable.Range(1, 16).Select(value => (byte)value)]);
        nint image = display.CreateImage(painter.Handle, EGL_GL_TEXTURE_2D, (nint)texture, [EGL_GL_TEXTURE_LEVEL, 0, EGL_IMAGE_PRESERVED, 1]);
        Check.That(image != 0, $"There is no picture (EGL error 0x{library.Egl.GetError():X}).");
        painter.Gl.Finish();

        // A second context of OpenGL ES takes it as a texture and as a renderbuffer, one of desktop OpenGL as storage.
        using (var other = new TestContext(library, display, isDesktop: false))
        {
            GlesFunctions gl = other.Gl;
            Check.That(gl.HasEglImage, "OpenGL ES cannot take the picture.");
            Check.Same([1, 2, 3, 4], FirstPixel(gl, () =>
            {
                uint shared = NewTexture(gl);
                gl.EGLImageTargetTexture2DOES(GL_TEXTURE_2D, image);
                gl.FramebufferTexture2D(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, GL_TEXTURE_2D, shared, 0);
            }), "The first pixel of the texture");
            Check.Same([1, 2, 3, 4], FirstPixel(gl, () =>
            {
                var buffer = new uint[1];
                gl.GenRenderbuffers(buffer);
                gl.BindRenderbuffer(GL_RENDERBUFFER, buffer[0]);
                gl.EGLImageTargetRenderbufferStorageOES(GL_RENDERBUFFER, image);
                gl.FramebufferRenderbuffer(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, GL_RENDERBUFFER, buffer[0]);
            }), "The first pixel of the renderbuffer");
        }

        using (var desktop = new TestContext(library, display, isDesktop: true))
        {
            GlesFunctions gl = desktop.Gl;
            Check.That(gl.HasEglImageStorage, "Desktop OpenGL cannot take the picture.");
            Check.Same([1, 2, 3, 4], FirstPixel(gl, () =>
            {
                uint shared = NewTexture(gl);
                gl.EGLImageTargetTexStorageEXT(GL_TEXTURE_2D, image);
                gl.FramebufferTexture2D(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, GL_TEXTURE_2D, shared, 0);
            }), "The first pixel on the desktop");
        }

        painter.MakeCurrent();
        Check.That(display.DestroyImage(image), "The picture is still there.");

        static uint NewTexture(GlesFunctions gl)
        {
            var texture = new uint[1];
            gl.GenTextures(texture);
            gl.BindTexture(GL_TEXTURE_2D, texture[0]);
            return texture[0];
        }

        static byte[] FirstPixel(GlesFunctions gl, Action attach)
        {
            var framebuffer = new uint[1];
            gl.GenFramebuffers(framebuffer);
            gl.BindFramebuffer(GL_FRAMEBUFFER, framebuffer[0]);
            attach();
            Check.Same(GL_FRAMEBUFFER_COMPLETE, gl.CheckFramebufferStatus(GL_FRAMEBUFFER), "The framebuffer");
            var pixel = new byte[4];
            gl.ReadPixels(0, 0, 1, 1, GL_RGBA, GL_UNSIGNED_BYTE, pixel);
            Check.Same(GL_NO_ERROR, gl.GetError(), "The error");
            return pixel;
        }
    }

    /// <summary>Copies the library of the system somewhere else and loads it from there.</summary>
    private void Folder()
    {
        string original = File.ReadLines("/proc/self/maps").Select(line => line[(line.LastIndexOf(' ') + 1)..])
            .First(path => Path.GetFileName(path).StartsWith("libEGL.so", StringComparison.Ordinal));
        string folder = Directory.CreateTempSubdirectory("broiler-driver-").FullName;
        try
        {
            File.Copy(original, Path.Combine(folder, "libEGL.so.1"));
            GlesLibrary copy = GlesLibrary.OpenFrom(folder);

            // Both copies talk to the same driver, and the driver remembers which interface was bound last. The
            // copy does not hear of that, so the original has to leave it as the copy believes it to be.
            library.Egl.BindAPI(EGL_OPENGL_ES_API);
            using (var context = new TestContext(copy, copy.Egl.OpenPlatformDisplay(EGL_PLATFORM_SURFACELESS_MESA), isDesktop: false))
                Check.That(!context.Gl.IsDesktop && context.Gl.GetError() == GL_NO_ERROR, "The copy does not work.");
            Check.That(File.ReadAllText("/proc/self/maps").Contains(folder, StringComparison.Ordinal), "The library did not come from the folder.");
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
