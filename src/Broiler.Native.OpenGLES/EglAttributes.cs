// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           0
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    High
// Criteria:         5/5
// Resource impact:  1/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Native.OpenGLES;

/// <summary>
/// Lists of names and values as EGL reads them: up to a name that is EGL_NONE. Without that end, or with
/// a name that has no value, it would read on beyond the list.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=5E4F08
// Hairs-Falsified-If: EGL can read beyond the end of a list that comes from here, because its last name is not EGL_NONE (0x3038)
// Hairs-Human:        PENDING
internal static class EglAttributes
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=62E223
    // Hairs-Falsified-If: the result is not the given 32-bit attributes followed by EGL_NONE, or an odd number of them is accepted
    // Hairs-Human:        PENDING
    public static int[] WithEnd(ReadOnlySpan<int> attributes)
    {
        RequirePairs(attributes.Length);
        return [.. attributes, EglConstants.EGL_NONE];
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=E3727A
    // Hairs-Falsified-If: the result is not the given pointer-sized attributes followed by EGL_NONE, or an odd number of them is accepted
    // Hairs-Human:        PENDING
    public static nint[] WithEnd(ReadOnlySpan<nint> attributes)
    {
        RequirePairs(attributes.Length);
        return [.. attributes, EglConstants.EGL_NONE];
    }

    /// <summary>The same for the extensions that came before EGL 1.5. They take ints.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=263937
    // Hairs-Falsified-If: an attribute that does not fit into 32 bits is cut off instead of raising an OverflowException
    // Hairs-Human:        PENDING
    public static int[] NarrowWithEnd(ReadOnlySpan<nint> attributes)
    {
        var narrow = new int[attributes.Length];
        for (int i = 0; i < narrow.Length; i++)
            narrow[i] = checked((int)attributes[i]);
        return WithEnd(narrow);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=4D3311
    // Hairs-Falsified-If: it returns for an odd length, so that the last name has no value and EGL takes the end of the list for it
    // Hairs-Human:        PENDING
    private static void RequirePairs(int length)
    {
        if (length % 2 != 0)
            throw new ArgumentException("Attributes are names, each followed by its value.", "attributes");
    }
}
