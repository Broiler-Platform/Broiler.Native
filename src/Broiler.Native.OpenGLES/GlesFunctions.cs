// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   4
// Annotated:        4/4
// Exempt:           4
// Human-reviewed:   0/4
// IP risk:          Low
// Security risk:    Critical
// Criteria:         3/3
// Resource impact:  5/10 max
// Unverified:       4
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;

namespace Broiler.Native.OpenGLES;

/// <summary>
/// The commands of OpenGL ES 3.0, and of the extensions that a driver may have on top. A context of
/// desktop OpenGL 4.3 or later has them too.
/// </summary>
/// <remarks>
/// <para>The names are those of C without <c>gl</c>. Spans take the place of pointers and of the counts
/// that belong to them, so no caller needs unsafe code. What depends on the state of the driver is not
/// checked here: a parameter with <see cref="UncheckedLengthAttribute"/> needs the right length, and an
/// offset needs the buffer that it is meant for.</para>
/// <para>One table belongs to one context and works only while that context is current on the calling
/// thread. Errors stay in the driver until <see cref="GetError"/> asks for them.</para>
/// </remarks>
// Hairs-AI:           Origin=AI; Spec=ADR-0002; IP=Low; Security=Critical; Resources=5; CS=9; CL=2; Fingerprint=121FD0
// Hairs-Falsified-If: a public method takes or returns a pointer, or hands over the address of a span whose length the driver neither learns nor may take for granted, without the mark of UncheckedLengthAttribute
// Hairs-Human:        PENDING
public sealed unsafe partial class GlesFunctions
{
    /// <summary>
    /// How many values the longest state of OpenGL ES 3.0 has: a matrix of four by four. Three lists of
    /// formats can be longer, and <see cref="RequireRoomForList"/> knows them.
    /// </summary>
    private const int LargestState = 16;

    /// <summary>The context is one of desktop OpenGL, not of OpenGL ES.</summary>
    public bool IsDesktop { get; }

    /// <summary>The version of the context, such as 3.2, or 4.6 on a desktop context.</summary>
    public Version Version { get; }

    /// <summary>The names of all extensions that the context has.</summary>
    public IReadOnlySet<string> Extensions { get; }

    /// <summary>Finds the commands of the context that is current on this thread.</summary>
    /// <param name="getProcAddress">
    /// Gives the address of a command, or zero. <see cref="GlesLibrary.GetProcAddress"/> does that for EGL.
    /// </param>
    /// <exception cref="GlesException">
    /// No context is current, it is too old, or it lacks commands. The message names all that are missing.
    /// </exception>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; CS=9; CL=1; Fingerprint=679126
    // Hairs-Falsified-If: it returns a table although the context is older than OpenGL ES 3.0 and desktop OpenGL 4.3, or although one of the 246 commands has no address
    // Hairs-Human:        PENDING
    public static GlesFunctions LoadCurrentContext(Func<string, nint> getProcAddress)
    {
        ArgumentNullException.ThrowIfNull(getProcAddress);
        return new GlesFunctions(new GlesLoader(getProcAddress));
    }

    // ---- what the generated methods share ----------------------------------------------------------

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=977E51
    // Hairs-Human:        PENDING
    private static byte ToByte(bool value) => value ? (byte)1 : (byte)0;

    /// <summary>Refuses a span that is too short for one of the three lists whose length only the driver knows.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=8; CL=2; Fingerprint=814927
    // Hairs-Falsified-If: a state of OpenGL ES 3.0 with more than 16 values is missing here, so that glGetIntegerv writes beyond the room that it gets
    // Hairs-Human:        PENDING
    private void RequireRoomForList(uint pname, int length)
    {
        uint counter = pname switch
        {
            GlesConstants.GL_COMPRESSED_TEXTURE_FORMATS => GlesConstants.GL_NUM_COMPRESSED_TEXTURE_FORMATS,
            GlesConstants.GL_PROGRAM_BINARY_FORMATS => GlesConstants.GL_NUM_PROGRAM_BINARY_FORMATS,
            GlesConstants.GL_SHADER_BINARY_FORMATS => GlesConstants.GL_NUM_SHADER_BINARY_FORMATS,
            _ => 0,
        };
        if (counter == 0)
            return;
        int needed = 0;
        _glGetIntegerv(counter, &needed);
        Guard.AtLeast(length, needed, "data");
    }
}
