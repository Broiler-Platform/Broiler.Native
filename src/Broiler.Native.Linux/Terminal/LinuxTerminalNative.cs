// SPDX-License-Identifier: Apache-2.0

using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Broiler.Native.Linux.Terminal;

/// <summary>Queries the terminal attached to a Linux file descriptor.</summary>
[SupportedOSPlatform("linux")]
public static partial class LinuxTerminalNative
{
    // Linux x86, x64, Arm and Arm64 use the asm-generic TIOCGWINSZ request.
    private const nuint GetWindowSize = 0x5413;

    [LibraryImport("libc", EntryPoint = "isatty")]
    private static partial int IsATty(int descriptor);

    [LibraryImport("libc", EntryPoint = "ioctl", SetLastError = true)]
    private static partial int Ioctl(int descriptor, nuint request, out WindowSize size);

    public static bool IsTerminal(int descriptor) => IsATty(descriptor) == 1;

    /// <summary>Returns the current cell dimensions on the supported Linux architectures.</summary>
    public static bool TryGetSize(int descriptor, out int columns, out int rows)
    {
        columns = rows = 0;
        if (RuntimeInformation.ProcessArchitecture is not
            (Architecture.X86 or Architecture.X64 or Architecture.Arm or Architecture.Arm64))
            return false;

        int result;
        WindowSize size;
        do
        {
            result = Ioctl(descriptor, GetWindowSize, out size);
        }
        while (result == -1 && Marshal.GetLastPInvokeError() == 4); // EINTR

        if (result != 0 || size.Columns == 0 || size.Rows == 0)
            return false;

        columns = size.Columns;
        rows = size.Rows;
        return true;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowSize
    {
        public ushort Rows;
        public ushort Columns;
        public ushort PixelWidth;
        public ushort PixelHeight;
    }
}
