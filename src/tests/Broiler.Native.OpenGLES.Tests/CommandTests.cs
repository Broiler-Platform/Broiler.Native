using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using static Broiler.Native.OpenGLES.GlesConstants;

namespace Broiler.Native.OpenGLES.Tests;

/// <summary>
/// Calls every command at least once with the driver of the system, and looks at what it did. A command
/// with its arguments in the wrong order would not pass. eng/check-gl-bindings.mjs makes sure that none is
/// left out.
/// </summary>
internal sealed partial class CommandTests(GlesFunctions gl)
{
    public static readonly (string Name, Action<CommandTests> Run)[] All =
    [
        ("the context says what it is", tests => tests.Identity()),
        ("settings are kept", tests => tests.Settings()),
        ("buffers", tests => tests.Buffers()),
        ("textures", tests => tests.Textures()),
        ("textures with layers", tests => tests.Layers()),
        ("compressed textures", tests => tests.CompressedTextures()),
        ("parameters of textures and samplers", tests => tests.TextureParameters()),
        ("framebuffers and renderbuffers", tests => tests.Framebuffers()),
        ("clearing one buffer", tests => tests.ClearBuffers()),
        ("shaders and programs", tests => tests.Programs()),
        ("uniforms of every type", tests => tests.Uniforms()),
        ("uniform blocks", tests => tests.UniformBlocks()),
        ("attributes of vertices", tests => tests.VertexAttributes()),
        ("a triangle", tests => tests.Triangle()),
        ("every way to draw", tests => tests.Drawing()),
        ("queries", tests => tests.Queries()),
        ("transform feedback", tests => tests.TransformFeedback()),
        ("fences", tests => tests.Fences()),
        ("what extensions bring", tests => tests.Extensions()),
    ];

    private const string QuadVertexShader = """
        #version 300 es
        void main() { gl_Position = vec4(gl_VertexID == 1 ? 3 : -1, gl_VertexID == 2 ? 3 : -1, 0, 1); }
        """;

    private void Identity()
    {
        Check.Same(GL_NO_ERROR, gl.GetError(), "The error after loading");
        string version = gl.GetString(GL_VERSION)!;
        Check.That(version.Contains($"{gl.Version.Major}.{gl.Version.Minor}", StringComparison.Ordinal), $"{gl.Version} is not \"{version}\".");
        Check.That(gl.Version >= (gl.IsDesktop ? new Version(4, 3) : new Version(3, 0)), $"{gl.Version} is too old.");
        Check.That(gl.Extensions.Count > 0 && gl.Extensions.Contains(gl.GetStringi(GL_EXTENSIONS, 0)!), "The first extension is missing.");
        Check.That(gl.Extensions.Count <= One(GL_NUM_EXTENSIONS), "There are more extensions than the driver has.");
        Console.WriteLine($"  \"{version}\" from \"{gl.GetString(GL_RENDERER)}\"");
        Check.Same(null, gl.GetString(GL_NONE), "A text that does not exist");
        Fails(GL_INVALID_ENUM, "a text that does not exist");
    }

    private void Settings()
    {
        // The reference value of the stencil test is only kept if there is a stencil buffer.
        AttachRenderbuffer(GL_DEPTH_STENCIL_ATTACHMENT, GL_DEPTH24_STENCIL8, 4, 4);
        gl.ActiveTexture(GL_TEXTURE3);
        Is(GL_ACTIVE_TEXTURE, GL_TEXTURE3);
        gl.BlendColor(0.25f, 0.5f, 0.75f, 1);
        IsFloat(GL_BLEND_COLOR, 0.25f, 0.5f, 0.75f, 1);
        gl.BlendEquation(GL_FUNC_SUBTRACT);
        Is(GL_BLEND_EQUATION_RGB, GL_FUNC_SUBTRACT);
        Is(GL_BLEND_EQUATION_ALPHA, GL_FUNC_SUBTRACT);
        gl.BlendEquationSeparate(GL_MIN, GL_MAX);
        Is(GL_BLEND_EQUATION_RGB, GL_MIN);
        Is(GL_BLEND_EQUATION_ALPHA, GL_MAX);
        gl.BlendFunc(GL_ONE, GL_SRC_ALPHA);
        Is(GL_BLEND_SRC_RGB, GL_ONE);
        Is(GL_BLEND_DST_ALPHA, GL_SRC_ALPHA);
        gl.BlendFuncSeparate(GL_SRC_COLOR, GL_DST_COLOR, GL_ONE, GL_ZERO);
        Is(GL_BLEND_SRC_RGB, GL_SRC_COLOR);
        Is(GL_BLEND_DST_RGB, GL_DST_COLOR);
        Is(GL_BLEND_SRC_ALPHA, GL_ONE);
        Is(GL_BLEND_DST_ALPHA, GL_ZERO);
        gl.ClearColor(0.5f, 0.25f, 1, 0.75f);
        IsFloat(GL_COLOR_CLEAR_VALUE, 0.5f, 0.25f, 1, 0.75f);
        gl.ClearDepthf(0.25f);
        IsFloat(GL_DEPTH_CLEAR_VALUE, 0.25f);
        gl.ClearStencil(5);
        Is(GL_STENCIL_CLEAR_VALUE, 5);
        gl.ColorMask(true, false, true, false);
        var mask = new byte[4];
        gl.GetBooleanv(GL_COLOR_WRITEMASK, mask);
        Check.Same([1, 0, 1, 0], mask, "The mask of the colours");
        gl.CullFace(GL_FRONT);
        Is(GL_CULL_FACE_MODE, GL_FRONT);
        gl.DepthFunc(GL_GEQUAL);
        Is(GL_DEPTH_FUNC, GL_GEQUAL);
        gl.DepthMask(false);
        Is(GL_DEPTH_WRITEMASK, 0);
        gl.DepthRangef(0.25f, 0.5f);
        IsFloat(GL_DEPTH_RANGE, 0.25f, 0.5f);
        gl.FrontFace(GL_CW);
        Is(GL_FRONT_FACE, GL_CW);
        gl.Hint(GL_FRAGMENT_SHADER_DERIVATIVE_HINT, GL_NICEST);
        Is(GL_FRAGMENT_SHADER_DERIVATIVE_HINT, GL_NICEST);
        gl.LineWidth(1);
        IsFloat(GL_LINE_WIDTH, 1);
        gl.LineWidth(-1);
        Fails(GL_INVALID_VALUE, "a line of less than nothing");
        gl.PixelStorei(GL_PACK_ALIGNMENT, 8);
        Is(GL_PACK_ALIGNMENT, 8);
        gl.PolygonOffset(1.5f, 2.5f);
        IsFloat(GL_POLYGON_OFFSET_FACTOR, 1.5f);
        IsFloat(GL_POLYGON_OFFSET_UNITS, 2.5f);
        gl.SampleCoverage(0.25f, true);
        IsFloat(GL_SAMPLE_COVERAGE_VALUE, 0.25f);
        Is(GL_SAMPLE_COVERAGE_INVERT, 1);
        gl.Scissor(1, 2, 3, 4);
        Is(GL_SCISSOR_BOX, 1, 2, 3, 4);
        gl.Viewport(5, 6, 7, 8);
        Is(GL_VIEWPORT, 5, 6, 7, 8);
        gl.StencilFunc(GL_LESS, 3, 0x0F);
        Is(GL_STENCIL_FUNC, GL_LESS);
        Is(GL_STENCIL_REF, 3);
        Is(GL_STENCIL_BACK_VALUE_MASK, 0x0F);
        gl.StencilFuncSeparate(GL_BACK, GL_GREATER, 4, 0xF0);
        Is(GL_STENCIL_FUNC, GL_LESS);
        Is(GL_STENCIL_BACK_FUNC, GL_GREATER);
        Is(GL_STENCIL_BACK_REF, 4);
        Is(GL_STENCIL_BACK_VALUE_MASK, 0xF0);
        gl.StencilMask(0x3C);
        Is(GL_STENCIL_BACK_WRITEMASK, 0x3C);
        gl.StencilMaskSeparate(GL_FRONT, 0x07);
        Is(GL_STENCIL_WRITEMASK, 0x07);
        Is(GL_STENCIL_BACK_WRITEMASK, 0x3C);
        gl.StencilOp(GL_ZERO, GL_REPLACE, GL_INCR);
        Is(GL_STENCIL_FAIL, GL_ZERO);
        Is(GL_STENCIL_PASS_DEPTH_FAIL, GL_REPLACE);
        Is(GL_STENCIL_PASS_DEPTH_PASS, GL_INCR);
        gl.StencilOpSeparate(GL_BACK, GL_KEEP, GL_INVERT, GL_DECR);
        Is(GL_STENCIL_FAIL, GL_ZERO);
        Is(GL_STENCIL_BACK_FAIL, GL_KEEP);
        Is(GL_STENCIL_BACK_PASS_DEPTH_FAIL, GL_INVERT);
        Is(GL_STENCIL_BACK_PASS_DEPTH_PASS, GL_DECR);
        gl.Enable(GL_SCISSOR_TEST);
        Check.That(gl.IsEnabled(GL_SCISSOR_TEST) && !gl.IsEnabled(GL_STENCIL_TEST), "The wrong test is on.");
        gl.Disable(GL_SCISSOR_TEST);
        Check.That(!gl.IsEnabled(GL_SCISSOR_TEST), "The test is still on.");
        var large = new long[1];
        gl.GetInteger64v(GL_MAX_SERVER_WAIT_TIMEOUT, large);
        Check.That(large[0] > 0, "The longest wait is missing.");
        Works("the settings");
        gl.Enable(GL_TEXTURE_WRAP_S);
        Fails(GL_INVALID_ENUM, "a switch that does not exist");
    }

    private void Buffers()
    {
        var buffers = new uint[3];
        gl.GenBuffers(buffers);
        Check.That(buffers.Distinct().Count() == 3 && !buffers.Contains(0u), "The buffers have no names of their own.");
        Check.That(!gl.IsBuffer(buffers[0]), "A name is a buffer only after it was bound.");
        gl.BindBuffer(GL_ARRAY_BUFFER, buffers[0]);
        Check.That(gl.IsBuffer(buffers[0]), "The buffer is not there.");
        gl.BufferData(GL_ARRAY_BUFFER, [1, 2, 3, 4, 5, 6, 7, 8], GL_STATIC_DRAW);
        gl.BufferSubData(GL_ARRAY_BUFFER, 2, [20, 30]);
        gl.BindBuffer(GL_COPY_WRITE_BUFFER, buffers[1]);
        gl.BufferData(GL_COPY_WRITE_BUFFER, 16, GL_DYNAMIC_READ);
        gl.CopyBufferSubData(GL_ARRAY_BUFFER, GL_COPY_WRITE_BUFFER, 1, 4, 5);
        Check.Same([2, 20, 30, 5, 6], Contents(GL_COPY_WRITE_BUFFER, 4, 5), "The copy");
        var values = new int[1];
        gl.GetBufferParameteriv(GL_ARRAY_BUFFER, GL_BUFFER_SIZE, values);
        Check.Same(8, values[0], "The size of the first buffer");
        gl.GetBufferParameteriv(GL_COPY_WRITE_BUFFER, GL_BUFFER_USAGE, values);
        Check.Same((int)GL_DYNAMIC_READ, values[0], "The use of the second buffer");

        nint address = gl.MapBufferRange(GL_COPY_WRITE_BUFFER, 2, 4, GL_MAP_WRITE_BIT | GL_MAP_FLUSH_EXPLICIT_BIT);
        gl.GetBufferPointerv(GL_COPY_WRITE_BUFFER, GL_BUFFER_MAP_POINTER, out nint same);
        Check.Same(address, same, "The address of the buffer");
        var large = new long[1];
        gl.GetBufferParameteri64v(GL_COPY_WRITE_BUFFER, GL_BUFFER_MAP_OFFSET, large);
        Check.Same(2, large[0], "The start of the part in memory");
        gl.GetBufferParameteri64v(GL_COPY_WRITE_BUFFER, GL_BUFFER_MAP_LENGTH, large);
        Check.Same(4, large[0], "The length of the part in memory");
        Marshal.Copy(new byte[] { 9, 8, 7, 6 }, 0, address, 4);
        gl.FlushMappedBufferRange(GL_COPY_WRITE_BUFFER, 0, 4);
        Check.That(gl.UnmapBuffer(GL_COPY_WRITE_BUFFER), "The buffer was lost.");
        Check.Same([9, 8, 7, 6, 30], Contents(GL_COPY_WRITE_BUFFER, 2, 5), "What was written to memory");

        int step = One(GL_UNIFORM_BUFFER_OFFSET_ALIGNMENT);
        gl.BindBufferBase(GL_UNIFORM_BUFFER, 1, buffers[2]);
        gl.BufferData(GL_UNIFORM_BUFFER, 1024, GL_STREAM_DRAW);
        gl.BindBufferRange(GL_UNIFORM_BUFFER, 2, buffers[2], step, 64);
        gl.GetIntegeri_v(GL_UNIFORM_BUFFER_BINDING, 1, values);
        Check.Same((int)buffers[2], values[0], "The buffer at place 1");
        gl.GetInteger64i_v(GL_UNIFORM_BUFFER_START, 2, large);
        Check.Same(step, large[0], "The start at place 2");
        gl.GetInteger64i_v(GL_UNIFORM_BUFFER_SIZE, 2, large);
        Check.Same(64, large[0], "The size at place 2");
        gl.DeleteBuffers(buffers);
        Check.That(!gl.IsBuffer(buffers[0]) && !gl.IsBuffer(buffers[2]), "The buffers are still there.");
        Works("the buffers");
    }

    private void Textures()
    {
        byte[] pixels = Counting(16);
        uint texture = NewTexture(GL_TEXTURE_2D);
        Check.That(gl.IsTexture(texture), "The texture is not there.");
        gl.TexImage2D(GL_TEXTURE_2D, 0, (int)GL_RGBA8, 2, 2, 0, GL_RGBA, GL_UNSIGNED_BYTE, pixels);
        Check.Same(pixels, Pixels(texture, 0, 2, 2), "The texture");
        gl.TexSubImage2D(GL_TEXTURE_2D, 0, 1, 0, 1, 2, GL_RGBA, GL_UNSIGNED_BYTE, [90, 91, 92, 93, 94, 95, 96, 97]);
        Check.Same([1, 2, 3, 4, 90, 91, 92, 93, 9, 10, 11, 12, 94, 95, 96, 97], Pixels(texture, 0, 2, 2), "The changed texture");

        // The driver reads a line of three bytes per pixel as a multiple of four unless it is told otherwise.
        gl.PixelStorei(GL_UNPACK_ALIGNMENT, 1);
        gl.TexImage2D(GL_TEXTURE_2D, 0, (int)GL_RGB8, 1, 2, 0, GL_RGB, GL_UNSIGNED_BYTE, [1, 2, 3, 4, 5, 6]);
        Check.Same([1, 2, 3, 255, 4, 5, 6, 255], Pixels(texture, 0, 1, 2), "The narrow texture");

        // From a buffer. The first four bytes of it are not for the picture.
        var buffer = new uint[1];
        gl.GenBuffers(buffer);
        gl.BindBuffer(GL_PIXEL_UNPACK_BUFFER, buffer[0]);
        gl.BufferData(GL_PIXEL_UNPACK_BUFFER, [0, 0, 0, 0, .. pixels], GL_STREAM_DRAW);
        gl.TexImage2DFromBuffer(GL_TEXTURE_2D, 0, (int)GL_RGBA8, 2, 2, 0, GL_RGBA, GL_UNSIGNED_BYTE, 4);
        Check.Same(pixels, Pixels(texture, 0, 2, 2), "The texture from a buffer");
        gl.TexSubImage2DFromBuffer(GL_TEXTURE_2D, 0, 0, 1, 1, 1, GL_RGBA, GL_UNSIGNED_BYTE, 16);
        Check.Same([.. pixels[..8], 13, 14, 15, 16, .. pixels[12..]], Pixels(texture, 0, 2, 2), "The texture changed from a buffer");
        gl.BindBuffer(GL_PIXEL_UNPACK_BUFFER, 0);

        // Without pixels, and then painted.
        uint empty = NewTexture(GL_TEXTURE_2D);
        gl.TexImage2D(GL_TEXTURE_2D, 0, (int)GL_RGBA8, 4, 4, 0, GL_RGBA, GL_UNSIGNED_BYTE, []);
        gl.BindFramebuffer(GL_FRAMEBUFFER, FramebufferOf(empty, 0));
        gl.ClearColor(1, 0, 1, 1);
        gl.Clear(GL_COLOR_BUFFER_BIT);
        gl.GenerateMipmap(GL_TEXTURE_2D);
        Check.Same([255, 0, 255, 255], Pixels(empty, 2, 1, 1), "The smallest size");

        // Copies of what the framebuffer shows.
        gl.BindFramebuffer(GL_FRAMEBUFFER, FramebufferOf(texture, 0));
        uint copy = NewTexture(GL_TEXTURE_2D);
        gl.CopyTexImage2D(GL_TEXTURE_2D, 0, GL_RGBA8, 1, 0, 1, 2, 0);
        gl.CopyTexSubImage2D(GL_TEXTURE_2D, 0, 0, 0, 0, 1, 1, 1);
        Check.Same([13, 14, 15, 16, 13, 14, 15, 16], Pixels(copy, 0, 1, 2), "The copy");
        gl.DeleteTextures([texture, empty]);
        Check.That(!gl.IsTexture(texture) && gl.IsTexture(copy), "The wrong textures are gone.");
        Works("the textures");
    }

    private void Layers()
    {
        uint texture = NewTexture(GL_TEXTURE_2D_ARRAY);
        gl.TexImage3D(GL_TEXTURE_2D_ARRAY, 0, (int)GL_RGBA8, 1, 1, 3, 0, GL_RGBA, GL_UNSIGNED_BYTE, Counting(12));
        Check.Same([9, 10, 11, 12], LayerPixel(texture, 2), "The last layer");
        gl.TexSubImage3D(GL_TEXTURE_2D_ARRAY, 0, 0, 0, 1, 1, 1, 2, GL_RGBA, GL_UNSIGNED_BYTE, [21, 22, 23, 24, 25, 26, 27, 28]);
        Check.Same([1, 2, 3, 4], LayerPixel(texture, 0), "The first layer");
        Check.Same([21, 22, 23, 24], LayerPixel(texture, 1), "The second layer");

        var buffer = new uint[1];
        gl.GenBuffers(buffer);
        gl.BindBuffer(GL_PIXEL_UNPACK_BUFFER, buffer[0]);
        gl.BufferData(GL_PIXEL_UNPACK_BUFFER, Counting(16), GL_STREAM_DRAW);
        uint fromBuffer = NewTexture(GL_TEXTURE_3D);
        gl.TexImage3DFromBuffer(GL_TEXTURE_3D, 0, (int)GL_RGBA8, 1, 1, 2, 0, GL_RGBA, GL_UNSIGNED_BYTE, 4);
        gl.TexSubImage3DFromBuffer(GL_TEXTURE_3D, 0, 0, 0, 1, 1, 1, 1, GL_RGBA, GL_UNSIGNED_BYTE, 12);
        gl.BindBuffer(GL_PIXEL_UNPACK_BUFFER, 0);
        Check.Same([5, 6, 7, 8], LayerPixel(fromBuffer, 0), "The first layer from a buffer");
        Check.Same([13, 14, 15, 16], LayerPixel(fromBuffer, 1), "The second layer from a buffer");

        uint stored = NewTexture(GL_TEXTURE_2D_ARRAY);
        gl.TexStorage3D(GL_TEXTURE_2D_ARRAY, 2, GL_RGBA8, 4, 2, 3);
        LayerPixel(texture, 1);
        gl.CopyTexSubImage3D(GL_TEXTURE_2D_ARRAY, 0, 3, 1, 2, 0, 0, 1, 1);
        gl.BindFramebuffer(GL_FRAMEBUFFER, NewFramebuffer());
        gl.FramebufferTextureLayer(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, stored, 0, 2);
        Check.Same([21, 22, 23, 24], ReadRgba(3, 1, 1, 1), "The copy in the last layer");
        IsAttachment(GL_FRAMEBUFFER_ATTACHMENT_TEXTURE_LAYER, 2);
        Works("the layers");
    }

    private void CompressedTextures()
    {
        // One block of ETC2 has 4 x 4 pixels. Four bits per colour, and the smallest change is plus 2.
        static byte[] Block(int red, int green, int blue) => [(byte)(red * 17), (byte)(green * 17), (byte)(blue * 17), 0, 0, 0, 0, 0];
        static byte[] Colour(int red, int green, int blue) => [(byte)Math.Min(red * 17 + 2, 255), (byte)Math.Min(green * 17 + 2, 255), (byte)Math.Min(blue * 17 + 2, 255), 255];

        uint texture = NewTexture(GL_TEXTURE_2D);
        gl.CompressedTexImage2D(GL_TEXTURE_2D, 0, GL_COMPRESSED_RGB8_ETC2, 8, 4, 0, [.. Block(15, 0, 8), .. Block(1, 2, 3)]);
        Check.Same(Colour(15, 0, 8), Texel(texture, 0, 0, -1), "The first block");
        Check.Same(Colour(1, 2, 3), Texel(texture, 4, 0, -1), "The second block");
        gl.CompressedTexSubImage2D(GL_TEXTURE_2D, 0, 4, 0, 4, 4, GL_COMPRESSED_RGB8_ETC2, Block(4, 5, 6));
        Check.Same(Colour(4, 5, 6), Texel(texture, 7, 3, -1), "The changed block");
        gl.CompressedTexImage2D(GL_TEXTURE_2D, 0, GL_COMPRESSED_RGB8_ETC2, 8, 4, 0, Block(1, 2, 3));
        Fails(GL_INVALID_VALUE, "a picture with half its bytes");

        uint layers = NewTexture(GL_TEXTURE_2D_ARRAY);
        gl.CompressedTexImage3D(GL_TEXTURE_2D_ARRAY, 0, GL_COMPRESSED_RGB8_ETC2, 4, 4, 2, 0, [.. Block(1, 1, 1), .. Block(2, 2, 2)]);
        gl.CompressedTexSubImage3D(GL_TEXTURE_2D_ARRAY, 0, 0, 0, 1, 4, 4, 1, GL_COMPRESSED_RGB8_ETC2, Block(3, 3, 3));
        Check.Same(Colour(1, 1, 1), Texel(layers, 0, 0, 0), "The first layer");
        Check.Same(Colour(3, 3, 3), Texel(layers, 0, 0, 1), "The changed layer");

        var buffer = new uint[1];
        gl.GenBuffers(buffer);
        gl.BindBuffer(GL_PIXEL_UNPACK_BUFFER, buffer[0]);
        gl.BufferData(GL_PIXEL_UNPACK_BUFFER, [.. Block(7, 7, 7), .. Block(8, 8, 8), .. Block(9, 9, 9)], GL_STREAM_DRAW);
        gl.BindTexture(GL_TEXTURE_2D, texture);
        gl.CompressedTexImage2DFromBuffer(GL_TEXTURE_2D, 0, GL_COMPRESSED_RGB8_ETC2, 8, 4, 0, 16, 8);
        Check.Same(Colour(8, 8, 8), Texel(texture, 0, 0, -1), "The first block from a buffer");
        gl.CompressedTexSubImage2DFromBuffer(GL_TEXTURE_2D, 0, 0, 0, 4, 4, GL_COMPRESSED_RGB8_ETC2, 8, 0);
        Check.Same(Colour(7, 7, 7), Texel(texture, 0, 0, -1), "The changed block from a buffer");
        Check.Same(Colour(9, 9, 9), Texel(texture, 4, 0, -1), "The other block from a buffer");
        gl.BindTexture(GL_TEXTURE_2D_ARRAY, layers);
        gl.CompressedTexImage3DFromBuffer(GL_TEXTURE_2D_ARRAY, 0, GL_COMPRESSED_RGB8_ETC2, 4, 4, 2, 0, 16, 8);
        gl.CompressedTexSubImage3DFromBuffer(GL_TEXTURE_2D_ARRAY, 0, 0, 0, 0, 4, 4, 1, GL_COMPRESSED_RGB8_ETC2, 8, 0);
        Check.Same(Colour(7, 7, 7), Texel(layers, 0, 0, 0), "The first layer from a buffer");
        Check.Same(Colour(9, 9, 9), Texel(layers, 0, 0, 1), "The second layer from a buffer");
        Works("the compressed textures");

        // The list of formats has a length that only the driver knows.
        var formats = new int[One(GL_NUM_COMPRESSED_TEXTURE_FORMATS)];
        gl.GetIntegerv(GL_COMPRESSED_TEXTURE_FORMATS, formats);
        Check.That(!formats.Contains(0), "The list of formats has gaps.");
        if (formats.Length > 0)
            Check.Fails<ArgumentException>(() => gl.GetIntegerv(GL_COMPRESSED_TEXTURE_FORMATS, formats.AsSpan(1)), $"room for {formats.Length} values");
        Works("the list of formats");
    }

    private void TextureParameters()
    {
        NewTexture(GL_TEXTURE_2D);
        gl.TexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, (int)GL_NEAREST);
        gl.TexParameteriv(GL_TEXTURE_2D, GL_TEXTURE_WRAP_S, [(int)GL_MIRRORED_REPEAT]);
        gl.TexParameterf(GL_TEXTURE_2D, GL_TEXTURE_MAX_LOD, 3.5f);
        gl.TexParameterfv(GL_TEXTURE_2D, GL_TEXTURE_MIN_LOD, [1.25f]);
        Check.Same((int)GL_NEAREST, TextureParameter(GL_TEXTURE_MIN_FILTER), "The filter");
        Check.Same((int)GL_MIRRORED_REPEAT, TextureParameter(GL_TEXTURE_WRAP_S), "What is beyond the edge");
        var one = new float[1];
        gl.GetTexParameterfv(GL_TEXTURE_2D, GL_TEXTURE_MAX_LOD, one);
        Check.Same(3.5f, one[0], "The last size");
        gl.GetTexParameterfv(GL_TEXTURE_2D, GL_TEXTURE_MIN_LOD, one);
        Check.Same(1.25f, one[0], "The first size");
        gl.TexStorage2D(GL_TEXTURE_2D, 2, GL_RGBA8, 4, 4);
        Check.Same(1, TextureParameter(GL_TEXTURE_IMMUTABLE_FORMAT), "The fixed format");
        Check.Same(2, TextureParameter(GL_TEXTURE_IMMUTABLE_LEVELS), "The number of sizes");

        var samplers = new uint[2];
        gl.GenSamplers(samplers);
        gl.ActiveTexture(GL_TEXTURE2);
        gl.BindSampler(2, samplers[0]);
        Is(GL_SAMPLER_BINDING, samplers[0]);
        Check.That(gl.IsSampler(samplers[0]), "The sampler is not there.");
        gl.SamplerParameteri(samplers[0], GL_TEXTURE_MAG_FILTER, (int)GL_NEAREST);
        gl.SamplerParameteriv(samplers[0], GL_TEXTURE_WRAP_T, [(int)GL_CLAMP_TO_EDGE]);
        gl.SamplerParameterf(samplers[0], GL_TEXTURE_MIN_LOD, 0.5f);
        gl.SamplerParameterfv(samplers[0], GL_TEXTURE_MAX_LOD, [7.5f]);
        var value = new int[1];
        gl.GetSamplerParameteriv(samplers[0], GL_TEXTURE_MAG_FILTER, value);
        Check.Same((int)GL_NEAREST, value[0], "The filter of the sampler");
        gl.GetSamplerParameteriv(samplers[0], GL_TEXTURE_WRAP_T, value);
        Check.Same((int)GL_CLAMP_TO_EDGE, value[0], "What is beyond the edge of the sampler");
        gl.GetSamplerParameterfv(samplers[0], GL_TEXTURE_MIN_LOD, one);
        Check.Same(0.5f, one[0], "The first size of the sampler");
        gl.GetSamplerParameterfv(samplers[0], GL_TEXTURE_MAX_LOD, one);
        Check.Same(7.5f, one[0], "The last size of the sampler");
        gl.DeleteSamplers(samplers);
        Check.That(!gl.IsSampler(samplers[0]), "The sampler is still there.");

        gl.GetInternalformativ(GL_RENDERBUFFER, GL_RGBA8, GL_NUM_SAMPLE_COUNTS, value);
        var counts = new int[value[0]];
        gl.GetInternalformativ(GL_RENDERBUFFER, GL_RGBA8, GL_SAMPLES, counts);
        Check.That(counts.Length > 0 && counts[0] >= 4 && counts.SequenceEqual(counts.OrderDescending()), $"The numbers of samples are [{string.Join(", ", counts)}].");
        Works("the parameters");
    }

    private void Framebuffers()
    {
        // Four samples per pixel, then one.
        var framebuffers = new uint[] { NewFramebuffer(), NewFramebuffer() };
        gl.BindFramebuffer(GL_FRAMEBUFFER, framebuffers[0]);
        Check.That(gl.IsFramebuffer(framebuffers[0]), "The framebuffer is not there.");
        Check.Same(GL_FRAMEBUFFER_INCOMPLETE_MISSING_ATTACHMENT, gl.CheckFramebufferStatus(GL_FRAMEBUFFER), "A framebuffer without anything");
        var renderbuffer = new uint[1];
        gl.GenRenderbuffers(renderbuffer);
        gl.BindRenderbuffer(GL_RENDERBUFFER, renderbuffer[0]);
        Check.That(gl.IsRenderbuffer(renderbuffer[0]), "The renderbuffer is not there.");
        gl.RenderbufferStorageMultisample(GL_RENDERBUFFER, 4, GL_RGBA8, 4, 3);
        Check.Same(4, RenderbufferParameter(GL_RENDERBUFFER_WIDTH), "The width");
        Check.Same(3, RenderbufferParameter(GL_RENDERBUFFER_HEIGHT), "The height");
        Check.Same((int)GL_RGBA8, RenderbufferParameter(GL_RENDERBUFFER_INTERNAL_FORMAT), "The format");
        Check.That(RenderbufferParameter(GL_RENDERBUFFER_SAMPLES) >= 4, "There are fewer samples than were asked for.");
        gl.FramebufferRenderbuffer(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, GL_RENDERBUFFER, renderbuffer[0]);
        Check.Same(GL_FRAMEBUFFER_COMPLETE, gl.CheckFramebufferStatus(GL_FRAMEBUFFER), "The framebuffer with four samples");
        IsAttachment(GL_FRAMEBUFFER_ATTACHMENT_OBJECT_NAME, (int)renderbuffer[0]);
        gl.ClearColor(1, 0.2f, 0, 1);
        gl.Clear(GL_COLOR_BUFFER_BIT);

        uint texture = NewTexture(GL_TEXTURE_2D);
        gl.TexStorage2D(GL_TEXTURE_2D, 1, GL_RGBA8, 4, 3);
        gl.BindFramebuffer(GL_DRAW_FRAMEBUFFER, framebuffers[1]);
        gl.FramebufferTexture2D(GL_DRAW_FRAMEBUFFER, GL_COLOR_ATTACHMENT0, GL_TEXTURE_2D, texture, 0);
        gl.ClearColor(0, 0, 0, 0);
        gl.Clear(GL_COLOR_BUFFER_BIT);
        gl.BlitFramebuffer(0, 0, 4, 2, 0, 0, 4, 2, GL_COLOR_BUFFER_BIT, GL_NEAREST);
        gl.BindFramebuffer(GL_READ_FRAMEBUFFER, framebuffers[1]);
        Check.Same([255, 51, 0, 255, 0, 0, 0, 0], ReadRgba(3, 1, 1, 2), "The copied part and the rest");

        // Into a buffer, behind eight other bytes.
        var buffer = new uint[1];
        gl.GenBuffers(buffer);
        gl.BindBuffer(GL_PIXEL_PACK_BUFFER, buffer[0]);
        gl.BufferData(GL_PIXEL_PACK_BUFFER, 16, GL_STREAM_READ);
        gl.ReadPixelsToBuffer(0, 0, 1, 1, GL_RGBA, GL_UNSIGNED_BYTE, 8);
        Check.Same([255, 51, 0, 255], Contents(GL_PIXEL_PACK_BUFFER, 8, 4), "The pixel in the buffer");
        gl.BindBuffer(GL_PIXEL_PACK_BUFFER, 0);

        // The driver knows how much room there is, so it writes nothing at all.
        if (gl.HasRobustness)
        {
            var pixels = new byte[8];
            gl.ReadPixels(0, 0, 2, 1, GL_RGBA, GL_UNSIGNED_BYTE, pixels.AsSpan(0, 7));
            Fails(GL_INVALID_OPERATION, "pixels without room");
            Check.Same(new byte[8], pixels, "The memory");
        }

        gl.InvalidateSubFramebuffer(GL_READ_FRAMEBUFFER, [GL_COLOR_ATTACHMENT0], 0, 0, 1, 1);
        gl.InvalidateFramebuffer(GL_READ_FRAMEBUFFER, [GL_COLOR_ATTACHMENT0]);
        Works("the framebuffers");
        gl.DeleteFramebuffers(framebuffers);
        gl.DeleteRenderbuffers(renderbuffer);
        Check.That(!gl.IsFramebuffer(framebuffers[1]) && !gl.IsRenderbuffer(renderbuffer[0]), "Something is still there.");
        Works("the end of the framebuffers");
    }

    private void ClearBuffers()
    {
        gl.BindFramebuffer(GL_FRAMEBUFFER, NewFramebuffer());
        uint[] textures = [NewTexture(GL_TEXTURE_2D), NewTexture(GL_TEXTURE_2D), NewTexture(GL_TEXTURE_2D)];
        uint[] formats = [GL_RGBA8, GL_RGBA32I, GL_RGBA32UI];
        for (int i = 0; i < 3; i++)
        {
            gl.BindTexture(GL_TEXTURE_2D, textures[i]);
            gl.TexStorage2D(GL_TEXTURE_2D, 1, formats[i], 1, 1);
            gl.FramebufferTexture2D(GL_FRAMEBUFFER, GL_COLOR_ATTACHMENT0 + (uint)i, GL_TEXTURE_2D, textures[i], 0);
        }

        gl.DrawBuffers([GL_COLOR_ATTACHMENT0, GL_COLOR_ATTACHMENT1, GL_COLOR_ATTACHMENT2]);
        Is(GL_DRAW_BUFFER0 + 2, GL_COLOR_ATTACHMENT2);
        gl.ClearBufferfv(GL_COLOR, 0, [1, 0, 1, 0]);
        gl.ClearBufferiv(GL_COLOR, 1, [-1, 2, -3, 4]);
        gl.ClearBufferuiv(GL_COLOR, 2, [4_000_000_000, 3, 2, 1]);
        Check.Same([255, 0, 255, 0], ReadRgba(0, 0, 1, 1), "The first colour");
        var bytes = new byte[16];
        gl.ReadBuffer(GL_COLOR_ATTACHMENT1);
        Is(GL_READ_BUFFER, GL_COLOR_ATTACHMENT1);
        gl.ReadPixels(0, 0, 1, 1, GL_RGBA_INTEGER, GL_INT, bytes);
        Check.Same([-1, 2, -3, 4], MemoryMarshal.Cast<byte, int>(bytes).ToArray(), "The numbers with a sign");
        gl.ReadBuffer(GL_COLOR_ATTACHMENT2);
        gl.ReadPixels(0, 0, 1, 1, GL_RGBA_INTEGER, GL_UNSIGNED_INT, bytes);
        Check.Same([4_000_000_000, 3, 2, 1], MemoryMarshal.Cast<byte, uint>(bytes).ToArray(), "The numbers without a sign");

        // Depth and stencil at once. A triangle at depth 0.5 passes where the depth is 0.25 and the stencil is 7.
        AttachRenderbuffer(GL_COLOR_ATTACHMENT0, GL_RGBA8, 1, 1);
        AddRenderbuffer(GL_DEPTH_STENCIL_ATTACHMENT, GL_DEPTH24_STENCIL8, 1, 1);
        gl.ClearBufferfv(GL_COLOR, 0, [0, 0, 0, 0]);
        gl.ClearBufferfi(GL_DEPTH_STENCIL, 0, 0.25f, 7);
        gl.Enable(GL_DEPTH_TEST);
        gl.Enable(GL_STENCIL_TEST);
        gl.UseProgram(LinkedProgram(QuadVertexShader, "#version 300 es\nout mediump vec4 colour; void main() { colour = vec4(1); }"));
        gl.Viewport(0, 0, 1, 1);
        BindNewVertexArray();
        foreach ((uint depth, int stencil, byte expected) in new[] { (GL_GREATER, 6, (byte)0), (GL_LESS, 7, (byte)0), (GL_GREATER, 7, (byte)255) })
        {
            gl.DepthFunc(depth);
            gl.StencilFunc(GL_EQUAL, stencil, 0xFF);
            gl.DrawArrays(GL_TRIANGLES, 0, 3);
            Check.Same(expected, ReadRgba(0, 0, 1, 1)[0], $"The colour with stencil {stencil}");
        }

        Works("clearing");
    }
}
