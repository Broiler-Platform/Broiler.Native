// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   10
// Annotated:        10/10
// Exempt:           20
// Human-reviewed:   3/10
// IP risk:          Low
// Security risk:    Critical
// Criteria:         10/10
// Resource impact:  3/10 max
// Unverified:       7
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace Broiler.Native.Linux.Input;

// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; CS=10; CL=1; Fingerprint=C79A53
// Hairs-Falsified-If: an import, ioctl request, or PollFd layout here differs from unistd.h, fcntl.h, poll.h, sys/ioctl.h, linux/input.h, or asm-generic/poll.h, or a buffer length is not bounded by the caller's array
// Hairs-Human:        PENDING
public static partial class LinuxNativeMethods
{
    public const int O_RDONLY = 0;
    public const int O_NONBLOCK = 0x800;
    public const int O_CLOEXEC = 0x80000;

    public const short POLLIN = 0x0001;
    public const short POLLERR = 0x0008;
    public const short POLLHUP = 0x0010;
    public const short POLLNVAL = 0x0020;

    public const int EINTR = 4;
    public const int EIO = 5;
    public const int EAGAIN = 11;
    public const int EACCES = 13;
    public const int EBUSY = 16;
    public const int ENODEV = 19;
    public const int ENOENT = 2;
    public const int EPERM = 1;

    private const nuint EVIOCSCLOCKID = 0x400445a0;
    private const int CLOCK_MONOTONIC = 1;

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=10; CL=1; Fingerprint=B96AC4
    // Hairs-Falsified-If: pathname reaches int open(const char *path, int flags, ...) in fcntl.h, the open(2) prototype, as other than the NUL-terminated UTF-8 bytes of the managed string, for example cut short at an embedded NUL
    // Hairs-Human:        MaiRat; Fingerprint=B96AC4
    [LibraryImport("libc", EntryPoint = "open", SetLastError = true)]
    public static partial int Open([MarshalAs(UnmanagedType.LPUTF8Str)] string pathname, int flags);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; CS=10; CL=1; Fingerprint=B87244
    // Hairs-Falsified-If: differs from ssize_t read(size_t count; int fd, void buf[count], size_t count) in unistd.h as read(2) gives it, or count is larger than the length of buffer
    // Hairs-Human:        MaiRat; Fingerprint=B87244
    [LibraryImport("libc", EntryPoint = "read", SetLastError = true)]
    public static partial nint Read(int fd, byte[] buffer, nuint count);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=10; CL=1; Fingerprint=D0C8DE
    // Hairs-Falsified-If: differs from int poll(struct pollfd *fds, nfds_t nfds, int timeout) in poll.h as poll(2) gives it, or nfds is larger than the length of fds
    // Hairs-Human:        MaiRat; Fingerprint=D0C8DE
    [LibraryImport("libc", EntryPoint = "poll", SetLastError = true)]
    public static partial int Poll([In, Out] PollFd[] fds, nuint nfds, int timeout);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=E09054
    // Hairs-Falsified-If: differs from int ioctl(int fd, unsigned long op, ...) in sys/ioctl.h as ioctl(2) gives it for glibc, or the third argument is not a pointer to the int that EVIOCSCLOCKID, _IOW('E', 0xa0, int) in linux/input.h, reads
    // Hairs-Human:        PENDING
    [LibraryImport("libc", EntryPoint = "ioctl", SetLastError = true)]
    private static partial int IoctlClockId(int fd, nuint request, ref int clockId);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; CS=10; CL=1; Fingerprint=7FA6C0
    // Hairs-Falsified-If: differs from int ioctl(int fd, unsigned long op, ...) in sys/ioctl.h as ioctl(2) gives it for glibc, or absInfo is shorter than the 24-byte struct input_absinfo of six __s32 fields that EVIOCGABS(abs), _IOR('E', 0x40 + (abs), struct input_absinfo) in linux/input.h, writes through the third argument
    // Hairs-Human:        PENDING
    [LibraryImport("libc", EntryPoint = "ioctl", SetLastError = true)]
    private static partial int IoctlAbsInfo(int fd, nuint request, byte[] absInfo);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=3DDB0B
    // Hairs-Falsified-If: an EVIOCSCLOCKID ioctl that fails with -1 makes the method return true, so callers treat CLOCK_REALTIME event timestamps as monotonic
    // Hairs-Human:        PENDING
    public static bool TrySetMonotonicClock(int fd)
    {
        int clockId = CLOCK_MONOTONIC;
        return IoctlClockId(fd, EVIOCSCLOCKID, ref clockId) == 0;
    }

    /// <summary>
    /// Reads a `struct input_absinfo` for an absolute axis via EVIOCGABS so
    /// touchpad deltas can be normalized against the pad's real range/resolution.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=10; CL=1; Fingerprint=77BE13
    // Hairs-Falsified-If: the buffer allocated here is shorter than the 24-byte size EviocgAbs encodes in the request, so the kernel copy of struct input_absinfo runs past the end of the array
    // Hairs-Human:        PENDING
    public static bool TryGetAbsInfo(int fd, ushort absCode, out int minimum, out int maximum, out int resolution)
    {
        minimum = 0;
        maximum = 0;
        resolution = 0;

        // struct input_absinfo { int32 value, minimum, maximum, fuzz, flat, resolution; } => 24 bytes
        byte[] buffer = new byte[24];
        if (IoctlAbsInfo(fd, EviocgAbs(absCode), buffer) < 0)
            return false;

        minimum = BinaryPrimitives.ReadInt32LittleEndian(buffer.AsSpan(4, 4));
        maximum = BinaryPrimitives.ReadInt32LittleEndian(buffer.AsSpan(8, 4));
        resolution = BinaryPrimitives.ReadInt32LittleEndian(buffer.AsSpan(20, 4));

        return true;
    }

    // EVIOCGABS(abs) = _IOR('E', 0x40 + abs, struct input_absinfo)
    // _IOC(dir=2 read, type='E'=0x45, nr=0x40+abs, size=24).
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; CS=10; CL=1; Fingerprint=817AD7
    // Hairs-Falsified-If: an abs argument above ABS_MAX (0x3f) is encoded without rejection, and 0xC6 yields 0x80184506, which is EVIOCGNAME(24) rather than an EVIOCGABS request
    // Hairs-Human:        PENDING
    private static nuint EviocgAbs(ushort abs) => (2u << 30) | (24u << 16) | ((uint)'E' << 8) | (0x40u + abs);

    // Hairs-AI:           Origin=AI; IP=None; Security=Critical; Resources=0; CS=10; CL=1; Fingerprint=D2661F
    // Hairs-Falsified-If: Marshal.SizeOf of PollFd is not 8, or Marshal.OffsetOf puts Events and Revents anywhere but 4 and 6, against struct pollfd { int fd; short events; short revents; } in asm-generic/poll.h
    // Hairs-Human:        PENDING
    [StructLayout(LayoutKind.Sequential)]
    public struct PollFd
    {
        public int Fd;
        public short Events;
        public short Revents;
    }
}
