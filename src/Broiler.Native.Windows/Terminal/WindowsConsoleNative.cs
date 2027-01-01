// SPDX-License-Identifier: Apache-2.0

using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;

namespace Broiler.Native.Windows.Terminal;

[Flags]
public enum ConsoleOutputMode : uint
{
    ProcessedOutput = 0x0001,
    WrapAtEndOfLine = 0x0002,
    VirtualTerminalProcessing = 0x0004,
    DisableNewlineAutoReturn = 0x0008,
}

/// <summary>Bindings for the console attached to standard output.</summary>
[SupportedOSPlatform("windows")]
public static partial class WindowsConsoleNative
{
    private const int StandardOutputHandle = -11;

    /// <summary>Gets the borrowed standard-output console handle and its current output mode.</summary>
    public static bool TryGetOutput(out nint handle, out ConsoleOutputMode mode)
    {
        handle = GetStdHandle(StandardOutputHandle);
        mode = default;
        if (handle == 0 || handle == -1 || !GetConsoleMode(handle, out mode))
        {
            handle = 0;
            return false;
        }

        return true;
    }

    /// <summary>Gets the visible console window size in cells.</summary>
    public static bool TryGetSize(nint handle, out int columns, out int rows)
    {
        columns = rows = 0;
        if (!GetConsoleScreenBufferInfo(handle, out ScreenBufferInfo info))
            return false;

        columns = info.Window.Right - info.Window.Left + 1;
        rows = info.Window.Bottom - info.Window.Top + 1;
        return columns > 0 && rows > 0;
    }

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool SetConsoleMode(nint handle, ConsoleOutputMode mode);

    /// <summary>Writes UTF-16 to a console handle, retrying short writes.</summary>
    public static unsafe void Write(nint handle, ReadOnlySpan<char> text, CancellationToken cancellationToken = default)
    {
        // Keep individual calls small for console hosts with limited write buffers.
        const int maxChunkLength = 16 * 1024;
        while (!text.IsEmpty)
        {
            cancellationToken.ThrowIfCancellationRequested();
            int length = Math.Min(text.Length, maxChunkLength);
            if (length < text.Length && char.IsHighSurrogate(text[length - 1]) && char.IsLowSurrogate(text[length]))
                length--;

            fixed (char* buffer = text)
            {
                if (!WriteConsole(handle, buffer, (uint)length, out uint written, 0))
                    throw new IOException("Unable to write to the Windows console.", new Win32Exception(Marshal.GetLastPInvokeError()));

                if (written == 0 || written > length)
                    throw new IOException("The Windows console reported an invalid write count.");

                text = text[(int)written..];
            }
        }
    }

    [LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial nint GetStdHandle(int standardHandle);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetConsoleMode(nint handle, out ConsoleOutputMode mode);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetConsoleScreenBufferInfo(nint handle, out ScreenBufferInfo info);

    [LibraryImport("kernel32.dll", EntryPoint = "WriteConsoleW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static unsafe partial bool WriteConsole(nint handle, char* buffer, uint count, out uint written, nint reserved);

    [StructLayout(LayoutKind.Sequential)]
    private struct Coord
    {
        public short X;
        public short Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SmallRect
    {
        public short Left;
        public short Top;
        public short Right;
        public short Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ScreenBufferInfo
    {
        public Coord Size;
        public Coord CursorPosition;
        public ushort Attributes;
        public SmallRect Window;
        public Coord MaximumWindowSize;
    }
}
