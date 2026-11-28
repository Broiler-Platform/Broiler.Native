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
// Criteria:         2/2
// Resource impact:  2/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.InteropServices;

namespace Broiler.Native.Windows.Network;

/// <summary>
/// Windows IP Helper (iphlpapi.dll) socket table bindings from iphlpapi.h.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=702611
// Hairs-Human:        PENDING
public static partial class IpHelperNative
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=53079C
    // Hairs-Falsified-If: differs from DWORD GetExtendedTcpTable in iphlpapi.h, or caller passes a buffer smaller than the ref size parameter
    // Hairs-Human:        PENDING
    [LibraryImport("iphlpapi.dll")]
    public static partial uint GetExtendedTcpTable(
        IntPtr tcpTable,
        ref int size,
        [MarshalAs(UnmanagedType.Bool)] bool order,
        int addressFamily,
        int tableClass,
        uint reserved);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=A95F84
    // Hairs-Falsified-If: differs from DWORD GetExtendedUdpTable in iphlpapi.h, or caller passes a buffer smaller than the ref size parameter
    // Hairs-Human:        PENDING
    [LibraryImport("iphlpapi.dll")]
    public static partial uint GetExtendedUdpTable(
        IntPtr udpTable,
        ref int size,
        [MarshalAs(UnmanagedType.Bool)] bool order,
        int addressFamily,
        int tableClass,
        uint reserved);
}
