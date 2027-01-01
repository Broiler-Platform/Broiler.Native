// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   17
// Annotated:        17/17
// Exempt:           14
// Human-reviewed:   0/17
// IP risk:          Low
// Security risk:    Critical
// Criteria:         17/17
// Resource impact:  5/10 max
// Unverified:       17
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Broiler.Native.OpenGLES;

/// <summary>
/// A display of EGL: a connection to a driver, with its contexts, surfaces, fences and shared pictures.
/// </summary>
/// <remarks>
/// EGL gives everybody in the process the same display for the same screen. So this does not close it by
/// itself, and <see cref="Terminate"/> takes it away from everybody.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; CS=9; CL=2; Fingerprint=3006AB
// Hairs-Falsified-If: a method calls a function pointer that is null, or through a signature other than the prototype in EGL/egl.h or EGL/eglext.h that its documentation quotes
// Hairs-Human:        PENDING
public sealed unsafe class EglDisplay
{
    private readonly EglFunctions _egl;

    // One of the two if there are fences. EGL 1.5 took the extension over and made the attributes wider.
    private readonly delegate* unmanaged<nint, uint, nint*, nint> _eglCreateSync;
    private readonly delegate* unmanaged<nint, uint, int*, nint> _eglCreateSyncKHR;
    private readonly delegate* unmanaged<nint, nint, uint> _eglDestroySync;
    private readonly delegate* unmanaged<nint, nint, int, ulong, int> _eglClientWaitSync;
    private readonly delegate* unmanaged<nint, nint, int, uint> _eglWaitSync;

    // The same for shared pictures.
    private readonly delegate* unmanaged<nint, nint, uint, nint, nint*, nint> _eglCreateImage;
    private readonly delegate* unmanaged<nint, nint, uint, nint, int*, nint> _eglCreateImageKHR;
    private readonly delegate* unmanaged<nint, nint, uint> _eglDestroyImage;

    /// <param name="handle">A display that has been initialized.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=8; CL=2; Fingerprint=E87C7A
    // Hairs-Falsified-If: a KHR function ends up in the field of a function of EGL 1.5 or the other way round, or HasSync or HasImages is true although one of their functions is missing
    // Hairs-Human:        PENDING
    internal EglDisplay(EglFunctions egl, nint handle, Version version)
    {
        _egl = egl;
        Handle = handle;
        Version = version;
        Extensions = egl.ReadNames(handle);

        bool isNew = version >= new Version(1, 5);
        string ending = isNew ? "" : "KHR";
        if (isNew || (Extensions.Contains("EGL_KHR_fence_sync") && Extensions.Contains("EGL_KHR_wait_sync")))
        {
            nint create = egl.GetProcAddress("eglCreateSync" + ending);
            _eglCreateSync = (delegate* unmanaged<nint, uint, nint*, nint>)(isNew ? create : 0);
            _eglCreateSyncKHR = (delegate* unmanaged<nint, uint, int*, nint>)(isNew ? 0 : create);
            _eglDestroySync = (delegate* unmanaged<nint, nint, uint>)egl.GetProcAddress("eglDestroySync" + ending);
            _eglClientWaitSync = (delegate* unmanaged<nint, nint, int, ulong, int>)egl.GetProcAddress("eglClientWaitSync" + ending);
            _eglWaitSync = (delegate* unmanaged<nint, nint, int, uint>)egl.GetProcAddress("eglWaitSync" + ending);
            HasSync = create != 0 && _eglDestroySync is not null && _eglClientWaitSync is not null && _eglWaitSync is not null;
        }

        if (isNew || Extensions.Contains("EGL_KHR_image_base"))
        {
            nint create = egl.GetProcAddress("eglCreateImage" + ending);
            _eglCreateImage = (delegate* unmanaged<nint, nint, uint, nint, nint*, nint>)(isNew ? create : 0);
            _eglCreateImageKHR = (delegate* unmanaged<nint, nint, uint, nint, int*, nint>)(isNew ? 0 : create);
            _eglDestroyImage = (delegate* unmanaged<nint, nint, uint>)egl.GetProcAddress("eglDestroyImage" + ending);
            HasImages = create != 0 && _eglDestroyImage is not null;
        }
    }

    /// <summary>What EGL calls <c>EGLDisplay</c>.</summary>
    public nint Handle { get; }

    /// <summary>The version of EGL that the driver has.</summary>
    public Version Version { get; }

    /// <summary>The names of the extensions that the driver has.</summary>
    public IReadOnlySet<string> Extensions { get; }

    /// <summary>
    /// Fences that another context waits for. Without them <see cref="CreateSync"/> and the methods that
    /// belong to it throw a <see cref="NotSupportedException"/>.
    /// </summary>
    public bool HasSync { get; }

    /// <summary>
    /// Pictures that two contexts share. Without them <see cref="CreateImage"/> and
    /// <see cref="DestroyImage"/> throw a <see cref="NotSupportedException"/>. Which kinds of pictures
    /// there are, the <see cref="Extensions"/> say.
    /// </summary>
    public bool HasImages { get; }

    /// <summary><c>const char *eglQueryString(EGLDisplay dpy, EGLint name)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=1DC801
    // Hairs-Falsified-If: differs from const char *eglQueryString(EGLDisplay dpy, EGLint name) in EGL/egl.h, or the text is freed although EGL owns it
    // Hairs-Human:        PENDING
    public string? QueryString(int name) => Marshal.PtrToStringUTF8((nint)_egl._eglQueryString(Handle, name));

    /// <summary><c>EGLBoolean eglChooseConfig(EGLDisplay dpy, const EGLint *attrib_list, EGLConfig *configs, EGLint config_size, EGLint *num_config)</c></summary>
    /// <param name="attributes">Names, each followed by its value.</param>
    /// <param name="configs">Empty to learn only how many there are.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=10; CL=1; Fingerprint=6174F7
    // Hairs-Falsified-If: config_size is greater than the length of configs, so that EGL writes beyond the span
    // Hairs-Human:        PENDING
    public bool ChooseConfig(ReadOnlySpan<int> attributes, Span<nint> configs, out int count)
    {
        count = 0;
        fixed (int* pAttributes = EglAttributes.WithEnd(attributes))
        fixed (nint* pConfigs = configs)
        fixed (int* pCount = &count)
            return _egl._eglChooseConfig(Handle, pAttributes, pConfigs, configs.Length, pCount) != 0;
    }

    /// <summary><c>EGLBoolean eglGetConfigAttrib(EGLDisplay dpy, EGLConfig config, EGLint attribute, EGLint *value)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=0448EA
    // Hairs-Falsified-If: differs from EGLBoolean eglGetConfigAttrib(EGLDisplay dpy, EGLConfig config, EGLint attribute, EGLint *value) in EGL/egl.h
    // Hairs-Human:        PENDING
    public bool GetConfigAttrib(nint config, int attribute, out int value)
    {
        value = 0;
        fixed (int* pValue = &value)
            return _egl._eglGetConfigAttrib(Handle, config, attribute, pValue) != 0;
    }

    /// <summary><c>EGLContext eglCreateContext(EGLDisplay dpy, EGLConfig config, EGLContext share_context, const EGLint *attrib_list)</c></summary>
    /// <remarks><see cref="EglFunctions.BindAPI"/> decides whether it is one of OpenGL ES or of desktop OpenGL.</remarks>
    /// <param name="attributes">Names, each followed by its value.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; CS=10; CL=1; Fingerprint=E2421C
    // Hairs-Falsified-If: differs from EGLContext eglCreateContext(EGLDisplay dpy, EGLConfig config, EGLContext share_context, const EGLint *attrib_list) in EGL/egl.h, or attrib_list can move during the call
    // Hairs-Human:        PENDING
    public nint CreateContext(nint config, nint shareContext, ReadOnlySpan<int> attributes)
    {
        fixed (int* pAttributes = EglAttributes.WithEnd(attributes))
            return _egl._eglCreateContext(Handle, config, shareContext, pAttributes);
    }

    /// <summary><c>EGLBoolean eglDestroyContext(EGLDisplay dpy, EGLContext ctx)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=550B8D
    // Hairs-Falsified-If: differs from EGLBoolean eglDestroyContext(EGLDisplay dpy, EGLContext ctx) in EGL/egl.h
    // Hairs-Human:        PENDING
    public bool DestroyContext(nint context) => _egl._eglDestroyContext(Handle, context) != 0;

    /// <summary><c>EGLBoolean eglMakeCurrent(EGLDisplay dpy, EGLSurface draw, EGLSurface read, EGLContext ctx)</c></summary>
    /// <remarks>Three zeros release the context that is current. A context can be current on one thread only.</remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=03FCDB
    // Hairs-Falsified-If: differs from EGLBoolean eglMakeCurrent(EGLDisplay dpy, EGLSurface draw, EGLSurface read, EGLContext ctx) in EGL/egl.h, such as with draw and read in each other's place
    // Hairs-Human:        PENDING
    public bool MakeCurrent(nint draw, nint read, nint context) => _egl._eglMakeCurrent(Handle, draw, read, context) != 0;

    /// <summary><c>EGLSurface eglCreatePbufferSurface(EGLDisplay dpy, EGLConfig config, const EGLint *attrib_list)</c></summary>
    /// <remarks>For drivers without EGL_KHR_surfaceless_context, where a context needs a surface to be current.</remarks>
    /// <param name="attributes">Names, each followed by its value.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; CS=10; CL=1; Fingerprint=78BED8
    // Hairs-Falsified-If: differs from EGLSurface eglCreatePbufferSurface(EGLDisplay dpy, EGLConfig config, const EGLint *attrib_list) in EGL/egl.h
    // Hairs-Human:        PENDING
    public nint CreatePbufferSurface(nint config, ReadOnlySpan<int> attributes)
    {
        fixed (int* pAttributes = EglAttributes.WithEnd(attributes))
            return _egl._eglCreatePbufferSurface(Handle, config, pAttributes);
    }

    /// <summary><c>EGLBoolean eglDestroySurface(EGLDisplay dpy, EGLSurface surface)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=BA1B3E
    // Hairs-Falsified-If: differs from EGLBoolean eglDestroySurface(EGLDisplay dpy, EGLSurface surface) in EGL/egl.h
    // Hairs-Human:        PENDING
    public bool DestroySurface(nint surface) => _egl._eglDestroySurface(Handle, surface) != 0;

    /// <summary><c>EGLSync eglCreateSync(EGLDisplay dpy, EGLenum type, const EGLAttrib *attrib_list)</c></summary>
    /// <param name="attributes">Names, each followed by its value.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=0FA154
    // Hairs-Falsified-If: the attributes reach eglCreateSync as 32-bit values, or eglCreateSyncKHR as pointer-sized ones
    // Hairs-Human:        PENDING
    public nint CreateSync(uint type, ReadOnlySpan<nint> attributes = default)
    {
        Guard.Has(HasSync, nameof(HasSync));
        if (_eglCreateSync is not null)
        {
            fixed (nint* pAttributes = EglAttributes.WithEnd(attributes))
                return _eglCreateSync(Handle, type, pAttributes);
        }

        fixed (int* pAttributes = EglAttributes.NarrowWithEnd(attributes))
            return _eglCreateSyncKHR(Handle, type, pAttributes);
    }

    /// <summary><c>EGLBoolean eglDestroySync(EGLDisplay dpy, EGLSync sync)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=E5C029
    // Hairs-Falsified-If: differs from EGLBoolean eglDestroySync(EGLDisplay dpy, EGLSync sync) in EGL/egl.h, or a display without HasSync gets a call through a null pointer
    // Hairs-Human:        PENDING
    public bool DestroySync(nint sync)
    {
        Guard.Has(HasSync, nameof(HasSync));
        return _eglDestroySync(Handle, sync) != 0;
    }

    /// <summary><c>EGLint eglClientWaitSync(EGLDisplay dpy, EGLSync sync, EGLint flags, EGLTime timeout)</c></summary>
    /// <remarks>The calling thread waits.</remarks>
    /// <param name="timeout">In nanoseconds.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; CS=9; CL=1; Fingerprint=B7D4E5
    // Hairs-Falsified-If: differs from EGLint eglClientWaitSync(EGLDisplay dpy, EGLSync sync, EGLint flags, EGLTime timeout) in EGL/egl.h, where EGLTime is an unsigned 64-bit number of nanoseconds
    // Hairs-Human:        PENDING
    public int ClientWaitSync(nint sync, int flags, ulong timeout)
    {
        Guard.Has(HasSync, nameof(HasSync));
        return _eglClientWaitSync(Handle, sync, flags, timeout);
    }

    /// <summary><c>EGLBoolean eglWaitSync(EGLDisplay dpy, EGLSync sync, EGLint flags)</c></summary>
    /// <remarks>The driver waits before it goes on with the current context. The calling thread does not.</remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=9; CL=1; Fingerprint=69BB8F
    // Hairs-Falsified-If: differs from EGLBoolean eglWaitSync(EGLDisplay dpy, EGLSync sync, EGLint flags) in EGL/egl.h
    // Hairs-Human:        PENDING
    public bool WaitSync(nint sync, int flags = 0)
    {
        Guard.Has(HasSync, nameof(HasSync));
        return _eglWaitSync(Handle, sync, flags) != 0;
    }

    /// <summary><c>EGLImage eglCreateImage(EGLDisplay dpy, EGLContext ctx, EGLenum target, EGLClientBuffer buffer, const EGLAttrib *attrib_list)</c></summary>
    /// <param name="buffer">What the target says, such as the number of a texture.</param>
    /// <param name="attributes">Names, each followed by its value.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=9; CL=1; Fingerprint=AB2AB0
    // Hairs-Falsified-If: the attributes reach eglCreateImage as 32-bit values, or eglCreateImageKHR as pointer-sized ones, or buffer and target are in each other's place
    // Hairs-Human:        PENDING
    public nint CreateImage(nint context, uint target, nint buffer, ReadOnlySpan<nint> attributes = default)
    {
        Guard.Has(HasImages, nameof(HasImages));
        if (_eglCreateImage is not null)
        {
            fixed (nint* pAttributes = EglAttributes.WithEnd(attributes))
                return _eglCreateImage(Handle, context, target, buffer, pAttributes);
        }

        fixed (int* pAttributes = EglAttributes.NarrowWithEnd(attributes))
            return _eglCreateImageKHR(Handle, context, target, buffer, pAttributes);
    }

    /// <summary><c>EGLBoolean eglDestroyImage(EGLDisplay dpy, EGLImage image)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=9FDE04
    // Hairs-Falsified-If: differs from EGLBoolean eglDestroyImage(EGLDisplay dpy, EGLImage image) in EGL/egl.h
    // Hairs-Human:        PENDING
    public bool DestroyImage(nint image)
    {
        Guard.Has(HasImages, nameof(HasImages));
        return _eglDestroyImage(Handle, image) != 0;
    }

    /// <summary><c>EGLBoolean eglTerminate(EGLDisplay dpy)</c></summary>
    /// <remarks>Also ends it for everybody else in the process who uses the same display.</remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=2C2937
    // Hairs-Falsified-If: its documentation does not say that contexts of everybody else on the same display are lost, or code of this package calls it
    // Hairs-Human:        PENDING
    public bool Terminate() => _egl._eglTerminate(Handle) != 0;
}
