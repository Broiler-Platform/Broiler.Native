// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   9
// Annotated:        9/9
// Exempt:           27
// Human-reviewed:   0/9
// IP risk:          Low
// Security risk:    Critical
// Criteria:         8/8
// Resource impact:  3/10 max
// Unverified:       9
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Broiler.Native.OpenGLES;

/// <summary>
/// What EGL does without a display, and the way to one. The rest is in <see cref="EglDisplay"/>.
/// </summary>
/// <remarks>
/// The names are those of C without <c>egl</c>. Most methods answer with false or zero if they fail.
/// <see cref="GetError"/> then says why, as long as this thread makes no other call to EGL first.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; CS=9; CL=2; Fingerprint=16B230
// Hairs-Falsified-If: a field has a type other than the prototype of its function in EGL/egl.h, where EGLDisplay, EGLConfig, EGLSurface and EGLContext are void *, EGLBoolean and EGLenum are unsigned int, and EGLint is int
// Hairs-Human:        PENDING
public sealed unsafe class EglFunctions
{
    internal readonly delegate* unmanaged<nint, uint> _eglTerminate;
    internal readonly delegate* unmanaged<nint, int, byte*> _eglQueryString;
    internal readonly delegate* unmanaged<nint, int*, nint*, int, int*, uint> _eglChooseConfig;
    internal readonly delegate* unmanaged<nint, nint, int, int*, uint> _eglGetConfigAttrib;
    internal readonly delegate* unmanaged<nint, nint, nint, int*, nint> _eglCreateContext;
    internal readonly delegate* unmanaged<nint, nint, uint> _eglDestroyContext;
    internal readonly delegate* unmanaged<nint, nint, nint, nint, uint> _eglMakeCurrent;
    internal readonly delegate* unmanaged<nint, nint, int*, nint> _eglCreatePbufferSurface;
    internal readonly delegate* unmanaged<nint, nint, uint> _eglDestroySurface;
    private readonly delegate* unmanaged<int> _eglGetError;
    private readonly delegate* unmanaged<nint, nint> _eglGetDisplay;
    private readonly delegate* unmanaged<nint, int*, int*, uint> _eglInitialize;
    private readonly delegate* unmanaged<uint, uint> _eglBindAPI;
    private readonly delegate* unmanaged<uint> _eglQueryAPI;
    private readonly delegate* unmanaged<nint> _eglGetCurrentContext;
    private readonly delegate* unmanaged<nint> _eglGetCurrentDisplay;
    private readonly delegate* unmanaged<int, nint> _eglGetCurrentSurface;
    private readonly delegate* unmanaged<uint> _eglReleaseThread;
    private readonly delegate* unmanaged<byte*, nint> _eglGetProcAddress;

    // One of the two, or none. EGL 1.5 took the extension over and made the attributes wider.
    private readonly delegate* unmanaged<uint, nint, nint*, nint> _eglGetPlatformDisplay;
    private readonly delegate* unmanaged<uint, nint, int*, nint> _eglGetPlatformDisplayEXT;

    /// <param name="library">The library that has EGL.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=9; CL=2; Fingerprint=1C0B0F
    // Hairs-Falsified-If: it returns although the library lacks one of the 19 functions of EGL 1.4 that are used, so that a later call jumps to address zero
    // Hairs-Human:        PENDING
    internal EglFunctions(nint library)
    {
        var missing = new List<string>();
        _eglGetError = (delegate* unmanaged<int>)Find("eglGetError");
        _eglGetDisplay = (delegate* unmanaged<nint, nint>)Find("eglGetDisplay");
        _eglInitialize = (delegate* unmanaged<nint, int*, int*, uint>)Find("eglInitialize");
        _eglTerminate = (delegate* unmanaged<nint, uint>)Find("eglTerminate");
        _eglQueryString = (delegate* unmanaged<nint, int, byte*>)Find("eglQueryString");
        _eglBindAPI = (delegate* unmanaged<uint, uint>)Find("eglBindAPI");
        _eglQueryAPI = (delegate* unmanaged<uint>)Find("eglQueryAPI");
        _eglChooseConfig = (delegate* unmanaged<nint, int*, nint*, int, int*, uint>)Find("eglChooseConfig");
        _eglGetConfigAttrib = (delegate* unmanaged<nint, nint, int, int*, uint>)Find("eglGetConfigAttrib");
        _eglCreateContext = (delegate* unmanaged<nint, nint, nint, int*, nint>)Find("eglCreateContext");
        _eglDestroyContext = (delegate* unmanaged<nint, nint, uint>)Find("eglDestroyContext");
        _eglMakeCurrent = (delegate* unmanaged<nint, nint, nint, nint, uint>)Find("eglMakeCurrent");
        _eglGetCurrentContext = (delegate* unmanaged<nint>)Find("eglGetCurrentContext");
        _eglGetCurrentDisplay = (delegate* unmanaged<nint>)Find("eglGetCurrentDisplay");
        _eglGetCurrentSurface = (delegate* unmanaged<int, nint>)Find("eglGetCurrentSurface");
        _eglCreatePbufferSurface = (delegate* unmanaged<nint, nint, int*, nint>)Find("eglCreatePbufferSurface");
        _eglDestroySurface = (delegate* unmanaged<nint, nint, uint>)Find("eglDestroySurface");
        _eglReleaseThread = (delegate* unmanaged<uint>)Find("eglReleaseThread");
        _eglGetProcAddress = (delegate* unmanaged<byte*, nint>)Find("eglGetProcAddress");
        if (missing.Count > 0)
            throw new GlesException($"The EGL library lacks {string.Join(", ", missing)}.");

        ClientExtensions = ReadNames(0);
        if (NativeLibrary.TryGetExport(library, "eglGetPlatformDisplay", out nint address))
            _eglGetPlatformDisplay = (delegate* unmanaged<uint, nint, nint*, nint>)address;
        else if (ClientExtensions.Contains("EGL_EXT_platform_base"))
            _eglGetPlatformDisplayEXT = (delegate* unmanaged<uint, nint, int*, nint>)GetProcAddress("eglGetPlatformDisplayEXT");

        nint Find(string name)
        {
            if (!NativeLibrary.TryGetExport(library, name, out nint found))
                missing.Add(name);
            return found;
        }
    }

    /// <summary>The names of the extensions that do not depend on a display. Empty if EGL cannot say.</summary>
    public IReadOnlySet<string> ClientExtensions { get; }

    /// <summary>
    /// Opens a display of the platform that EGL chooses by itself. On Android that is the only one.
    /// </summary>
    /// <param name="nativeDisplay">Such as an X11 connection, or zero.</param>
    /// <exception cref="GlesException">There is no such display, or its driver does not start.</exception>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=10; CL=1; Fingerprint=3C29E3
    // Hairs-Falsified-If: differs from EGLDisplay eglGetDisplay(EGLNativeDisplayType display_id) in EGL/egl.h, or a display comes back that eglInitialize has refused
    // Hairs-Human:        PENDING
    public EglDisplay OpenDisplay(nint nativeDisplay = 0) => Initialize(_eglGetDisplay(nativeDisplay), "eglGetDisplay");

    /// <summary>Opens a display of a certain platform.</summary>
    /// <param name="platform">Such as EGL_PLATFORM_SURFACELESS_MESA, which needs neither a screen nor a window.</param>
    /// <param name="nativeDisplay">What the platform calls a display, such as an X11 connection, or zero.</param>
    /// <param name="attributes">Names, each followed by its value.</param>
    /// <exception cref="GlesException">There is no such display, or its driver does not start.</exception>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=9; CL=1; Fingerprint=40BBDD
    // Hairs-Falsified-If: the attributes reach eglGetPlatformDisplay as 32-bit values, or eglGetPlatformDisplayEXT as pointer-sized ones
    // Hairs-Human:        PENDING
    public EglDisplay OpenPlatformDisplay(uint platform, nint nativeDisplay = 0, ReadOnlySpan<nint> attributes = default)
    {
        if (_eglGetPlatformDisplay is not null)
        {
            fixed (nint* pAttributes = EglAttributes.WithEnd(attributes))
                return Initialize(_eglGetPlatformDisplay(platform, nativeDisplay, pAttributes), "eglGetPlatformDisplay");
        }

        if (_eglGetPlatformDisplayEXT is null)
            throw new GlesException("This EGL library cannot open the display of a certain platform.");
        fixed (int* pAttributes = EglAttributes.NarrowWithEnd(attributes))
            return Initialize(_eglGetPlatformDisplayEXT(platform, nativeDisplay, pAttributes), "eglGetPlatformDisplayEXT");
    }

    /// <summary><c>EGLint eglGetError()</c></summary>
    public int GetError() => _eglGetError();

    /// <summary><c>EGLBoolean eglBindAPI(EGLenum api)</c></summary>
    /// <remarks>Says for this thread what kind of context <see cref="EglDisplay.CreateContext"/> creates.</remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=B7C3A4
    // Hairs-Falsified-If: differs from EGLBoolean eglBindAPI(EGLenum api) in EGL/egl.h
    // Hairs-Human:        PENDING
    public bool BindAPI(uint api) => _eglBindAPI(api) != 0;

    /// <summary><c>EGLenum eglQueryAPI()</c></summary>
    public uint QueryAPI() => _eglQueryAPI();

    /// <summary><c>EGLContext eglGetCurrentContext()</c></summary>
    public nint GetCurrentContext() => _eglGetCurrentContext();

    /// <summary><c>EGLDisplay eglGetCurrentDisplay()</c></summary>
    public nint GetCurrentDisplay() => _eglGetCurrentDisplay();

    /// <summary><c>EGLSurface eglGetCurrentSurface(EGLint readdraw)</c></summary>
    public nint GetCurrentSurface(int readdraw) => _eglGetCurrentSurface(readdraw);

    /// <summary><c>EGLBoolean eglReleaseThread()</c></summary>
    /// <remarks>A thread that has used EGL calls this before it ends.</remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=B4A4C6
    // Hairs-Falsified-If: differs from EGLBoolean eglReleaseThread(void) in EGL/egl.h
    // Hairs-Human:        PENDING
    public bool ReleaseThread() => _eglReleaseThread() != 0;

    /// <summary><c>__eglMustCastToProperFunctionPointerType eglGetProcAddress(const char *procname)</c></summary>
    /// <remarks>An address does not mean that the context has the command.</remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=10; CL=1; Fingerprint=BA9A6D
    // Hairs-Falsified-If: the name reaches eglGetProcAddress without a zero at its end, or can move during the call
    // Hairs-Human:        PENDING
    public nint GetProcAddress(string procname)
    {
        fixed (byte* pProcname = NativeText.Encode(procname, stackalloc byte[NativeText.ShortLength]))
            return _eglGetProcAddress(pProcname);
    }

    /// <summary>The names of the extensions of a display, or without one those of EGL itself.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=10; CL=1; Fingerprint=08C58B
    // Hairs-Human:        PENDING
    internal IReadOnlySet<string> ReadNames(nint display) => new HashSet<string>(
        Marshal.PtrToStringUTF8((nint)_eglQueryString(display, EglConstants.EGL_EXTENSIONS))?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [],
        StringComparer.Ordinal);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=10; CL=1; Fingerprint=0C30F7
    // Hairs-Falsified-If: it returns a display although eglInitialize answered EGL_FALSE, or with the major and the minor version in each other's place
    // Hairs-Human:        PENDING
    private EglDisplay Initialize(nint display, string command)
    {
        if (display == 0)
            throw new GlesException($"{command} found no display (EGL error 0x{GetError():X}).");
        int major = 0;
        int minor = 0;
        if (_eglInitialize(display, &major, &minor) == 0)
            throw new GlesException($"eglInitialize failed, so there is no driver for this display (EGL error 0x{GetError():X}).");
        return new EglDisplay(this, display, new Version(major, minor));
    }
}
