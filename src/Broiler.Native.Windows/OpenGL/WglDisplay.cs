// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   15
// Annotated:        15/15
// Exempt:           15
// Human-reviewed:   0/15
// IP risk:          Low
// Security risk:    Critical
// Criteria:         11/11
// Resource impact:  5/10 max
// Unverified:       15
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Broiler.Native.Windows.OpenGL;

/// <summary>
/// The OpenGL driver of the graphics card, and a window that nobody sees. WGL cannot create a context
/// without a window, even if nothing is ever shown.
/// </summary>
/// <remarks>
/// Windows destroys a window when the thread that made it ends, and sends it messages that this thread has
/// to handle. So this is opened and disposed on a thread that lives long and handles messages, such as the
/// one with the application's own windows. The contexts can be current on any thread.
/// </remarks>
// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=5; CS=9; CL=2; Fingerprint=592600
// Hairs-Falsified-If: a function pointer here has a type other than the prototype in wingdi.h or GL/wglext.h, or belongs to an opengl32.dll outside the system folder
// Hairs-Human:        PENDING
public sealed unsafe class WglDisplay : IDisposable
{
    private const uint ClassStyleOwnDC = 0x0020;
    private const uint WindowStyleClip = 0x06000000; // WS_CLIPSIBLINGS | WS_CLIPCHILDREN
    private const uint GlRenderer = 0x1F01;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=745351
    // Hairs-Falsified-If: the garbage collector can free the delegate while a window of the class exists, so that Windows calls memory that is gone
    // Hairs-Human:        PENDING
    private static readonly WindowNative.WndProc s_windowProcedure = WindowNative.DefWindowProc;
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=5C2EC2
    // Hairs-Human:        PENDING
    private static readonly Lazy<string> s_windowClass = new(RegisterWindowClass);

    private readonly nint _library;
    private readonly delegate* unmanaged<nint, nint> _wglCreateContext;
    private readonly delegate* unmanaged<nint, int> _wglDeleteContext;
    private readonly delegate* unmanaged<nint, nint, int> _wglMakeCurrent;
    private readonly delegate* unmanaged<nint> _wglGetCurrentContext;
    private readonly delegate* unmanaged<nint> _wglGetCurrentDC;
    private readonly delegate* unmanaged<byte*, nint> _wglGetProcAddress;
    private readonly delegate* unmanaged<nint, nint, int*, nint> _wglCreateContextAttribsARB;
    private nint _window;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; CS=8; CL=2; Fingerprint=34D971
    // Hairs-Falsified-If: opengl32.dll is loaded by its name alone, so that a planted file on the search path is taken, or a failure leaves the window behind
    // Hairs-Human:        PENDING
    private WglDisplay()
    {
        // The full path, because a file of this name in another folder is not the one of Windows. GDI finds
        // the library again by its name, so it has to be loaded before the window gets its pixel format.
        string path = Path.Combine(Environment.SystemDirectory, "opengl32.dll");
        if (!NativeLibrary.TryLoad(path, out _library))
            throw new WindowsOpenGlException($"{path} cannot be loaded.");
        _wglCreateContext = (delegate* unmanaged<nint, nint>)NativeLibrary.GetExport(_library, "wglCreateContext");
        _wglDeleteContext = (delegate* unmanaged<nint, int>)NativeLibrary.GetExport(_library, "wglDeleteContext");
        _wglMakeCurrent = (delegate* unmanaged<nint, nint, int>)NativeLibrary.GetExport(_library, "wglMakeCurrent");
        _wglGetCurrentContext = (delegate* unmanaged<nint>)NativeLibrary.GetExport(_library, "wglGetCurrentContext");
        _wglGetCurrentDC = (delegate* unmanaged<nint>)NativeLibrary.GetExport(_library, "wglGetCurrentDC");
        _wglGetProcAddress = (delegate* unmanaged<byte*, nint>)NativeLibrary.GetExport(_library, "wglGetProcAddress");

        _window = WindowNative.CreateWindowEx(0, s_windowClass.Value, "", WindowStyleClip, 0, 0, 1, 1, 0, 0, WindowNative.GetModuleHandle(null), 0);
        if (_window == 0)
            throw Failure("CreateWindowEx", Marshal.GetLastPInvokeError());
        try
        {
            DeviceContext = WindowNative.GetDC(_window);
            SetPixelFormat(DeviceContext);
            (nint createContextAttribs, Extensions) = AskDriver();
            _wglCreateContextAttribsARB = (delegate* unmanaged<nint, nint, int*, nint>)createContextAttribs;
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    /// <summary>The device context of the window, with a pixel format for OpenGL.</summary>
    public nint DeviceContext { get; }

    /// <summary>The names of the extensions of WGL that the driver has.</summary>
    public IReadOnlySet<string> Extensions { get; }

    /// <summary>
    /// Whether the driver can create contexts that keep to their buffers and report a reset. That takes
    /// WGL_CONTEXT_ROBUST_ACCESS_BIT_ARB and WGL_CONTEXT_RESET_NOTIFICATION_STRATEGY_ARB.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=F992BC
    // Hairs-Human:        PENDING
    public bool HasRobustness => Extensions.Contains("WGL_ARB_create_context_robustness");

    /// <summary>Loads <c>opengl32.dll</c> from the folder of the system, and makes the window.</summary>
    /// <exception cref="WindowsOpenGlException">
    /// There is no driver of a graphics card, or it is too old. Windows itself only has OpenGL 1.1.
    /// </exception>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=4; CS=10; CL=1; Fingerprint=6A84B3
    // Hairs-Human:        PENDING
    public static WglDisplay Open() => new();

    /// <summary><c>HGLRC wglCreateContextAttribsARB(HDC hDC, HGLRC hShareContext, const int *attribList)</c></summary>
    /// <param name="attributes">Names, each followed by its value.</param>
    /// <exception cref="WindowsOpenGlException">The driver does not have such a context.</exception>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=5; CS=9; CL=1; Fingerprint=A61F39
    // Hairs-Falsified-If: the list reaches wglCreateContextAttribsARB without a zero at its end, or with a name that has no value
    // Hairs-Human:        PENDING
    public nint CreateContext(ReadOnlySpan<int> attributes, nint shareContext = 0)
    {
        if (attributes.Length % 2 != 0)
            throw new ArgumentException("Attributes are names, each followed by its value.", nameof(attributes));
        int[] list = [.. attributes, 0];
        fixed (int* pList = list)
        {
            Marshal.SetLastSystemError(0);
            nint context = _wglCreateContextAttribsARB(DeviceContext, shareContext, pList);
            return context != 0 ? context : throw Failure("wglCreateContextAttribsARB", Marshal.GetLastSystemError());
        }
    }

    /// <summary><c>BOOL wglDeleteContext(HGLRC oldContext)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=68415E
    // Hairs-Falsified-If: differs from BOOL wglDeleteContext(HGLRC) in wingdi.h
    // Hairs-Human:        PENDING
    public bool DeleteContext(nint context) => _wglDeleteContext(context) != 0;

    /// <summary><c>BOOL wglMakeCurrent(HDC hDc, HGLRC newContext)</c></summary>
    /// <param name="context">Zero releases the context that is current.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=62EECE
    // Hairs-Falsified-If: differs from BOOL wglMakeCurrent(HDC, HGLRC) in wingdi.h, or a context becomes current with a device context other than that of this window
    // Hairs-Human:        PENDING
    public bool MakeCurrent(nint context) => _wglMakeCurrent(context == 0 ? 0 : DeviceContext, context) != 0;

    /// <summary><c>HGLRC wglGetCurrentContext()</c></summary>
    public nint GetCurrentContext() => _wglGetCurrentContext();

    /// <summary>
    /// The address of a command, or zero. Commands of OpenGL 1.1 come from <c>opengl32.dll</c> itself, all
    /// others from the driver. For those a context has to be current, and the address is good only for it
    /// and for others of this display.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=9; CL=1; Fingerprint=574254
    // Hairs-Falsified-If: it returns 1, 2, 3 or -1, with which some drivers say that they do not have the command, so that a caller jumps there
    // Hairs-Human:        PENDING
    public nint GetProcAddress(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        nint address;
        fixed (byte* pName = Encoding.ASCII.GetBytes(name + '\0'))
            address = _wglGetProcAddress(pName);

        // Some drivers answer with a small number instead of zero.
        return address is >= -1 and <= 3 ? NativeLibrary.TryGetExport(_library, name, out nint export) ? export : 0 : address;
    }

    /// <summary>
    /// Destroys the window. This has to happen on the thread that opened it, and after the contexts are gone.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=C02F76
    // Hairs-Falsified-If: a second call destroys a window again, which by then can be another one with the same handle
    // Hairs-Human:        PENDING
    public void Dispose()
    {
        if (_window == 0)
            return;
        WindowNative.ReleaseDC(_window, DeviceContext);
        WindowNative.DestroyWindow(_window);
        _window = 0;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=FECED8
    // Hairs-Falsified-If: the class is registered without CS_OWNDC (0x0020), or with a CbSize other than the size of WNDCLASSEXW
    // Hairs-Human:        PENDING
    private static string RegisterWindowClass()
    {
        // Two copies of this assembly in one process must not get each other's window procedure.
        string name = $"Broiler.Native.WglDisplay.{Guid.NewGuid():N}";
        var windowClass = new WindowNative.WNDCLASSEX
        {
            CbSize = (uint)Marshal.SizeOf<WindowNative.WNDCLASSEX>(),
            Style = ClassStyleOwnDC,
            LpfnWndProc = s_windowProcedure,
            HInstance = WindowNative.GetModuleHandle(null),
            LpszClassName = name,
        };
        return WindowNative.RegisterClassEx(ref windowClass) != 0 ? name : throw Failure("RegisterClassEx", Marshal.GetLastPInvokeError());
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=0E832C
    // Hairs-Falsified-If: it returns although ChoosePixelFormat answered zero or SetPixelFormat FALSE, or it does not ask for PFD_SUPPORT_OPENGL and PFD_DRAW_TO_WINDOW
    // Hairs-Human:        PENDING
    private static void SetPixelFormat(nint deviceContext)
    {
        var wanted = new WglNative.PIXELFORMATDESCRIPTOR
        {
            NSize = (ushort)sizeof(WglNative.PIXELFORMATDESCRIPTOR),
            NVersion = 1,
            DwFlags = WglNative.PFD_DRAW_TO_WINDOW | WglNative.PFD_SUPPORT_OPENGL | WglNative.PFD_DOUBLEBUFFER,
            IPixelType = WglNative.PFD_TYPE_RGBA,
            CColorBits = 32,
        };
        int format = WglNative.ChoosePixelFormat(deviceContext, wanted);
        if (format == 0)
            throw Failure("ChoosePixelFormat", Marshal.GetLastPInvokeError());
        if (!WglNative.SetPixelFormat(deviceContext, format, wanted))
            throw Failure("SetPixelFormat", Marshal.GetLastPInvokeError());
    }

    /// <summary>
    /// Asks the driver what it can do. It answers only while a context is current, so there is a plain one
    /// for that moment. Whatever was current before is current again afterwards.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; CS=8; CL=2; Fingerprint=BF75E1
    // Hairs-Falsified-If: after it returns or throws, the context that was current before is not current again, or the plain context still exists
    // Hairs-Human:        PENDING
    private (nint CreateContextAttribs, IReadOnlySet<string> Extensions) AskDriver()
    {
        nint oldDeviceContext = _wglGetCurrentDC();
        nint oldContext = _wglGetCurrentContext();
        Marshal.SetLastSystemError(0);
        nint plain = _wglCreateContext(DeviceContext);
        if (plain == 0)
            throw Failure("wglCreateContext", Marshal.GetLastSystemError());
        try
        {
            if (_wglMakeCurrent(DeviceContext, plain) == 0)
                throw Failure("wglMakeCurrent", Marshal.GetLastSystemError());
            nint create = GetProcAddress("wglCreateContextAttribsARB");
            var getExtensions = (delegate* unmanaged<nint, byte*>)GetProcAddress("wglGetExtensionsStringARB");
            if (create == 0 || getExtensions is null)
            {
                var getString = (delegate* unmanaged<uint, byte*>)NativeLibrary.GetExport(_library, "glGetString");
                throw new WindowsOpenGlException("The driver of the graphics card is missing or too old. This PC has the OpenGL of "
                    + $"\"{Marshal.PtrToStringUTF8((nint)getString(GlRenderer))}\", and that cannot create contexts of a certain version.");
            }

            string names = Marshal.PtrToStringUTF8((nint)getExtensions(DeviceContext)) ?? "";
            return (create, new HashSet<string>(names.Split(' ', StringSplitOptions.RemoveEmptyEntries), StringComparer.Ordinal));
        }
        finally
        {
            _wglMakeCurrent(oldDeviceContext, oldContext);
            _wglDeleteContext(plain);
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=BF6273
    // Hairs-Human:        PENDING
    private static WindowsOpenGlException Failure(string command, int error) => new($"{command} failed (Windows error 0x{error:X}).");
}
