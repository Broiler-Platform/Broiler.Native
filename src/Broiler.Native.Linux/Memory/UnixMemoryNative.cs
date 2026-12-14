// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           7
// Human-reviewed:   4/4
// IP risk:          Low
// Security risk:    Critical
// Criteria:         3/3
// Resource impact:  5/10 max
// Unverified:       0
//
// GENERATED - DO NOT EDIT MANUALLY

using System.Runtime.InteropServices;

namespace Broiler.Native.Linux.Memory;

/// <summary>
/// POSIX memory mapping bindings from sys/mman.h (libc).
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=112BAC
// Hairs-Human:        MaiRat; Fingerprint=112BAC
public static unsafe partial class UnixMemoryNative
{
    public const int ProtNone = 0x0;
    public const int ProtRead = 0x1;
    public const int ProtWrite = 0x2;
    public const int ProtExec = 0x4;

    public const int MapPrivate = 0x02;
    public const int MapAnonymousLinux = 0x20;
    public const int MapAnonymousMacOs = 0x1000;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=5; CS=10; CL=1; Fingerprint=34ED90
    // Hairs-Falsified-If: differs from void *mmap(void *addr, size_t length, int prot, int flags, int fd, off_t offset) in sys/mman.h, or maps executable+writable memory without W^X enforcement
    // Hairs-Human:        MaiRat; Fingerprint=34ED90
    [LibraryImport("libc", EntryPoint = "mmap", SetLastError = true)]
    public static partial void* Mmap(void* address, nuint length, int protect, int flags, int descriptor, nint offset);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; CS=10; CL=1; Fingerprint=B16874
    // Hairs-Falsified-If: differs from int mprotect(void *addr, size_t len, int prot) in sys/mman.h, or fails to validate page-aligned address and length
    // Hairs-Human:        MaiRat; Fingerprint=B16874
    [LibraryImport("libc", EntryPoint = "mprotect", SetLastError = true)]
    public static partial int Mprotect(void* address, nuint length, int protect);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=C7DB4F
    // Hairs-Falsified-If: differs from int munmap(void *addr, size_t length) in sys/mman.h, or unmaps a region still referenced by live code
    // Hairs-Human:        MaiRat; Fingerprint=C7DB4F
    [LibraryImport("libc", EntryPoint = "munmap", SetLastError = true)]
    public static partial int Munmap(void* address, nuint length);
}
