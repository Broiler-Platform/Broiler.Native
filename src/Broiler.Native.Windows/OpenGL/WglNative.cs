// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           43
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Critical
// Criteria:         4/4
// Resource impact:  2/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.InteropServices;

namespace Broiler.Native.Windows.OpenGL;

/// <summary>The pixel formats of GDI, and the numbers of WGL.</summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=10; CL=1; Fingerprint=FA51B2
// Hairs-Falsified-If: an import here differs from its prototype in wingdi.h, where HDC is a pointer and BOOL is a 4-byte integer
// Hairs-Human:        PENDING
public static partial class WglNative
{
    // PIXELFORMATDESCRIPTOR.DwFlags and IPixelType
    public const uint PFD_DOUBLEBUFFER = 0x00000001;
    public const uint PFD_DRAW_TO_WINDOW = 0x00000004;
    public const uint PFD_SUPPORT_OPENGL = 0x00000020;
    public const byte PFD_TYPE_RGBA = 0;

    // WGL_ARB_create_context and WGL_ARB_create_context_profile
    public const int WGL_CONTEXT_MAJOR_VERSION_ARB = 0x2091;
    public const int WGL_CONTEXT_MINOR_VERSION_ARB = 0x2092;
    public const int WGL_CONTEXT_FLAGS_ARB = 0x2094;
    public const int WGL_CONTEXT_DEBUG_BIT_ARB = 0x0001;
    public const int WGL_CONTEXT_FORWARD_COMPATIBLE_BIT_ARB = 0x0002;
    public const int WGL_CONTEXT_PROFILE_MASK_ARB = 0x9126;
    public const int WGL_CONTEXT_CORE_PROFILE_BIT_ARB = 0x0001;
    public const int ERROR_INVALID_VERSION_ARB = 0x2095;
    public const int ERROR_INVALID_PROFILE_ARB = 0x2096;

    // WGL_ARB_create_context_robustness
    public const int WGL_CONTEXT_ROBUST_ACCESS_BIT_ARB = 0x0004;
    public const int WGL_CONTEXT_RESET_NOTIFICATION_STRATEGY_ARB = 0x8256;
    public const int WGL_LOSE_CONTEXT_ON_RESET_ARB = 0x8252;
    public const int WGL_NO_RESET_NOTIFICATION_ARB = 0x8261;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=E88063
    // Hairs-Falsified-If: Marshal.SizeOf is not 40, or DwFlags is not at offset 4 or DwDamageMask not at 36, the layout of PIXELFORMATDESCRIPTOR in wingdi.h
    // Hairs-Human:        PENDING
    [StructLayout(LayoutKind.Sequential)]
    public struct PIXELFORMATDESCRIPTOR
    {
        public ushort NSize;
        public ushort NVersion;
        public uint DwFlags;
        public byte IPixelType;
        public byte CColorBits;
        public byte CRedBits;
        public byte CRedShift;
        public byte CGreenBits;
        public byte CGreenShift;
        public byte CBlueBits;
        public byte CBlueShift;
        public byte CAlphaBits;
        public byte CAlphaShift;
        public byte CAccumBits;
        public byte CAccumRedBits;
        public byte CAccumGreenBits;
        public byte CAccumBlueBits;
        public byte CAccumAlphaBits;
        public byte CDepthBits;
        public byte CStencilBits;
        public byte CAuxBuffers;
        public byte ILayerType;
        public byte BReserved;
        public uint DwLayerMask;
        public uint DwVisibleMask;
        public uint DwDamageMask;
    }

    /// <summary>The number of the pixel format that comes closest, or zero.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=7E361F
    // Hairs-Falsified-If: differs from int ChoosePixelFormat(HDC hdc, const PIXELFORMATDESCRIPTOR *ppfd) in wingdi.h
    // Hairs-Human:        PENDING
    [LibraryImport("gdi32.dll", EntryPoint = "ChoosePixelFormat", SetLastError = true)]
    public static partial int ChoosePixelFormat(IntPtr deviceContext, in PIXELFORMATDESCRIPTOR descriptor);

    /// <summary>Gives a window its pixel format. That is possible only once.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=40DBA4
    // Hairs-Falsified-If: differs from BOOL SetPixelFormat(HDC hdc, int format, const PIXELFORMATDESCRIPTOR *ppfd) in wingdi.h
    // Hairs-Human:        PENDING
    [LibraryImport("gdi32.dll", EntryPoint = "SetPixelFormat", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool SetPixelFormat(IntPtr deviceContext, int format, in PIXELFORMATDESCRIPTOR descriptor);
}
