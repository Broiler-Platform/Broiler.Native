// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   29
// Annotated:        29/29
// Exempt:           67
// Human-reviewed:   29/29
// IP risk:          Low
// Security risk:    Critical
// Criteria:         29/29
// Resource impact:  6/10 max
// Unverified:       0
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Runtime.InteropServices;

namespace Broiler.Native.Linux.OpenGL;

// Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=6; CS=9; CL=2; Fingerprint=B1E919
// Hairs-Falsified-If: an entry point here is paired with or declared as a delegate whose signature differs from its prototype in GL/glcorearb.h, or a GL call proceeds without a bound EGL context
// Hairs-Human:        MaiRat; Fingerprint=B1E919
public sealed class LinuxOpenGlFunctions
{
    public const int GL_NO_ERROR = 0;
    public const int GL_TEXTURE_2D = 0x0DE1;
    public const int GL_RGBA = 0x1908;
    public const int GL_RGBA8 = 0x8058;
    public const int GL_UNSIGNED_BYTE = 0x1401;
    public const int GL_TEXTURE_MIN_FILTER = 0x2801;
    public const int GL_TEXTURE_MAG_FILTER = 0x2800;
    public const int GL_TEXTURE_WRAP_S = 0x2802;
    public const int GL_TEXTURE_WRAP_T = 0x2803;
    public const int GL_LINEAR = 0x2601;
    public const int GL_NEAREST = 0x2600;
    public const int GL_CLAMP_TO_EDGE = 0x812F;
    public const int GL_FRAMEBUFFER = 0x8D40;
    public const int GL_READ_FRAMEBUFFER = 0x8CA8;
    public const int GL_DRAW_FRAMEBUFFER = 0x8CA9;
    public const int GL_COLOR_ATTACHMENT0 = 0x8CE0;
    public const int GL_FRAMEBUFFER_COMPLETE = 0x8CD5;
    public const int GL_COLOR_BUFFER_BIT = 0x4000;
    public const int GL_PACK_ALIGNMENT = 0x0D05;
    public const int GL_UNPACK_ALIGNMENT = 0x0CF5;
    public const int GL_SCISSOR_TEST = 0x0C11;
    public const uint GL_VENDOR = 0x1F00;
    public const uint GL_RENDERER = 0x1F01;
    public const uint GL_VERSION = 0x1F02;
    public const uint GL_SHADING_LANGUAGE_VERSION = 0x8B8C;

    private readonly GlGenTexturesProc _genTextures;
    private readonly GlDeleteTexturesProc _deleteTextures;
    private readonly GlBindTextureProc _bindTexture;
    private readonly GlTexParameteriProc _texParameteri;
    private readonly GlTexImage2DProc _texImage2D;
    private readonly GlGenFramebuffersProc _genFramebuffers;
    private readonly GlDeleteFramebuffersProc _deleteFramebuffers;
    private readonly GlBindFramebufferProc _bindFramebuffer;
    private readonly GlFramebufferTexture2DProc _framebufferTexture2D;
    private readonly GlCheckFramebufferStatusProc _checkFramebufferStatus;
    private readonly GlViewportProc _viewport;
    private readonly GlClearColorProc _clearColor;
    private readonly GlClearProc _clear;
    private readonly GlReadPixelsProc _readPixels;
    private readonly GlBlitFramebufferProc _blitFramebuffer;
    private readonly GlPixelStoreiProc _pixelStorei;
    private readonly GlEnableProc _enable;
    private readonly GlDisableProc _disable;
    private readonly GlScissorProc _scissor;
    private readonly GlFlushProc _flush;
    private readonly GlGetErrorProc _getError;
    private readonly GlGetStringProc _getString;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=9; CL=2; Fingerprint=A9BC99
    // Hairs-Falsified-If: an entry-point name is paired with a delegate type whose parameter list differs from that function's gl.h prototype (for example glReadPixels loaded as GlTexImage2DProc), so calls through that field hand the driver a mismatched argument list
    // Hairs-Human:        MaiRat; Fingerprint=A9BC99
    private LinuxOpenGlFunctions()
    {
        _genTextures = Load<GlGenTexturesProc>("glGenTextures");
        _deleteTextures = Load<GlDeleteTexturesProc>("glDeleteTextures");
        _bindTexture = Load<GlBindTextureProc>("glBindTexture");
        _texParameteri = Load<GlTexParameteriProc>("glTexParameteri");
        _texImage2D = Load<GlTexImage2DProc>("glTexImage2D");
        _genFramebuffers = Load<GlGenFramebuffersProc>("glGenFramebuffers");
        _deleteFramebuffers = Load<GlDeleteFramebuffersProc>("glDeleteFramebuffers");
        _bindFramebuffer = Load<GlBindFramebufferProc>("glBindFramebuffer");
        _framebufferTexture2D = Load<GlFramebufferTexture2DProc>("glFramebufferTexture2D");
        _checkFramebufferStatus = Load<GlCheckFramebufferStatusProc>("glCheckFramebufferStatus");
        _viewport = Load<GlViewportProc>("glViewport");
        _clearColor = Load<GlClearColorProc>("glClearColor");
        _clear = Load<GlClearProc>("glClear");
        _readPixels = Load<GlReadPixelsProc>("glReadPixels");
        _blitFramebuffer = Load<GlBlitFramebufferProc>("glBlitFramebuffer");
        _pixelStorei = Load<GlPixelStoreiProc>("glPixelStorei");
        _enable = Load<GlEnableProc>("glEnable");
        _disable = Load<GlDisableProc>("glDisable");
        _scissor = Load<GlScissorProc>("glScissor");
        _flush = Load<GlFlushProc>("glFlush");
        _getError = Load<GlGetErrorProc>("glGetError");
        _getString = Load<GlGetStringProc>("glGetString");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=9; CL=2; Fingerprint=9FD27C
    // Hairs-Falsified-If: it returns a function table when no EGL context is current on the calling thread, and the first GL call through that table dispatches into a driver with no context bound
    // Hairs-Human:        MaiRat; Fingerprint=9FD27C
    public static LinuxOpenGlFunctions LoadCurrentContext() => new();

    public void GenTextures(int n, out uint texture) => _genTextures(n, out texture);

    public void DeleteTextures(int n, ref uint texture) => _deleteTextures(n, ref texture);

    public void BindTexture(int target, uint texture) => _bindTexture(target, texture);

    public void TexParameteri(int target, int pname, int param) => _texParameteri(target, pname, param);

    public void TexImage2D(int target, int level, int internalFormat, int width, int height, int border, int format, int type, IntPtr pixels) =>
        _texImage2D(target, level, internalFormat, width, height, border, format, type, pixels);

    public void GenFramebuffers(int n, out uint framebuffer) => _genFramebuffers(n, out framebuffer);

    public void DeleteFramebuffers(int n, ref uint framebuffer) => _deleteFramebuffers(n, ref framebuffer);

    public void BindFramebuffer(int target, uint framebuffer) => _bindFramebuffer(target, framebuffer);

    public void FramebufferTexture2D(int target, int attachment, int textureTarget, uint texture, int level) =>
        _framebufferTexture2D(target, attachment, textureTarget, texture, level);

    public uint CheckFramebufferStatus(int target) => _checkFramebufferStatus(target);

    public void Viewport(int x, int y, int width, int height) => _viewport(x, y, width, height);

    public void ClearColor(float red, float green, float blue, float alpha) => _clearColor(red, green, blue, alpha);

    public void Clear(int mask) => _clear(mask);

    public void ReadPixels(int x, int y, int width, int height, int format, int type, IntPtr pixels) =>
        _readPixels(x, y, width, height, format, type, pixels);

    public void BlitFramebuffer(int srcX0, int srcY0, int srcX1, int srcY1, int dstX0, int dstY0, int dstX1, int dstY1, int mask, int filter) =>
        _blitFramebuffer(srcX0, srcY0, srcX1, srcY1, dstX0, dstY0, dstX1, dstY1, mask, filter);

    public void PixelStorei(int pname, int param) => _pixelStorei(pname, param);

    public void Enable(int cap) => _enable(cap);

    public void Disable(int cap) => _disable(cap);

    public void Scissor(int x, int y, int width, int height) => _scissor(x, y, width, height);

    public void Flush() => _flush();

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=9; CL=2; Fingerprint=525EF7
    // Hairs-Falsified-If: a NULL from glGetString, returned when no context is current, is passed to PtrToStringAnsi or reported as an empty string rather than as unavailable
    // Hairs-Human:        MaiRat; Fingerprint=525EF7
    public string GetString(uint name)
    {
        IntPtr value = _getString(name);
        return value == IntPtr.Zero
            ? "unavailable"
            : Marshal.PtrToStringAnsi(value) ?? "unavailable";
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=9; CL=2; Fingerprint=AAF5FB
    // Hairs-Falsified-If: two of the GL_VENDOR, GL_RENDERER, GL_VERSION and GL_SHADING_LANGUAGE_VERSION queries are passed in swapped positions, so Renderer holds the version string
    // Hairs-Human:        MaiRat; Fingerprint=AAF5FB
    public LinuxOpenGlDriverInfo GetDriverInfo() =>
        new(GetString(GL_VENDOR), GetString(GL_RENDERER), GetString(GL_VERSION), GetString(GL_SHADING_LANGUAGE_VERSION));

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=2; Fingerprint=470A06
    // Hairs-Falsified-If: glGetError is read only once, so when several error flags are recorded the remaining ones survive and a later ThrowIfError reports them against an unrelated operation
    // Hairs-Human:        MaiRat; Fingerprint=470A06
    public void ThrowIfError(string operation)
    {
        uint error = _getError();
        if (error != GL_NO_ERROR)
            throw new LinuxOpenGlException($"{operation} failed with OpenGL error 0x{error:X}.");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=9; CL=2; Fingerprint=0A9223
    // Hairs-Falsified-If: a function name the driver does not implement still yields a non-zero pointer from eglGetProcAddress, which EGL permits, so Load returns a delegate and the first call jumps into an unsupported entry
    // Hairs-Human:        MaiRat; Fingerprint=0A9223
    private static TDelegate Load<TDelegate>(string name) where TDelegate : Delegate
    {
        IntPtr address = LinuxEglNative.GetProcAddress(name);
        if (address == IntPtr.Zero)
            throw new LinuxOpenGlException($"OpenGL function {name} is not available from eglGetProcAddress.");

        return Marshal.GetDelegateForFunctionPointer<TDelegate>(address);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=9; CL=2; Fingerprint=A6564B
    // Hairs-Falsified-If: differs from void glGenTextures(GLsizei n, GLuint *textures) in GL/glcorearb.h, or n is greater than the 1 GLuint its out parameter holds
    // Hairs-Human:        MaiRat; Fingerprint=A6564B
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlGenTexturesProc(int n, out uint textures);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=9; CL=2; Fingerprint=987158
    // Hairs-Falsified-If: differs from void glDeleteTextures(GLsizei n, const GLuint *textures) in GL/glcorearb.h, or n is greater than the 1 GLuint its ref parameter holds
    // Hairs-Human:        MaiRat; Fingerprint=987158
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlDeleteTexturesProc(int n, ref uint textures);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=86B3EB
    // Hairs-Falsified-If: differs from void glBindTexture(GLenum target, GLuint texture) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=86B3EB
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlBindTextureProc(int target, uint texture);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=72149D
    // Hairs-Falsified-If: differs from void glTexParameteri(GLenum target, GLenum pname, GLint param) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=72149D
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlTexParameteriProc(int target, int pname, int param);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=6; CS=9; CL=2; Fingerprint=53B054
    // Hairs-Falsified-If: differs from void glTexImage2D(GLenum target, GLint level, GLint internalformat, GLsizei width, GLsizei height, GLint border, GLenum format, GLenum type, const void *pixels) in GL/glcorearb.h, or pixels points to fewer bytes than width, height, format, type and GL_UNPACK_ALIGNMENT describe
    // Hairs-Human:        MaiRat; Fingerprint=53B054
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlTexImage2DProc(int target, int level, int internalFormat, int width, int height, int border, int format, int type, IntPtr pixels);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=9; CL=2; Fingerprint=918023
    // Hairs-Falsified-If: differs from void glGenFramebuffers(GLsizei n, GLuint *framebuffers) in GL/glcorearb.h, or n is greater than the 1 GLuint its out parameter holds
    // Hairs-Human:        MaiRat; Fingerprint=918023
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlGenFramebuffersProc(int n, out uint framebuffers);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=9; CL=2; Fingerprint=74B8E4
    // Hairs-Falsified-If: differs from void glDeleteFramebuffers(GLsizei n, const GLuint *framebuffers) in GL/glcorearb.h, or n is greater than the 1 GLuint its ref parameter holds
    // Hairs-Human:        MaiRat; Fingerprint=74B8E4
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlDeleteFramebuffersProc(int n, ref uint framebuffers);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=E22C59
    // Hairs-Falsified-If: differs from void glBindFramebuffer(GLenum target, GLuint framebuffer) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=E22C59
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlBindFramebufferProc(int target, uint framebuffer);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=89CAEA
    // Hairs-Falsified-If: differs from void glFramebufferTexture2D(GLenum target, GLenum attachment, GLenum textarget, GLuint texture, GLint level) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=89CAEA
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlFramebufferTexture2DProc(int target, int attachment, int textureTarget, uint texture, int level);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=7B20CF
    // Hairs-Falsified-If: differs from GLenum glCheckFramebufferStatus(GLenum target) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=7B20CF
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate uint GlCheckFramebufferStatusProc(int target);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=45AE3A
    // Hairs-Falsified-If: differs from void glViewport(GLint x, GLint y, GLsizei width, GLsizei height) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=45AE3A
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlViewportProc(int x, int y, int width, int height);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=181780
    // Hairs-Falsified-If: differs from void glClearColor(GLfloat red, GLfloat green, GLfloat blue, GLfloat alpha) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=181780
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlClearColorProc(float red, float green, float blue, float alpha);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=9; CL=2; Fingerprint=ED39A6
    // Hairs-Falsified-If: differs from void glClear(GLbitfield mask) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=ED39A6
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlClearProc(int mask);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=6; CS=9; CL=2; Fingerprint=4D8968
    // Hairs-Falsified-If: differs from void glReadPixels(GLint x, GLint y, GLsizei width, GLsizei height, GLenum format, GLenum type, void *pixels) in GL/glcorearb.h, or pixels points to fewer bytes than width, height, format, type and GL_PACK_ALIGNMENT describe
    // Hairs-Human:        MaiRat; Fingerprint=4D8968
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlReadPixelsProc(int x, int y, int width, int height, int format, int type, IntPtr pixels);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=4; CS=9; CL=2; Fingerprint=2FE5E1
    // Hairs-Falsified-If: differs from void glBlitFramebuffer(GLint srcX0, GLint srcY0, GLint srcX1, GLint srcY1, GLint dstX0, GLint dstY0, GLint dstX1, GLint dstY1, GLbitfield mask, GLenum filter) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=2FE5E1
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlBlitFramebufferProc(int srcX0, int srcY0, int srcX1, int srcY1, int dstX0, int dstY0, int dstX1, int dstY1, int mask, int filter);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=0; CS=9; CL=2; Fingerprint=C7EF03
    // Hairs-Falsified-If: differs from void glPixelStorei(GLenum pname, GLint param) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=C7EF03
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlPixelStoreiProc(int pname, int param);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=DE694A
    // Hairs-Falsified-If: differs from void glEnable(GLenum cap) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=DE694A
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlEnableProc(int cap);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=524E32
    // Hairs-Falsified-If: differs from void glDisable(GLenum cap) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=524E32
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlDisableProc(int cap);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=EB992B
    // Hairs-Falsified-If: differs from void glScissor(GLint x, GLint y, GLsizei width, GLsizei height) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=EB992B
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlScissorProc(int x, int y, int width, int height);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=2; Fingerprint=89AA1E
    // Hairs-Falsified-If: differs from void glFlush(void) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=89AA1E
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void GlFlushProc();

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=8ACE41
    // Hairs-Falsified-If: differs from GLenum glGetError(void) in GL/glcorearb.h
    // Hairs-Human:        MaiRat; Fingerprint=8ACE41
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate uint GlGetErrorProc();

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=C7F9A4
    // Hairs-Falsified-If: differs from const GLubyte *glGetString(GLenum name) in GL/glcorearb.h, or its return is marshalled as a string, which frees memory the GL implementation owns
    // Hairs-Human:        MaiRat; Fingerprint=C7F9A4
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate IntPtr GlGetStringProc(uint name);
}
