// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           2
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    High
// Criteria:         1/1
// Resource impact:  1/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.InteropServices;

namespace Broiler.Native.Windows;

/// <summary>
/// Windows Registry (advapi32.dll) bindings from winreg.h.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=1C210F
// Hairs-Human:        PENDING
public static partial class RegistryNative
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=E2C194
    // Hairs-Human:        PENDING
    public static readonly IntPtr HkeyCurrentUser = unchecked((IntPtr)0x80000001);
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=ED07CC
    // Hairs-Human:        PENDING
    public static readonly IntPtr HkeyLocalMachine = unchecked((IntPtr)0x80000002);

    public const uint RrfRtRegDword = 0x00000010;
    public const int ErrorSuccess = 0;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=D38EB5
    // Hairs-Falsified-If: differs from LSTATUS RegGetValueW in winreg.h, or pcbData is not initialized to sizeof(int) before calling
    // Hairs-Human:        PENDING
    [LibraryImport("advapi32.dll", EntryPoint = "RegGetValueW", StringMarshalling = StringMarshalling.Utf16, SetLastError = false)]
    public static partial int RegGetValue(
        IntPtr hkey,
        string? subKey,
        string? value,
        uint flags,
        out uint type,
        out int data,
        ref uint pcbData);
}
