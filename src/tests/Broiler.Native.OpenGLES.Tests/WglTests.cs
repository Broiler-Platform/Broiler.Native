using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using Broiler.Native.Windows.OpenGL;
using static Broiler.Native.OpenGLES.GlesConstants;
using static Broiler.Native.Windows.OpenGL.WglNative;

namespace Broiler.Native.OpenGLES.Tests;

/// <summary>Contexts of desktop OpenGL on Windows, from the driver of the graphics card.</summary>
internal static class WglTests
{
    public static readonly (string Name, Action<WglDisplay> Run)[] All =
    [
        ("the display says what the driver has", Display),
        ("a context has the version and the profile that were asked for", Context),
        ("the driver says what is wrong", Errors),
        ("a context works on another thread", Threads),
        ("what was current stays current", Current),
    ];

    /// <summary>
    /// Opens the display while other files named <c>opengl32.dll</c> lie on the search path. They are copies
    /// of a real library, so they would be loaded if they were found.
    /// </summary>
    public static WglDisplay OpenBetweenDecoys()
    {
        string folder = Directory.CreateTempSubdirectory("broiler-decoys-").FullName;
        string before = Environment.CurrentDirectory;
        string? path = Environment.GetEnvironmentVariable("PATH");
        string[] decoys = [Path.Combine(folder, "opengl32.dll"), Path.Combine(AppContext.BaseDirectory, "opengl32.dll")];
        try
        {
            foreach (string decoy in decoys)
                File.Copy(Path.Combine(Environment.SystemDirectory, "version.dll"), decoy, overwrite: true);
            Environment.CurrentDirectory = folder;
            Environment.SetEnvironmentVariable("PATH", $"{folder};{path}");
            return WglDisplay.Open();
        }
        finally
        {
            Environment.CurrentDirectory = before;
            Environment.SetEnvironmentVariable("PATH", path);
            using var process = Process.GetCurrentProcess();
            string[] loaded = [.. process.Modules.Cast<ProcessModule>().Select(module => module.FileName).Where(file => Path.GetFileName(file).Equals("opengl32.dll", StringComparison.OrdinalIgnoreCase))];
            foreach (string decoy in decoys)
                File.Delete(decoy);
            Directory.Delete(folder);
            Check.That(loaded.Length > 0 && loaded.All(file => file.StartsWith(Environment.SystemDirectory, StringComparison.OrdinalIgnoreCase)), $"The library came from {string.Join(" and ", loaded)}.");
        }
    }

    /// <summary>What the tests of the commands ask for: OpenGL 4.3 without what is outdated, and robust if possible.</summary>
    public static int[] Attributes(WglDisplay display)
    {
        var attributes = new List<int>
        {
            WGL_CONTEXT_MAJOR_VERSION_ARB, 4, WGL_CONTEXT_MINOR_VERSION_ARB, 3, WGL_CONTEXT_PROFILE_MASK_ARB, WGL_CONTEXT_CORE_PROFILE_BIT_ARB,
        };
        if (display.HasRobustness)
            attributes.AddRange([WGL_CONTEXT_FLAGS_ARB, WGL_CONTEXT_ROBUST_ACCESS_BIT_ARB, WGL_CONTEXT_RESET_NOTIFICATION_STRATEGY_ARB, WGL_LOSE_CONTEXT_ON_RESET_ARB]);
        return [.. attributes];
    }

    /// <summary>Runs something with a context of its own.</summary>
    public static void With(WglDisplay display, Action<GlesFunctions> run)
    {
        nint context = display.CreateContext(Attributes(display));
        try
        {
            Check.That(display.MakeCurrent(context), "wglMakeCurrent failed.");
            run(GlesFunctions.LoadCurrentContext(display.GetProcAddress));
        }
        finally
        {
            display.MakeCurrent(0);
            Check.That(display.DeleteContext(context), "wglDeleteContext failed.");
        }
    }

    private static void Display(WglDisplay display)
    {
        Check.That(display.DeviceContext != 0, "There is no device context.");
        Check.That(display.Extensions.Contains("WGL_ARB_create_context"), $"The extensions are {string.Join(" ", display.Extensions)}.");
    }

    private static void Context(WglDisplay display) => With(display, gl =>
    {
        Check.That(gl.IsDesktop && gl.Version >= new Version(4, 3), $"This is OpenGL {gl.Version}.");
        var profile = new int[1];
        gl.GetIntegerv(GL_CONTEXT_PROFILE_MASK, profile);
        Check.Same((int)GL_CONTEXT_CORE_PROFILE_BIT, profile[0], "The profile");
        if (!display.HasRobustness)
        {
            Console.WriteLine("  the driver cannot create robust contexts");
            return;
        }

        gl.GetIntegerv(0x8256, profile); // GL_RESET_NOTIFICATION_STRATEGY
        Check.Same(WGL_LOSE_CONTEXT_ON_RESET_ARB, profile[0], "The strategy");
        Check.That(gl.HasRobustness, "The context does not report a reset.");
    });

    private static void Errors(WglDisplay display)
    {
        Check.Fails<WindowsOpenGlException>(() => display.CreateContext([WGL_CONTEXT_MAJOR_VERSION_ARB, 9]), "wglCreateContextAttribsARB failed");
        Check.Fails<ArgumentException>(() => display.CreateContext([WGL_CONTEXT_MAJOR_VERSION_ARB]), "followed by its value");
        Check.Same(0, display.GetProcAddress("glThisDoesNotExist"), "The address of a command that does not exist");
        Check.That(display.GetProcAddress("glClear") != 0, "A command of OpenGL 1.1 is missing.");
        Check.That(!display.DeleteContext(0), "No context was deleted.");
    }

    private static void Threads(WglDisplay display)
    {
        nint context = display.CreateContext(Attributes(display));
        string? version = null;
        var thread = new Thread(() =>
        {
            if (!display.MakeCurrent(context))
                return;
            version = GlesFunctions.LoadCurrentContext(display.GetProcAddress).GetString(GL_VERSION);
            display.MakeCurrent(0);
        });
        thread.Start();
        thread.Join();
        Check.That(version is not null, "The context did not work on another thread.");
        Check.That(display.DeleteContext(context), "wglDeleteContext failed.");
    }

    private static void Current(WglDisplay display) => With(display, gl =>
    {
        nint context = display.GetCurrentContext();
        Check.That(context != 0, "No context is current.");
        using (WglDisplay other = WglDisplay.Open())
            Check.Same(context, display.GetCurrentContext(), "The current context");
        Check.Same(GL_NO_ERROR, gl.GetError(), "The error");
    });
}
