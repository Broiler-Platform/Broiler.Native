using System;
using static Broiler.Native.OpenGLES.EglConstants;

namespace Broiler.Native.OpenGLES.Tests;

/// <summary>
/// A context without a window. One piece of code makes both kinds: only the interface that is bound, the
/// version and the profile differ.
/// </summary>
internal sealed class TestContext : IDisposable
{
    private readonly GlesLibrary _library;
    private readonly EglDisplay _display;
    private readonly nint _surface;

    /// <summary>Creates a context and makes it current.</summary>
    /// <param name="surfaceSize">The width and the height of a surface outside the screen, or nothing.</param>
    public TestContext(GlesLibrary library, EglDisplay display, bool isDesktop, int[]? surfaceSize = null)
    {
        _library = library;
        _display = display;
        Must(library.Egl.BindAPI((uint)(isDesktop ? EGL_OPENGL_API : EGL_OPENGL_ES_API)), "eglBindAPI");
        var configs = new nint[1];
        Must(display.ChooseConfig(
        [
            EGL_RENDERABLE_TYPE, isDesktop ? EGL_OPENGL_BIT : EGL_OPENGL_ES3_BIT, EGL_SURFACE_TYPE, EGL_PBUFFER_BIT,
            EGL_RED_SIZE, 8, EGL_GREEN_SIZE, 8, EGL_BLUE_SIZE, 8, EGL_ALPHA_SIZE, 8,
        ], configs, out int count) && count == 1, "eglChooseConfig");
        Config = configs[0];

        ReadOnlySpan<int> version = isDesktop
            ? [EGL_CONTEXT_MAJOR_VERSION, 4, EGL_CONTEXT_MINOR_VERSION, 3, EGL_CONTEXT_OPENGL_PROFILE_MASK, EGL_CONTEXT_OPENGL_CORE_PROFILE_BIT]
            : [EGL_CONTEXT_MAJOR_VERSION, 3, EGL_CONTEXT_MINOR_VERSION, 0];
        ReadOnlySpan<int> robustness = CanBeRobust(display)
            ? [EGL_CONTEXT_OPENGL_ROBUST_ACCESS, 1, EGL_CONTEXT_OPENGL_RESET_NOTIFICATION_STRATEGY, EGL_LOSE_CONTEXT_ON_RESET]
            : [];

        // Only a debug context has to report messages.
        Handle = display.CreateContext(Config, 0, [.. version, .. robustness, EGL_CONTEXT_OPENGL_DEBUG, 1]);
        Must(Handle != 0, "eglCreateContext");
        if (surfaceSize is not null)
        {
            _surface = display.CreatePbufferSurface(Config, [EGL_WIDTH, surfaceSize[0], EGL_HEIGHT, surfaceSize[1]]);
            Must(_surface != 0, "eglCreatePbufferSurface");
        }

        MakeCurrent();
        Gl = GlesFunctions.LoadCurrentContext(library.GetProcAddress);
    }

    /// <summary>Whether the driver can create contexts that keep to their buffers and report a reset.</summary>
    public static bool CanBeRobust(EglDisplay display) => display.Extensions.Contains("EGL_EXT_create_context_robustness");

    public nint Config { get; }

    public nint Handle { get; }

    public nint Surface => _surface;

    public GlesFunctions Gl { get; }

    public void MakeCurrent() => Must(_display.MakeCurrent(_surface, _surface, Handle), "eglMakeCurrent");

    public void Dispose()
    {
        Must(_display.MakeCurrent(0, 0, 0), "eglMakeCurrent");
        Must(_display.DestroyContext(Handle), "eglDestroyContext");
        if (_surface != 0)
            Must(_display.DestroySurface(_surface), "eglDestroySurface");
    }

    private void Must(bool isTrue, string command) => Check.That(isTrue, $"{command} failed with 0x{_library.Egl.GetError():X}.");
}
