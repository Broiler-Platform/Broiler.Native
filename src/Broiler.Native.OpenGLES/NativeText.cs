// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           1
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Critical
// Criteria:         4/4
// Resource impact:  2/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Text;

namespace Broiler.Native.OpenGLES;

/// <summary>Texts as C wants them: UTF-8 with a zero at the end.</summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=9; CL=1; Fingerprint=736AFC
// Hairs-Falsified-If: a text leaves this class without a zero at its end
// Hairs-Human:        PENDING
internal static unsafe class NativeText
{
    /// <summary>How many bytes of the stack a text may take. Names of variables hardly ever need more.</summary>
    public const int ShortLength = 256;

    /// <summary>A text as UTF-8 with a zero at its end, in the buffer if there is room.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=9; CL=1; Fingerprint=923915
    // Hairs-Falsified-If: it accepts a text with a zero inside, or writes beyond the buffer when the UTF-8 form is exactly as long as the buffer
    // Hairs-Human:        PENDING
    public static Span<byte> Encode(string text, Span<byte> buffer)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (text.Contains('\0'))
            throw new ArgumentException("A text for the driver cannot contain a zero, because a zero ends it.", nameof(text));
        int length = Encoding.UTF8.GetByteCount(text);
        if (length >= buffer.Length)
            buffer = new byte[length + 1];
        Encoding.UTF8.GetBytes(text, buffer);
        buffer[length] = 0;
        return buffer[..(length + 1)];
    }

    /// <summary>Several texts, one after the other, each with a zero at its end.</summary>
    /// <param name="starts">Where each begins, counted from the first.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=9; CL=1; Fingerprint=D31AEF
    // Hairs-Falsified-If: an entry of starts is not the place of the first byte of its text, or the array is shorter than all texts with their zeros
    // Hairs-Human:        PENDING
    public static byte[] Encode(ReadOnlySpan<string> texts, out nint[] starts)
    {
        starts = new nint[texts.Length];
        int length = 0;
        for (int i = 0; i < texts.Length; i++)
        {
            starts[i] = length;
            length = checked(length + Encoding.UTF8.GetByteCount(texts[i]) + 1);
        }

        var all = new byte[length];
        for (int i = 0; i < texts.Length; i++)
            Encode(texts[i], all.AsSpan((int)starts[i]));
        return all;
    }

    /// <summary>Turns the starts of texts into addresses. The texts have to stay pinned.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; CS=9; CL=1; Fingerprint=BF5930
    // Hairs-Falsified-If: the addresses are used after the texts are no longer pinned
    // Hairs-Human:        PENDING
    public static nint[] ToAddresses(byte* texts, nint[] starts)
    {
        for (int i = 0; i < starts.Length; i++)
            starts[i] += (nint)texts;
        return starts;
    }
}
