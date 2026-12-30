// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           4
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    Critical
// Criteria:         4/4
// Resource impact:  0/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Diagnostics.CodeAnalysis;

namespace Broiler.Native.OpenGLES;

/// <summary>
/// The checks between a caller's mistake and a driver that would read or write beyond the end of
/// something, or jump to an address that does not exist.
/// </summary>
/// <remarks>
/// What throws is a method of its own. Otherwise the compiler puts it into every method that makes the
/// check, and each call pays for clearing the memory that the message would need: 100 ns instead of 4.
/// </remarks>
// Hairs-AI:           Origin=AI; Spec=ADR-0002; IP=Low; Security=Critical; Resources=0; CS=10; CL=1; Fingerprint=32B7B8
// Hairs-Falsified-If: a caller can pass one of these checks with spans beyond whose end the driver then reads or writes
// Hairs-Human:        PENDING
internal static class Guard
{
    /// <summary>The driver has the commands of a group.</summary>
    /// <param name="flag">The property that says so.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; CS=10; CL=1; Fingerprint=96425D
    // Hairs-Falsified-If: it returns although the command is not there, so that a call goes through a null pointer
    // Hairs-Human:        PENDING
    public static void Has(bool isThere, string flag)
    {
        if (!isThere)
            ThrowMissing(flag);
    }

    /// <summary>A span is as long as the driver takes for granted.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; CS=10; CL=1; Fingerprint=4225AA
    // Hairs-Falsified-If: it returns for a length that is smaller than what is needed
    // Hairs-Human:        PENDING
    public static void AtLeast(int length, int needed, string name)
    {
        if (length < needed)
            ThrowTooShort(length, needed, name);
    }

    /// <summary>A span has no part of a vector or a matrix at its end. The driver only learns how many there are.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; CS=10; CL=1; Fingerprint=9A42F9
    // Hairs-Human:        PENDING
    public static void Whole(int length, int elements, string name)
    {
        if (length % elements != 0)
            ThrowNotWhole(length, elements, name);
    }

    /// <summary>Two spans have the same length. The driver only learns one of them.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; CS=10; CL=1; Fingerprint=F425EF
    // Hairs-Falsified-If: it returns for two different lengths, although the driver takes the first for both
    // Hairs-Human:        PENDING
    public static void Same(int expected, int length, string name)
    {
        if (length != expected)
            ThrowNotSame(expected, length, name);
    }

    [DoesNotReturn]
    private static void ThrowMissing(string flag) =>
        throw new NotSupportedException($"The driver does not have this command. {flag} says so.");

    [DoesNotReturn]
    private static void ThrowTooShort(int length, int needed, string name) =>
        throw new ArgumentException($"The driver needs room for {needed} values, not {length}.", name);

    [DoesNotReturn]
    private static void ThrowNotWhole(int length, int elements, string name) =>
        throw new ArgumentException($"{length} values cannot be split into groups of {elements}.", name);

    [DoesNotReturn]
    private static void ThrowNotSame(int expected, int length, string name) =>
        throw new ArgumentException($"The spans belong together, but one has {expected} values and the other {length}.", name);
}
