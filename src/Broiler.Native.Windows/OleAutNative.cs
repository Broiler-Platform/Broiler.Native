// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   8
// Annotated:        8/8
// Exempt:           0
// Human-reviewed:   0/8
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  0/10 max
// Unverified:       8
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.InteropServices;

namespace Broiler.Native.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=3F95B2
// Hairs-Human:        PENDING
public static partial class OleAutNative
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=314C53
    // Hairs-Human:        PENDING
    [LibraryImport("oleaut32.dll")]
    public static partial IntPtr SafeArrayCreateVector(ushort vt, int lLbound, uint cElements);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=73BEA7
    // Hairs-Human:        PENDING
    [LibraryImport("oleaut32.dll")]
    public static partial int SafeArrayAccessData(IntPtr psa, out IntPtr ppvData);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=21E92A
    // Hairs-Human:        PENDING
    [LibraryImport("oleaut32.dll")]
    public static partial int SafeArrayUnaccessData(IntPtr psa);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=434B93
    // Hairs-Human:        PENDING
    [LibraryImport("oleaut32.dll")]
    public static partial int SafeArrayDestroy(IntPtr psa);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=310A2D
    // Hairs-Human:        PENDING
    [LibraryImport("oleaut32.dll")]
    public static partial int SafeArrayPutElement(IntPtr psa, in int rgIndices, IntPtr pv);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=261EBB
    // Hairs-Human:        PENDING
    [LibraryImport("oleaut32.dll")]
    public static partial int SafeArrayGetLBound(IntPtr psa, uint nDim, out int plLbound);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=AF3318
    // Hairs-Human:        PENDING
    [LibraryImport("oleaut32.dll")]
    public static partial int SafeArrayGetUBound(IntPtr psa, uint nDim, out int plUbound);
}
