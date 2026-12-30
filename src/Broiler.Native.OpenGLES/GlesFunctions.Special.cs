// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   10
// Annotated:        10/10
// Exempt:           0
// Human-reviewed:   0/10
// IP risk:          Low
// Security risk:    Critical
// Criteria:         10/10
// Resource impact:  5/10 max
// Unverified:       10
//
// GENERATED - DO NOT EDIT MANUALLY

using System;

namespace Broiler.Native.OpenGLES;

// The commands that need code of their own. commands.json says why for each of them.
// Hairs-AI:           Origin=AI; Spec=ADR-0002; IP=Low; Security=Critical; Resources=5; CS=9; CL=2; Fingerprint=121FD0
// Hairs-Falsified-If: a public method takes or returns a pointer, or hands over the address of a span whose length the driver neither learns nor may take for granted, without the mark of UncheckedLengthAttribute
// Hairs-Human:        PENDING
public sealed unsafe partial class GlesFunctions
{
    /// <summary><c>void glBufferData(GLenum target, GLsizeiptr size, const void *data, GLenum usage)</c></summary>
    /// <remarks>Reserves memory and puts nothing in it. What it contains is undefined.</remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=5; CS=10; CL=1; Fingerprint=FB0DCC
    // Hairs-Falsified-If: data reaches glBufferData as anything but a null pointer, so that the driver copies memory of the process
    // Hairs-Human:        PENDING
    public void BufferData(uint target, nint size, uint usage) => _glBufferData(target, size, null, usage);

    /// <summary><c>void glDebugMessageInsert(GLenum source, GLenum type, GLuint id, GLenum severity, GLsizei length, const GLchar *buf)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=9C6668
    // Hairs-Falsified-If: length counts the zero behind the text, or a context without HasDebugOutput gets the call
    // Hairs-Human:        PENDING
    public void DebugMessageInsert(uint source, uint type, uint id, uint severity, string message)
    {
        Guard.Has(HasDebugOutput, nameof(HasDebugOutput));
        Span<byte> text = NativeText.Encode(message, stackalloc byte[NativeText.ShortLength]);
        fixed (byte* pText = text)
            _glDebugMessageInsert(source, type, id, severity, text.Length - 1, pText);
    }

    /// <summary><c>void glEGLImageTargetTexStorageEXT(GLenum target, GLeglImageOES image, const GLint* attrib_list)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=2; Fingerprint=83AE0F
    // Hairs-Falsified-If: attrib_list reaches the driver as anything but a null pointer, or a context without HasEglImageStorage gets the call
    // Hairs-Human:        PENDING
    public void EGLImageTargetTexStorageEXT(uint target, nint image)
    {
        Guard.Has(HasEglImageStorage, nameof(HasEglImageStorage));
        _glEGLImageTargetTexStorageEXT(target, image, null);
    }

    /// <summary><c>void glGetActiveUniformBlockiv(GLuint program, GLuint uniformBlockIndex, GLenum pname, GLint *params)</c></summary>
    /// <param name="params">For GL_UNIFORM_BLOCK_ACTIVE_UNIFORM_INDICES one value for each uniform of the block, otherwise one.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=9; CL=1; Fingerprint=9527D6
    // Hairs-Falsified-If: for GL_UNIFORM_BLOCK_ACTIVE_UNIFORM_INDICES it accepts fewer places than GL_UNIFORM_BLOCK_ACTIVE_UNIFORMS says, so that the driver writes beyond the span
    // Hairs-Human:        PENDING
    public void GetActiveUniformBlockiv(uint program, uint uniformBlockIndex, uint pname, Span<int> @params)
    {
        int needed = 1;
        if (pname == GlesConstants.GL_UNIFORM_BLOCK_ACTIVE_UNIFORM_INDICES)
            _glGetActiveUniformBlockiv(program, uniformBlockIndex, GlesConstants.GL_UNIFORM_BLOCK_ACTIVE_UNIFORMS, &needed);
        Guard.AtLeast(@params.Length, needed, nameof(@params));
        fixed (int* pParams = @params)
            _glGetActiveUniformBlockiv(program, uniformBlockIndex, pname, pParams);
    }

    /// <summary><c>void glGetUniformIndices(GLuint program, GLsizei uniformCount, const GLchar *const*uniformNames, GLuint *uniformIndices)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=9; CL=1; Fingerprint=F60176
    // Hairs-Falsified-If: it accepts fewer places than names, or the names can move while the driver reads them
    // Hairs-Human:        PENDING
    public void GetUniformIndices(uint program, ReadOnlySpan<string> uniformNames, Span<uint> uniformIndices)
    {
        Guard.Same(uniformNames.Length, uniformIndices.Length, nameof(uniformIndices));
        fixed (byte* pTexts = NativeText.Encode(uniformNames, out nint[] starts))
        fixed (nint* pStarts = NativeText.ToAddresses(pTexts, starts))
        fixed (uint* pUniformIndices = uniformIndices)
            _glGetUniformIndices(program, uniformNames.Length, (byte**)pStarts, pUniformIndices);
    }

    /// <summary><c>void glReadPixels(GLint x, GLint y, GLsizei width, GLsizei height, GLenum format, GLenum type, void *pixels)</c></summary>
    /// <remarks>
    /// With <see cref="HasRobustness"/> the driver learns the length, and refuses to write beyond the end.
    /// </remarks>
    /// <param name="pixels">
    /// As many bytes as the driver writes for this size, format and type with the GL_PACK settings of the
    /// context. No buffer may be bound to GL_PIXEL_PACK_BUFFER.
    /// </param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=4; CS=9; CL=1; Fingerprint=3F7B57
    // Hairs-Falsified-If: a context with HasRobustness gets glReadPixels, or glReadnPixels with a length greater than that of the span
    // Hairs-Human:        PENDING
    public void ReadPixels(int x, int y, int width, int height, uint format, uint type, [UncheckedLength] Span<byte> pixels)
    {
        fixed (byte* pPixels = pixels)
        {
            if (HasRobustness)
                _glReadnPixels(x, y, width, height, format, type, pixels.Length, pPixels);
            else
                _glReadPixels(x, y, width, height, format, type, pPixels);
        }
    }

    /// <summary><c>void glReadPixels(GLint x, GLint y, GLsizei width, GLsizei height, GLenum format, GLenum type, void *pixels)</c></summary>
    /// <param name="offset">An offset into the buffer that is bound to GL_PIXEL_PACK_BUFFER. If there is none, the driver takes it for an address.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=3; CS=9; CL=1; Fingerprint=3081AF
    // Hairs-Falsified-If: offset changes on its way to the driver, or the documentation does not say that it is an address if no buffer is bound to GL_PIXEL_PACK_BUFFER
    // Hairs-Human:        PENDING
    public void ReadPixelsToBuffer(int x, int y, int width, int height, uint format, uint type, nint offset) =>
        _glReadPixels(x, y, width, height, format, type, (void*)offset);

    /// <summary><c>void glShaderSource(GLuint shader, GLsizei count, const GLchar *const*string, const GLint *length)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=9; CL=1; Fingerprint=5D2BA8
    // Hairs-Falsified-If: length is greater than the number of bytes of the text, or the text can move while the driver copies it
    // Hairs-Human:        PENDING
    public void ShaderSource(uint shader, string source)
    {
        Span<byte> text = NativeText.Encode(source, stackalloc byte[NativeText.ShortLength]);
        int length = text.Length - 1;
        fixed (byte* pText = text)
        {
            byte* start = pText;
            _glShaderSource(shader, 1, &start, &length);
        }
    }

    /// <summary><c>void glTransformFeedbackVaryings(GLuint program, GLsizei count, const GLchar *const*varyings, GLenum bufferMode)</c></summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=9; CL=1; Fingerprint=21B811
    // Hairs-Falsified-If: count is greater than the number of texts, or an address leads anywhere but to the start of its text
    // Hairs-Human:        PENDING
    public void TransformFeedbackVaryings(uint program, ReadOnlySpan<string> varyings, uint bufferMode)
    {
        fixed (byte* pTexts = NativeText.Encode(varyings, out nint[] starts))
        fixed (nint* pStarts = NativeText.ToAddresses(pTexts, starts))
            _glTransformFeedbackVaryings(program, varyings.Length, (byte**)pStarts, bufferMode);
    }
}
