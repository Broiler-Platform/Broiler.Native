// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   6
// Annotated:        6/6
// Exempt:           18
// Human-reviewed:   0/6
// IP risk:          Low
// Security risk:    Critical
// Criteria:         5/5
// Resource impact:  2/10 max
// Unverified:       6
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Broiler.Native.Windows.Credentials;

/// <summary>
/// Windows Credential Manager (advapi32.dll) bindings from wincred.h.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=F8689F
// Hairs-Human:        PENDING
public static partial class CredentialNative
{
    public const uint CredTypeGeneric = 1;
    public const uint CredPersistSession = 1;
    public const uint CredPersistLocalMachine = 2;
    public const uint CredPersistEnterprise = 3;
    public const int CredMaxCredentialBlobSize = 2560;
    public const int ErrorNotFound = 1168;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=65AA24
    // Hairs-Falsified-If: field layout or CharSet.Unicode marshalling differs from CREDENTIALW in wincred.h, causing CredentialBlob or string pointers to be misread
    // Hairs-Human:        PENDING
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct CREDENTIAL
    {
        public uint Flags;
        public uint Type;
        public string? TargetName;
        public string? Comment;
        public FILETIME LastWritten;
        public uint CredentialBlobSize;
        public IntPtr CredentialBlob;
        public uint Persist;
        public uint AttributeCount;
        public IntPtr Attributes;
        public string? TargetAlias;
        public string? UserName;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=956F92
    // Hairs-Falsified-If: differs from BOOL CredReadW(LPCWSTR TargetName, DWORD Type, DWORD Flags, PCREDENTIALW *Credential) in wincred.h, or the returned buffer is not freed with CredFree
    // Hairs-Human:        PENDING
    [LibraryImport("advapi32.dll", EntryPoint = "CredReadW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool CredRead(string target, uint type, uint flags, out IntPtr credential);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=AA7E69
    // Hairs-Falsified-If: differs from BOOL CredWriteW(PCREDENTIALW Credential, DWORD Flags) in wincred.h
    // Hairs-Human:        PENDING
    [DllImport("advapi32.dll", EntryPoint = "CredWriteW", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool CredWrite(ref CREDENTIAL credential, uint flags);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=5CF218
    // Hairs-Falsified-If: differs from BOOL CredDeleteW(LPCWSTR TargetName, DWORD Type, DWORD Flags) in wincred.h
    // Hairs-Human:        PENDING
    [LibraryImport("advapi32.dll", EntryPoint = "CredDeleteW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool CredDelete(string target, uint type, uint flags);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; CS=10; CL=1; Fingerprint=B5722B
    // Hairs-Falsified-If: differs from VOID CredFree(PVOID Buffer) in wincred.h, or is called with a pointer not allocated by CredRead/CredEnumerate
    // Hairs-Human:        PENDING
    [LibraryImport("advapi32.dll")]
    public static partial void CredFree(IntPtr buffer);
}
