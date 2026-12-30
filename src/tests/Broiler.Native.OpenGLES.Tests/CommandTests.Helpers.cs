using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using static Broiler.Native.OpenGLES.GlesConstants;

namespace Broiler.Native.OpenGLES.Tests;

internal sealed partial class CommandTests
{
    // ---- errors and settings -----------------------------------------------------------------------

    private void Works(string what) => Fails(GL_NO_ERROR, what);

    private void Fails(uint error, string what)
    {
        uint actual = gl.GetError();
        Check.That(actual == error, $"The error after {what} is 0x{actual:X}, not 0x{error:X}.");
    }

    private int One(uint name)
    {
        var value = new int[1];
        gl.GetIntegerv(name, value);
        return value[0];
    }

    private void Is(uint name, params ReadOnlySpan<uint> expected)
    {
        var values = new int[expected.Length];
        gl.GetIntegerv(name, values);
        Check.Same([.. expected.ToArray().Select(value => (int)value)], values, $"The setting 0x{name:X}");
    }

    private void IsFloat(uint name, params float[] expected)
    {
        var values = new float[expected.Length];
        gl.GetFloatv(name, values);
        Check.Same(expected, values, $"The setting 0x{name:X}");
    }

    private int Indexed(uint name, uint index)
    {
        var value = new int[1];
        gl.GetIntegeri_v(name, index, value);
        return value[0];
    }

    private static byte[] Counting(int count) => [.. Enumerable.Range(1, count).Select(value => (byte)value)];

    // ---- buffers -----------------------------------------------------------------------------------

    private byte[] Contents(uint target, int offset, int length)
    {
        nint address = gl.MapBufferRange(target, offset, length, GL_MAP_READ_BIT);
        Check.That(address != 0, "The buffer cannot be read.");
        var bytes = new byte[length];
        Marshal.Copy(address, bytes, 0, length);
        gl.UnmapBuffer(target);
        return bytes;
    }

    private uint BindNewVertexArray()
    {
        var array = new uint[1];
        gl.GenVertexArrays(array);
        gl.BindVertexArray(array[0]);
        return array[0];
    }

    // ---- textures and framebuffers -----------------------------------------------------------------

    private uint NewTexture(uint target)
    {
        var texture = new uint[1];
        gl.GenTextures(texture);
        gl.BindTexture(target, texture[0]);
        return texture[0];
    }

    private uint NewFramebuffer()
    {
        var framebuffer = new uint[1];
        gl.GenFramebuffers(framebuffer);
        return framebuffer[0];
    }

    private uint FramebufferOf(uint texture, int level)
    {
        uint framebuffer = NewFramebuffer();
        gl.BindFramebuffer(GL_FRAMEBUFFER, framebuffer);
        gl.FramebufferTexture2D(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, GL_TEXTURE_2D, texture, level);
        return framebuffer;
    }

    private void AttachRenderbuffer(uint attachment, uint format, int width, int height)
    {
        gl.BindFramebuffer(GL_FRAMEBUFFER, NewFramebuffer());
        AddRenderbuffer(attachment, format, width, height);
    }

    private void AddRenderbuffer(uint attachment, uint format, int width, int height)
    {
        var renderbuffer = new uint[1];
        gl.GenRenderbuffers(renderbuffer);
        gl.BindRenderbuffer(GL_RENDERBUFFER, renderbuffer[0]);
        gl.RenderbufferStorage(GL_RENDERBUFFER, format, width, height);
        gl.FramebufferRenderbuffer(GL_FRAMEBUFFER, attachment, GL_RENDERBUFFER, renderbuffer[0]);
        Check.Same(GL_FRAMEBUFFER_COMPLETE, gl.CheckFramebufferStatus(GL_FRAMEBUFFER), "The framebuffer");
    }

    private byte[] ReadRgba(int x, int y, int width, int height)
    {
        var pixels = new byte[width * height * 4];
        gl.ReadPixels(x, y, width, height, GL_RGBA, GL_UNSIGNED_BYTE, pixels);
        return pixels;
    }

    private byte[] Pixels(uint texture, int level, int width, int height)
    {
        FramebufferOf(texture, level);
        Check.Same(GL_FRAMEBUFFER_COMPLETE, gl.CheckFramebufferStatus(GL_FRAMEBUFFER), "The framebuffer");
        return ReadRgba(0, 0, width, height);
    }

    private byte[] LayerPixel(uint texture, int layer)
    {
        gl.BindFramebuffer(GL_FRAMEBUFFER, NewFramebuffer());
        gl.FramebufferTextureLayer(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, texture, 0, layer);
        return ReadRgba(0, 0, 1, 1);
    }

    /// <summary>One pixel of a texture that cannot be read directly, drawn by a shader.</summary>
    /// <param name="layer">Less than zero for a texture without layers.</param>
    private byte[] Texel(uint texture, int x, int y, int layer)
    {
        uint target = layer < 0 ? GL_TEXTURE_2D : GL_TEXTURE_2D_ARRAY;
        gl.BindTexture(target, texture);
        gl.TexParameteri(target, GL_TEXTURE_MIN_FILTER, (int)GL_NEAREST);
        gl.TexParameteri(target, GL_TEXTURE_MAG_FILTER, (int)GL_NEAREST);
        gl.UseProgram(LinkedProgram(QuadVertexShader, $$"""
            #version 300 es
            precision mediump {{(layer < 0 ? "sampler2D" : "sampler2DArray")}};
            uniform {{(layer < 0 ? "sampler2D" : "sampler2DArray")}} picture;
            out mediump vec4 colour;
            void main() { colour = texelFetch(picture, {{(layer < 0 ? $"ivec2({x}, {y})" : $"ivec3({x}, {y}, {layer})")}}, 0); }
            """));
        gl.BindFramebuffer(GL_FRAMEBUFFER, NewFramebuffer());
        AddRenderbuffer(GL_COLOR_ATTACHMENT0, GL_RGBA8, 1, 1);
        gl.Viewport(0, 0, 1, 1);
        BindNewVertexArray();
        gl.DrawArrays(GL_TRIANGLES, 0, 3);
        return ReadRgba(0, 0, 1, 1);
    }

    private int TextureParameter(uint name)
    {
        var value = new int[1];
        gl.GetTexParameteriv(GL_TEXTURE_2D, name, value);
        return value[0];
    }

    private int RenderbufferParameter(uint name)
    {
        var value = new int[1];
        gl.GetRenderbufferParameteriv(GL_RENDERBUFFER, name, value);
        return value[0];
    }

    private void IsAttachment(uint name, int expected)
    {
        var value = new int[1];
        gl.GetFramebufferAttachmentParameteriv(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, name, value);
        Check.Same(expected, value[0], $"The attachment's 0x{name:X}");
    }

    // ---- programs ----------------------------------------------------------------------------------

    private uint CompiledShader(uint type, string source)
    {
        uint shader = gl.CreateShader(type);
        gl.ShaderSource(shader, source);
        gl.CompileShader(shader);
        var value = new int[1];
        gl.GetShaderiv(shader, GL_COMPILE_STATUS, value);
        var log = new byte[1024];
        gl.GetShaderInfoLog(shader, out int length, log);
        Check.That(value[0] == 1, $"A shader was not compiled: {Encoding.UTF8.GetString(log, 0, length)}");
        return shader;
    }

    /// <param name="attributes">The first gets place 0, and so on.</param>
    private uint LinkedProgram(string vertex, string fragment, params string[] attributes)
    {
        uint program = gl.CreateProgram();
        gl.AttachShader(program, CompiledShader(GL_VERTEX_SHADER, vertex));
        gl.AttachShader(program, CompiledShader(GL_FRAGMENT_SHADER, fragment));
        for (int i = 0; i < attributes.Length; i++)
            gl.BindAttribLocation(program, (uint)i, attributes[i]);
        gl.LinkProgram(program);
        var value = new int[1];
        gl.GetProgramiv(program, GL_LINK_STATUS, value);
        var log = new byte[1024];
        gl.GetProgramInfoLog(program, out int length, log);
        Check.That(value[0] == 1, $"A program was not linked: {Encoding.UTF8.GetString(log, 0, length)}");
        return program;
    }
}
