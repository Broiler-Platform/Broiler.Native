// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    High
// Criteria:         3/3
// Resource impact:  0/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Runtime.InteropServices;

namespace Broiler.Native.Windows;

// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=641D5D
// Hairs-Falsified-If: either import differs from BOOL QueryPerformanceCounter(LARGE_INTEGER* lpPerformanceCount) or BOOL QueryPerformanceFrequency(LARGE_INTEGER* lpFrequency) in profileapi.h
// Hairs-Human:        PENDING
public static partial class PerformanceCounterNative
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=F43BED
    // Hairs-Falsified-If: differs from BOOL QueryPerformanceCounter(LARGE_INTEGER* lpPerformanceCount) in profileapi.h, the 8-byte LARGE_INTEGER passed as an out pointer
    // Hairs-Human:        PENDING
    [LibraryImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool QueryPerformanceCounter(out long performanceCount);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=96C697
    // Hairs-Falsified-If: differs from BOOL QueryPerformanceFrequency(LARGE_INTEGER* lpFrequency) in profileapi.h, the 8-byte LARGE_INTEGER passed as an out pointer
    // Hairs-Human:        PENDING
    [LibraryImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool QueryPerformanceFrequency(out long frequency);
}
