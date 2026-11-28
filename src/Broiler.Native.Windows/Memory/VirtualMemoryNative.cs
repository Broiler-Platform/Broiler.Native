// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   6
// Annotated:        6/6
// Exempt:           8
// Human-reviewed:   0/6
// IP risk:          Low
// Security risk:    Critical
// Criteria:         4/4
// Resource impact:  5/10 max
// Unverified:       6
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Runtime.InteropServices;

namespace Broiler.Native.Windows.Memory;

/// <summary>
/// Windows virtual memory and instruction cache bindings from memoryapi.h and processthreadsapi.h.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=2C320E
// Hairs-Human:        PENDING
public static unsafe partial class VirtualMemoryNative
{
    public const uint MemCommit = 0x00001000;
    public const uint MemReserve = 0x00002000;
    public const uint MemRelease = 0x00008000;

    public const uint PageNoAccess = 0x01;
    public const uint PageReadOnly = 0x02;
    public const uint PageReadWrite = 0x04;
    public const uint PageExecuteRead = 0x20;
    public const uint PageExecuteReadWrite = 0x40;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=5; CS=10; CL=1; Fingerprint=2EEA17
    // Hairs-Falsified-If: differs from LPVOID VirtualAlloc(LPVOID, SIZE_T, DWORD, DWORD) in memoryapi.h, or allocates PAGE_EXECUTE_READWRITE without W^X enforcement
    // Hairs-Human:        PENDING
    [LibraryImport("kernel32.dll", EntryPoint = "VirtualAlloc", SetLastError = true)]
    public static partial void* VirtualAlloc(void* address, nuint size, uint allocationType, uint protect);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; CS=10; CL=1; Fingerprint=18AEA2
    // Hairs-Falsified-If: differs from BOOL VirtualProtect(LPVOID, SIZE_T, DWORD, PDWORD) in memoryapi.h, or oldProtect is null/invalid
    // Hairs-Human:        PENDING
    [LibraryImport("kernel32.dll", EntryPoint = "VirtualProtect", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool VirtualProtect(void* address, nuint size, uint newProtect, uint* oldProtect);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=B33DAD
    // Hairs-Falsified-If: differs from BOOL VirtualFree(LPVOID, SIZE_T, DWORD) in memoryapi.h, or frees memory with non-zero size when MEM_RELEASE is set
    // Hairs-Human:        PENDING
    [LibraryImport("kernel32.dll", EntryPoint = "VirtualFree", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool VirtualFree(void* address, nuint size, uint freeType);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=10587E
    // Hairs-Falsified-If: differs from BOOL FlushInstructionCache(HANDLE, LPCVOID, SIZE_T) in processthreadsapi.h
    // Hairs-Human:        PENDING
    [LibraryImport("kernel32.dll", EntryPoint = "FlushInstructionCache", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool FlushInstructionCache(void* process, void* baseAddress, nuint size);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=B142D4
    // Hairs-Human:        PENDING
    [LibraryImport("kernel32.dll", EntryPoint = "GetCurrentProcess")]
    public static partial void* GetCurrentProcess();
}
