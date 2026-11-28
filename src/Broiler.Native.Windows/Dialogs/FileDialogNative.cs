// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   7
// Annotated:        7/7
// Exempt:           31
// Human-reviewed:   0/7
// IP risk:          Low
// Security risk:    Critical
// Criteria:         6/6
// Resource impact:  2/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.InteropServices;

namespace Broiler.Native.Windows.Dialogs;

/// <summary>
/// Windows common file and folder dialog bindings from commdlg.h and shlobj_core.h.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=67DC4C
// Hairs-Human:        PENDING
public static partial class FileDialogNative
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=374DF3
    // Hairs-Falsified-If: field order, sizes, or CharSet.Unicode layout differs from OPENFILENAMEW in commdlg.h, or StructureSize does not match Marshal.SizeOf<OPENFILENAME>()
    // Hairs-Human:        PENDING
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct OPENFILENAME
    {
        public int StructureSize;
        public IntPtr Owner;
        public IntPtr Instance;
        public IntPtr Filter;
        public IntPtr CustomFilter;
        public int MaxCustomFilter;
        public int FilterIndex;
        public IntPtr File;
        public int MaxFile;
        public IntPtr FileTitle;
        public int MaxFileTitle;
        public IntPtr InitialDirectory;
        public IntPtr Title;
        public int Flags;
        public short FileOffset;
        public short FileExtension;
        public IntPtr DefaultExtension;
        public IntPtr CustomData;
        public IntPtr Hook;
        public IntPtr TemplateName;
        public IntPtr ReservedPointer;
        public int ReservedInt;
        public int FlagsEx;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=1D8562
    // Hairs-Falsified-If: field order or sizes differ from BROWSEINFOW in shlobj_core.h
    // Hairs-Human:        PENDING
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct BROWSEINFO
    {
        public IntPtr Owner;
        public IntPtr Root;
        public IntPtr DisplayName;
        public IntPtr Title;
        public uint Flags;
        public IntPtr Callback;
        public IntPtr Parameter;
        public int Image;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=B74958
    // Hairs-Falsified-If: differs from BOOL GetOpenFileNameW(LPOPENFILENAMEW) in commdlg.h, or caller-provided File buffer size mismatches MaxFile
    // Hairs-Human:        PENDING
    [LibraryImport("comdlg32.dll", EntryPoint = "GetOpenFileNameW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool GetOpenFileName(ref OPENFILENAME openFileName);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=9ACB44
    // Hairs-Falsified-If: differs from BOOL GetSaveFileNameW(LPOPENFILENAMEW) in commdlg.h, or caller-provided File buffer size mismatches MaxFile
    // Hairs-Human:        PENDING
    [LibraryImport("comdlg32.dll", EntryPoint = "GetSaveFileNameW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool GetSaveFileName(ref OPENFILENAME openFileName);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=10; CL=1; Fingerprint=5EC8D9
    // Hairs-Falsified-If: differs from PIDLIST_ABSOLUTE SHBrowseForFolderW(LPBROWSEINFOW) in shlobj_core.h, or returned PIDL is not freed with CoTaskMemFree
    // Hairs-Human:        PENDING
    [LibraryImport("shell32.dll", EntryPoint = "SHBrowseForFolderW")]
    public static partial IntPtr SHBrowseForFolder(ref BROWSEINFO browseInfo);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=10; CL=1; Fingerprint=ABB7B3
    // Hairs-Falsified-If: differs from BOOL SHGetPathFromIDListEx(PCIDLIST_ABSOLUTE pidl, PWSTR pszPath, DWORD cchPath, GPFIDL_FLAGS uOpts) in shlobj_core.h, or length exceeds the allocated char* buffer
    // Hairs-Human:        PENDING
    [LibraryImport("shell32.dll", EntryPoint = "SHGetPathFromIDListEx")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static unsafe partial bool SHGetPathFromIDListEx(IntPtr pidl, char* path, int length, int options);
}
