using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using static Broiler.Native.OpenGLES.GlesConstants;

namespace Broiler.Native.OpenGLES.Tests;

internal sealed partial class CommandTests
{
    private void Programs()
    {
        const string Source = "#version 300 es\nin vec4 position; in float shade; out float level; void main() { gl_Position = position; level = shade; }";
        uint vertex = gl.CreateShader(GL_VERTEX_SHADER);
        Check.That(gl.IsShader(vertex), "The shader is not there.");
        gl.ShaderSource(vertex, Source);
        gl.CompileShader(vertex);
        var value = new int[1];
        gl.GetShaderiv(vertex, GL_COMPILE_STATUS, value);
        Check.Same(1, value[0], "Whether the shader was compiled");
        var text = new byte[256];
        gl.GetShaderSource(vertex, out int length, text);
        Check.Same(Source, Encoding.UTF8.GetString(text, 0, length), "The source");

        uint broken = gl.CreateShader(GL_FRAGMENT_SHADER);
        gl.ShaderSource(broken, "#version 300 es\nvoid main() { nonsense; }");
        gl.CompileShader(broken);
        gl.GetShaderiv(broken, GL_COMPILE_STATUS, value);
        Check.Same(0, value[0], "Whether the wrong shader was compiled");
        gl.GetShaderInfoLog(broken, out length, text);
        Check.That(Encoding.UTF8.GetString(text, 0, length).Contains("nonsense", StringComparison.Ordinal), "The message does not name the mistake.");

        uint fragment = CompiledShader(GL_FRAGMENT_SHADER, "#version 300 es\nin mediump float level; layout(location = 1) out mediump vec4 colour; void main() { colour = vec4(level); }");
        uint program = gl.CreateProgram();
        Check.That(gl.IsProgram(program), "The program is not there.");
        gl.AttachShader(program, vertex);
        gl.AttachShader(program, fragment);
        var shaders = new uint[3];
        gl.GetAttachedShaders(program, out int count, shaders);
        Check.That(count == 2 && shaders.Contains(vertex) && shaders.Contains(fragment), "The program does not have its shaders.");
        gl.LinkProgram(program);
        gl.GetProgramiv(program, GL_LINK_STATUS, value);
        Check.Same(1, value[0], "Whether the program was linked");
        gl.BindAttribLocation(program, 5, "position");
        gl.BindAttribLocation(program, 7, "shade");
        gl.LinkProgram(program);
        Check.Same(5, gl.GetAttribLocation(program, "position"), "The place of the first attribute");
        Check.Same(7, gl.GetAttribLocation(program, "shade"), "The place of the second attribute");
        Check.Same(1, gl.GetFragDataLocation(program, "colour"), "The place of the colour");
        gl.GetProgramiv(program, GL_ACTIVE_ATTRIBUTES, value);
        Check.Same(2, value[0], "The number of attributes");
        string[] attributes = [.. Enumerable.Range(0, 2).Select(index =>
        {
            gl.GetActiveAttrib(program, (uint)index, out int length, out int size, out uint type, text);
            return $"{Encoding.UTF8.GetString(text, 0, length)} {size} {type:X}";
        }).Order(StringComparer.Ordinal)];
        Check.Same([$"position 1 {GL_FLOAT_VEC4:X}", $"shade 1 {GL_FLOAT:X}"], attributes, "The attributes");
        gl.UseProgram(program);
        Is(GL_CURRENT_PROGRAM, program);
        gl.ValidateProgram(program);
        gl.GetProgramiv(program, GL_VALIDATE_STATUS, value);
        gl.GetProgramInfoLog(program, out length, text);
        Check.That(value[0] == 1 || length > 0, "The driver does not say what is wrong.");
        Works("the program");

        // A program can be taken out of the driver and put back, if the driver has a format for that.
        gl.ProgramParameteri(program, GL_PROGRAM_BINARY_RETRIEVABLE_HINT, 1);
        gl.GetProgramiv(program, GL_PROGRAM_BINARY_RETRIEVABLE_HINT, value);
        gl.LinkProgram(program);
        gl.GetProgramiv(program, GL_PROGRAM_BINARY_LENGTH, value);
        if (One(GL_NUM_PROGRAM_BINARY_FORMATS) > 0 && value[0] > 0)
        {
            var binary = new byte[value[0]];
            gl.GetProgramBinary(program, out length, out uint format, binary);
            Works("the binary of the program");
            uint copy = gl.CreateProgram();
            gl.ProgramBinary(copy, format, binary.AsSpan(0, length));
            gl.GetProgramiv(copy, GL_LINK_STATUS, value);
            Check.Same(1, value[0], "Whether the program was read again");
            Check.Same(7, gl.GetAttribLocation(copy, "shade"), "The place of an attribute in the copy");
            gl.DeleteProgram(copy);
            Works("the program from its binary");
        }

        gl.ProgramBinary(program, 0x1234, [1, 2, 3]);
        Fails(GL_INVALID_ENUM, "a program in an unknown format");
        gl.ShaderBinary([vertex], 0x1234, [1, 2, 3]);
        Check.That(gl.GetError() != GL_NO_ERROR, "A shader in an unknown format was taken.");
        var range = new int[2];
        gl.GetShaderPrecisionFormat(GL_FRAGMENT_SHADER, GL_HIGH_FLOAT, range, out int precision);
        Check.Same([127, 127], range, "The range of numbers");
        Check.Same(23, precision, "The precision of numbers");
        gl.ReleaseShaderCompiler();

        gl.UseProgram(0);
        gl.DetachShader(program, vertex);
        gl.GetAttachedShaders(program, out count, shaders);
        Check.Same(1, count, "The number of shaders that are left");
        gl.DeleteShader(vertex);
        gl.DeleteProgram(program);
        Check.That(!gl.IsShader(vertex) && !gl.IsProgram(program), "Something is still there.");
        Works("the end of the program");
    }

    private void Uniforms()
    {
        string[] types = ["float", "vec2", "vec3", "vec4", "int", "ivec2", "ivec3", "ivec4", "uint", "uvec2", "uvec3", "uvec4"];
        string[] matrices = ["mat2", "mat3", "mat4", "mat2x3", "mat3x2", "mat2x4", "mat4x2", "mat3x4", "mat4x3"];
        var source = new StringBuilder("#version 300 es\nprecision highp float; precision highp int; out vec4 colour;\n");
        foreach (string type in types.Concat(matrices))
            source.Append($"uniform {type} {type}_[2];\n");
        source.Append("void main() { float sum = 0.0;\n");
        foreach (string type in types.Concat(matrices))
            source.Append($"sum += float({type}_[0]{(matrices.Contains(type) ? "[0].x" : type.Contains("vec", StringComparison.Ordinal) ? ".x" : "")}) + float({type}_[1]{(matrices.Contains(type) ? "[1].x" : type.Contains("vec", StringComparison.Ordinal) ? ".x" : "")});\n");
        uint program = LinkedProgram(QuadVertexShader, source.Append("colour = vec4(sum); }").ToString());
        gl.UseProgram(program);

        // One by one to the second element, and then both elements at once.
        gl.Uniform1f(At("float_[1]"), 1.5f);
        gl.Uniform2f(At("vec2_[1]"), 1.5f, 2.5f);
        gl.Uniform3f(At("vec3_[1]"), 1.5f, 2.5f, 3.5f);
        gl.Uniform4f(At("vec4_[1]"), 1.5f, 2.5f, 3.5f, 4.5f);
        gl.Uniform1i(At("int_[1]"), -1);
        gl.Uniform2i(At("ivec2_[1]"), -1, -2);
        gl.Uniform3i(At("ivec3_[1]"), -1, -2, -3);
        gl.Uniform4i(At("ivec4_[1]"), -1, -2, -3, -4);
        gl.Uniform1ui(At("uint_[1]"), 4_000_000_001);
        gl.Uniform2ui(At("uvec2_[1]"), 4_000_000_001, 2);
        gl.Uniform3ui(At("uvec3_[1]"), 4_000_000_001, 2, 3);
        gl.Uniform4ui(At("uvec4_[1]"), 4_000_000_001, 2, 3, 4);
        Works("single uniforms");
        for (int size = 1; size <= 4; size++)
        {
            Check.Same([.. new[] { 1.5f, 2.5f, 3.5f, 4.5f }[..size]], Floats($"{types[size - 1]}_[1]", size), $"The uniform {types[size - 1]}");
            Check.Same([.. new[] { -1, -2, -3, -4 }[..size]], Ints($"{types[size + 3]}_[1]", size), $"The uniform {types[size + 3]}");
            Check.Same([.. new uint[] { 4_000_000_001, 2, 3, 4 }[..size]], Uints($"{types[size + 7]}_[1]", size), $"The uniform {types[size + 7]}");
        }

        SetFloats[] floats = [gl.Uniform1fv, gl.Uniform2fv, gl.Uniform3fv, gl.Uniform4fv];
        SetInts[] ints = [gl.Uniform1iv, gl.Uniform2iv, gl.Uniform3iv, gl.Uniform4iv];
        SetUints[] uints = [gl.Uniform1uiv, gl.Uniform2uiv, gl.Uniform3uiv, gl.Uniform4uiv];
        for (int size = 1; size <= 4; size++)
        {
            int[] numbers = [.. Enumerable.Range(10 * size, 2 * size)];
            floats[size - 1](At($"{types[size - 1]}_"), Array.ConvertAll(numbers, number => (float)number));
            ints[size - 1](At($"{types[size + 3]}_"), numbers);
            uints[size - 1](At($"{types[size + 7]}_"), Array.ConvertAll(numbers, number => (uint)number));
            Check.Same([.. numbers[size..].Select(number => (float)number)], Floats($"{types[size - 1]}_[1]", size), $"The second {types[size - 1]}");
            Check.Same(numbers[size..], Ints($"{types[size + 3]}_[1]", size), $"The second {types[size + 3]}");
            Check.Same([.. numbers[size..].Select(number => (uint)number)], Uints($"{types[size + 7]}_[1]", size), $"The second {types[size + 7]}");
        }

        // Matrices go column by column. Turned around, the same numbers go row by row.
        (SetMatrix Set, int Columns, int Rows)[] setters =
        [
            (gl.UniformMatrix2fv, 2, 2), (gl.UniformMatrix3fv, 3, 3), (gl.UniformMatrix4fv, 4, 4), (gl.UniformMatrix2x3fv, 2, 3), (gl.UniformMatrix3x2fv, 3, 2),
            (gl.UniformMatrix2x4fv, 2, 4), (gl.UniformMatrix4x2fv, 4, 2), (gl.UniformMatrix3x4fv, 3, 4), (gl.UniformMatrix4x3fv, 4, 3),
        ];
        foreach ((string type, (SetMatrix set, int columns, int rows)) in matrices.Zip(setters))
        {
            int size = columns * rows;
            float[] numbers = [.. Enumerable.Range(1, 2 * size).Select(number => (float)number)];
            set(At($"{type}_"), false, numbers);
            Check.Same(numbers[size..], Floats($"{type}_[1]", size), $"The second {type}");
            set(At($"{type}_"), true, numbers);
            Check.Same([.. Enumerable.Range(0, size).Select(index => numbers[index % rows * columns + index / rows])], Floats($"{type}_", size), $"The first {type}, turned around");
        }

        Works("the uniforms");
        var one = new int[1];
        gl.GetProgramiv(program, GL_ACTIVE_UNIFORMS, one);
        Check.Same(types.Length + matrices.Length, one[0], "The number of uniforms");
        var name = new byte[64];
        gl.GetActiveUniform(program, 0, out int length, out int elements, out uint kind, name);
        Check.That(length > 0 && elements == 2 && kind != 0, "The first uniform has no name, no size or no type.");
        Check.Same(-1, gl.GetUniformLocation(program, "missing"), "The place of a uniform that does not exist");
        Works("the list of uniforms");

        int At(string name) => gl.GetUniformLocation(program, name) is >= 0 and int place ? place : throw new InvalidOperationException($"There is no uniform {name}.");

        // More room than needed, to see that nothing is written there.
        float[] Floats(string name, int size)
        {
            var values = new float[size + 1];
            gl.GetUniformfv(program, At(name), values);
            Check.Same(0f, values[size], "The value behind the uniform");
            return values[..size];
        }

        int[] Ints(string name, int size)
        {
            var values = new int[size];
            gl.GetUniformiv(program, At(name), values);
            return values;
        }

        uint[] Uints(string name, int size)
        {
            var values = new uint[size];
            gl.GetUniformuiv(program, At(name), values);
            return values;
        }
    }

    private void UniformBlocks()
    {
        uint program = LinkedProgram(QuadVertexShader, """
            #version 300 es
            layout(std140) uniform First { highp vec4 a; highp float b; };
            layout(std140) uniform Second { highp vec4 c; };
            out highp vec4 colour;
            void main() { colour = a * b + c; }
            """);
        uint block = gl.GetUniformBlockIndex(program, "First");
        Check.That(block != GL_INVALID_INDEX && gl.GetUniformBlockIndex(program, "Third") == GL_INVALID_INDEX, "The wrong blocks are there.");
        var name = new byte[32];
        gl.GetActiveUniformBlockName(program, block, out int length, name);
        Check.Same("First", Encoding.UTF8.GetString(name, 0, length), "The name of the block");
        var value = new int[1];
        gl.GetActiveUniformBlockiv(program, block, GL_UNIFORM_BLOCK_DATA_SIZE, value);
        Check.Same(32, value[0], "The size of the block");
        gl.GetActiveUniformBlockiv(program, block, GL_UNIFORM_BLOCK_ACTIVE_UNIFORMS, value);
        Check.Same(2, value[0], "The number of uniforms in the block");

        // The list is as long as the block says, so one place is not enough.
        Check.Fails<ArgumentException>(() => gl.GetActiveUniformBlockiv(program, block, GL_UNIFORM_BLOCK_ACTIVE_UNIFORM_INDICES, value), "room for 2 values");
        var members = new int[2];
        gl.GetActiveUniformBlockiv(program, block, GL_UNIFORM_BLOCK_ACTIVE_UNIFORM_INDICES, members);
        var indices = new uint[3];
        gl.GetUniformIndices(program, ["b", "a", "missing"], indices);
        Check.Same(GL_INVALID_INDEX, indices[2], "The number of a uniform that does not exist");
        Check.Same([.. members.Order()], [.. indices[..2].Select(index => (int)index).Order()], "The uniforms of the block");
        gl.GetActiveUniformsiv(program, indices.AsSpan(0, 2), GL_UNIFORM_OFFSET, members);
        Check.Same([16, 0], members, "The places in the block");
        gl.UniformBlockBinding(program, block, 3);
        gl.GetActiveUniformBlockiv(program, block, GL_UNIFORM_BLOCK_BINDING, value);
        Check.Same(3, value[0], "The buffer of the block");
        Works("the blocks");
    }

    private void VertexAttributes()
    {
        BindNewVertexArray();
        var buffer = new uint[1];
        gl.GenBuffers(buffer);
        gl.BindBuffer(GL_ARRAY_BUFFER, buffer[0]);
        gl.BufferData(GL_ARRAY_BUFFER, 64, GL_STATIC_DRAW);
        gl.VertexAttribPointer(1, 3, GL_SHORT, true, 8, 12);
        gl.EnableVertexAttribArray(1);
        gl.VertexAttribDivisor(1, 2);
        gl.VertexAttribIPointer(2, 2, GL_UNSIGNED_BYTE, 4, 5);
        Check.Same([1, 3, 8, (int)GL_SHORT, 1, 0, 2, (int)buffer[0]], Description(1), "The first attribute");
        Check.Same([0, 2, 4, (int)GL_UNSIGNED_BYTE, 0, 1, 0, (int)buffer[0]], Description(2), "The second attribute");
        gl.GetVertexAttribPointerv(1, GL_VERTEX_ATTRIB_ARRAY_POINTER, out nint offset);
        Check.Same(12, offset, "The start of the first attribute");
        gl.DisableVertexAttribArray(1);
        Check.Same(0, Description(1)[0], "Whether the first attribute is on");

        // The value of an attribute that does not come from a buffer.
        gl.VertexAttrib1f(3, 1.5f);
        Check.Same([1.5f, 0, 0, 1], Current(), "One number");
        gl.VertexAttrib2f(3, 1.5f, 2.5f);
        Check.Same([1.5f, 2.5f, 0, 1], Current(), "Two numbers");
        gl.VertexAttrib3f(3, 1.5f, 2.5f, 3.5f);
        Check.Same([1.5f, 2.5f, 3.5f, 1], Current(), "Three numbers");
        gl.VertexAttrib4f(3, 1.5f, 2.5f, 3.5f, 4.5f);
        Check.Same([1.5f, 2.5f, 3.5f, 4.5f], Current(), "Four numbers");
        gl.VertexAttrib1fv(3, [5.5f]);
        Check.Same([5.5f, 0, 0, 1], Current(), "One number of a list");
        gl.VertexAttrib2fv(3, [5.5f, 6.5f]);
        Check.Same([5.5f, 6.5f, 0, 1], Current(), "Two numbers of a list");
        gl.VertexAttrib3fv(3, [5.5f, 6.5f, 7.5f]);
        Check.Same([5.5f, 6.5f, 7.5f, 1], Current(), "Three numbers of a list");
        gl.VertexAttrib4fv(3, [5.5f, 6.5f, 7.5f, 8.5f]);
        Check.Same([5.5f, 6.5f, 7.5f, 8.5f], Current(), "Four numbers of a list");
        var ints = new int[4];
        gl.VertexAttribI4i(3, -1, 2, -3, 4);
        gl.GetVertexAttribIiv(3, GL_CURRENT_VERTEX_ATTRIB, ints);
        Check.Same([-1, 2, -3, 4], ints, "Numbers with a sign");
        gl.VertexAttribI4iv(3, [5, -6, 7, -8]);
        gl.GetVertexAttribIiv(3, GL_CURRENT_VERTEX_ATTRIB, ints);
        Check.Same([5, -6, 7, -8], ints, "A list of numbers with a sign");
        var uints = new uint[4];
        gl.VertexAttribI4ui(3, 4_000_000_000, 2, 3, 4);
        gl.GetVertexAttribIuiv(3, GL_CURRENT_VERTEX_ATTRIB, uints);
        Check.Same([4_000_000_000, 2, 3, 4], uints, "Numbers without a sign");
        gl.VertexAttribI4uiv(3, [1, 2, 3, 4_000_000_000]);
        gl.GetVertexAttribIuiv(3, GL_CURRENT_VERTEX_ATTRIB, uints);
        Check.Same([1, 2, 3, 4_000_000_000], uints, "A list of numbers without a sign");
        Works("the attributes");

        int[] Description(uint index) =>
        [
            .. new[]
            {
                GL_VERTEX_ATTRIB_ARRAY_ENABLED, GL_VERTEX_ATTRIB_ARRAY_SIZE, GL_VERTEX_ATTRIB_ARRAY_STRIDE, GL_VERTEX_ATTRIB_ARRAY_TYPE,
                GL_VERTEX_ATTRIB_ARRAY_NORMALIZED, GL_VERTEX_ATTRIB_ARRAY_INTEGER, GL_VERTEX_ATTRIB_ARRAY_DIVISOR, GL_VERTEX_ATTRIB_ARRAY_BUFFER_BINDING,
            }.Select(name =>
            {
                var value = new int[1];
                gl.GetVertexAttribiv(index, name, value);
                return value[0];
            }),
        ];

        float[] Current()
        {
            var values = new float[4];
            gl.GetVertexAttribfv(3, GL_CURRENT_VERTEX_ATTRIB, values);
            return values;
        }
    }

    private void Triangle()
    {
        gl.UseProgram(LinkedProgram(
            "#version 300 es\nin vec2 position; in vec3 colour; out vec3 blend; void main() { gl_Position = vec4(position, 0, 1); blend = colour; }",
            "#version 300 es\nin mediump vec3 blend; out mediump vec4 colour; void main() { colour = vec4(blend, 1); }", "position", "colour"));
        gl.BindFramebuffer(GL_FRAMEBUFFER, NewFramebuffer());
        AddRenderbuffer(GL_COLOR_ATTACHMENT0, GL_RGBA8, 8, 8);
        BindNewVertexArray();
        var buffer = new uint[1];
        gl.GenBuffers(buffer);
        gl.BindBuffer(GL_ARRAY_BUFFER, buffer[0]);
        gl.BufferData(GL_ARRAY_BUFFER, MemoryMarshal.AsBytes<float>([-1, -1, 1, 0, 0, 1, -1, 1, 0, 0, -1, 1, 1, 0, 0]), GL_STATIC_DRAW);
        gl.VertexAttribPointer(0, 2, GL_FLOAT, false, 20, 0);
        gl.VertexAttribPointer(1, 3, GL_FLOAT, false, 20, 8);
        gl.EnableVertexAttribArray(0);
        gl.EnableVertexAttribArray(1);
        gl.Viewport(0, 0, 8, 8);
        gl.ClearColor(0, 0, 1, 1);
        gl.Clear(GL_COLOR_BUFFER_BIT);
        gl.DrawArrays(GL_TRIANGLES, 0, 3);
        Check.Same([255, 0, 0, 255], ReadRgba(0, 0, 1, 1), "The colour inside the triangle");
        Check.Same([0, 0, 255, 255], ReadRgba(7, 7, 1, 1), "The colour outside the triangle");
        Works("the triangle");
    }

    private void Drawing()
    {
        // Each vertex sets one pixel of four, and each instance moves it one to the right.
        gl.UseProgram(LinkedProgram(
            "#version 300 es\nin float place; in int step_; void main() { gl_Position = vec4((place + float(step_) + 0.5) / 2.0 - 1.0, 0, 0, 1); gl_PointSize = 1.0; }",
            "#version 300 es\nout mediump vec4 colour; void main() { colour = vec4(1); }", "place", "step_"));
        gl.BindFramebuffer(GL_FRAMEBUFFER, NewFramebuffer());
        AddRenderbuffer(GL_COLOR_ATTACHMENT0, GL_RGBA8, 4, 1);
        gl.Viewport(0, 0, 4, 1);
        uint array = BindNewVertexArray();
        Check.That(gl.IsVertexArray(array), "The vertex array is not there.");
        var buffers = new uint[3];
        gl.GenBuffers(buffers);
        gl.BindBuffer(GL_ARRAY_BUFFER, buffers[0]);
        gl.BufferData(GL_ARRAY_BUFFER, [0, 1, 2, 3], GL_STATIC_DRAW);
        gl.VertexAttribPointer(0, 1, GL_UNSIGNED_BYTE, false, 1, 0);
        gl.EnableVertexAttribArray(0);
        gl.BindBuffer(GL_ARRAY_BUFFER, buffers[1]);
        gl.BufferData(GL_ARRAY_BUFFER, MemoryMarshal.AsBytes<int>([0, 1, 2, 3]), GL_STATIC_DRAW);
        gl.VertexAttribIPointer(1, 1, GL_INT, 4, 0);
        gl.VertexAttribDivisor(1, 1);
        gl.EnableVertexAttribArray(1);

        Check.Same("0110", Drawn(() => gl.DrawArrays(GL_POINTS, 1, 2)), "The points of glDrawArrays");
        Check.Same("0111", Drawn(() => gl.DrawArraysInstanced(GL_POINTS, 1, 1, 3)), "The points of glDrawArraysInstanced");
        gl.BindBuffer(GL_ELEMENT_ARRAY_BUFFER, buffers[2]);
        gl.BufferData(GL_ELEMENT_ARRAY_BUFFER, MemoryMarshal.AsBytes<ushort>([2, 0, 3, 1]), GL_STATIC_DRAW);
        Check.Same("1001", Drawn(() => gl.DrawElements(GL_POINTS, 2, GL_UNSIGNED_SHORT, 2)), "The points of glDrawElements");
        Check.Same("0101", Drawn(() => gl.DrawRangeElements(GL_POINTS, 1, 3, 2, GL_UNSIGNED_SHORT, 4)), "The points of glDrawRangeElements");
        Check.Same("1100", Drawn(() => gl.DrawElementsInstanced(GL_POINTS, 1, GL_UNSIGNED_SHORT, 2, 2)), "The points of glDrawElementsInstanced");
        gl.BindVertexArray(0);
        gl.DeleteVertexArrays([array]);
        Check.That(!gl.IsVertexArray(array), "The vertex array is still there.");
        Works("drawing");

        string Drawn(Action draw)
        {
            gl.Clear(GL_COLOR_BUFFER_BIT);
            draw();
            return string.Concat(ReadRgba(0, 0, 4, 1).Where((_, index) => index % 4 == 0).Select(red => red == 0 ? '0' : '1'));
        }
    }

    private void Queries()
    {
        gl.UseProgram(LinkedProgram(QuadVertexShader, "#version 300 es\nout mediump vec4 colour; void main() { colour = vec4(1); }"));
        gl.BindFramebuffer(GL_FRAMEBUFFER, NewFramebuffer());
        AddRenderbuffer(GL_COLOR_ATTACHMENT0, GL_RGBA8, 2, 2);
        gl.Viewport(0, 0, 2, 2);
        BindNewVertexArray();
        var queries = new uint[2];
        gl.GenQueries(queries);
        var value = new int[1];
        for (int i = 0; i < 2; i++)
        {
            gl.BeginQuery(GL_ANY_SAMPLES_PASSED, queries[i]);
            gl.GetQueryiv(GL_ANY_SAMPLES_PASSED, GL_CURRENT_QUERY, value);
            Check.Same((int)queries[i], value[0], "The current query");
            if (i == 1)
                gl.DrawArrays(GL_TRIANGLES, 0, 3);
            gl.EndQuery(GL_ANY_SAMPLES_PASSED);
        }

        Check.That(gl.IsQuery(queries[0]), "The query is not there.");
        var result = new uint[1];
        gl.GetQueryObjectuiv(queries[0], GL_QUERY_RESULT, result);
        Check.Same(0u, result[0], "Whether nothing was drawn");
        gl.GetQueryObjectuiv(queries[1], GL_QUERY_RESULT, result);
        Check.That(result[0] != 0, "The triangle was not noticed.");
        gl.DeleteQueries(queries);
        Check.That(!gl.IsQuery(queries[0]), "The query is still there.");
        Works("the queries");
    }

    private void TransformFeedback()
    {
        uint program = gl.CreateProgram();
        gl.AttachShader(program, CompiledShader(GL_VERTEX_SHADER, "#version 300 es\nflat out int number; out vec2 pair; void main() { number = gl_VertexID * 10; pair = vec2(gl_VertexID, 0.5); gl_Position = vec4(0); }"));
        gl.AttachShader(program, CompiledShader(GL_FRAGMENT_SHADER, "#version 300 es\nout mediump vec4 colour; void main() { colour = vec4(1); }"));
        gl.TransformFeedbackVaryings(program, ["number", "pair"], GL_INTERLEAVED_ATTRIBS);
        gl.LinkProgram(program);
        var name = new byte[16];
        gl.GetTransformFeedbackVarying(program, 1, out int length, out int size, out uint type, name);
        Check.Same("pair", Encoding.UTF8.GetString(name, 0, length), "The name of the second output");
        Check.That(size == 1 && type == GL_FLOAT_VEC2, "The second output is not one vec2.");
        gl.UseProgram(program);

        // Nothing is drawn here, but without a complete framebuffer nothing would run either.
        AttachRenderbuffer(GL_COLOR_ATTACHMENT0, GL_RGBA8, 1, 1);
        BindNewVertexArray();
        var buffer = new uint[1];
        gl.GenBuffers(buffer);
        var feedback = new uint[1];
        gl.GenTransformFeedbacks(feedback);
        gl.BindTransformFeedback(GL_TRANSFORM_FEEDBACK, feedback[0]);
        Check.That(gl.IsTransformFeedback(feedback[0]), "The transform feedback is not there.");
        gl.BindBufferBase(GL_TRANSFORM_FEEDBACK_BUFFER, 0, buffer[0]);
        gl.BufferData(GL_TRANSFORM_FEEDBACK_BUFFER, 48, GL_STREAM_READ);
        gl.Enable(GL_RASTERIZER_DISCARD);
        gl.BeginTransformFeedback(GL_POINTS);
        gl.DrawArrays(GL_POINTS, 1, 1);
        gl.PauseTransformFeedback();
        Is(GL_TRANSFORM_FEEDBACK_PAUSED, 1);
        gl.DrawArrays(GL_POINTS, 5, 1);
        gl.ResumeTransformFeedback();
        gl.DrawArrays(GL_POINTS, 2, 1);
        gl.EndTransformFeedback();
        byte[] written = Contents(GL_TRANSFORM_FEEDBACK_BUFFER, 0, 24);
        Check.Same([10, 20], [BitConverter.ToInt32(written, 0), BitConverter.ToInt32(written, 12)], "The numbers");
        Check.Same([1, 0.5f, 2, 0.5f], [.. new[] { 4, 8, 16, 20 }.Select(place => BitConverter.ToSingle(written, place))], "The pairs");
        gl.BindTransformFeedback(GL_TRANSFORM_FEEDBACK, 0);
        gl.DeleteTransformFeedbacks(feedback);
        Check.That(!gl.IsTransformFeedback(feedback[0]), "The transform feedback is still there.");
        Works("the transform feedback");
    }

    private void Fences()
    {
        nint fence = gl.FenceSync(GL_SYNC_GPU_COMMANDS_COMPLETE, 0);
        Check.That(gl.IsSync(fence), "The fence is not there.");
        gl.WaitSync(fence, 0, GL_TIMEOUT_IGNORED);
        uint end = gl.ClientWaitSync(fence, GL_SYNC_FLUSH_COMMANDS_BIT, 10_000_000_000);
        Check.That(end is GL_ALREADY_SIGNALED or GL_CONDITION_SATISFIED, $"The wait ended with 0x{end:X}.");
        var values = new int[2];
        gl.GetSynciv(fence, GL_SYNC_STATUS, out int length, values);
        Check.Same(1, length, "The number of values");
        Check.Same((int)GL_SIGNALED, values[0], "The state of the fence");
        gl.DeleteSync(fence);
        Check.That(!gl.IsSync(fence), "The fence is still there.");
        gl.Flush();
        gl.Finish();
        Works("the fences");
    }

    private void Extensions()
    {
        Group(gl.HasRobustness, "HasRobustness", () => Check.Same(GL_NO_ERROR, gl.GetGraphicsResetStatus(), "Whether the driver was reset"));
        Group(gl.HasParallelCompile, "HasParallelCompile", () =>
        {
            gl.MaxShaderCompilerThreadsKHR(2);
            Is(GL_MAX_SHADER_COMPILER_THREADS_KHR, 2);
        });
        Group(gl.HasTimerQueries, "HasTimerQueries", TimerQueries);
        Group(gl.HasIndexedDrawBuffers, "HasIndexedDrawBuffers", IndexedDrawBuffers);
        Group(gl.HasClipControl, "HasClipControl", () =>
        {
            gl.ClipControl(GL_UPPER_LEFT, GL_ZERO_TO_ONE);
            Is(GL_CLIP_ORIGIN, GL_UPPER_LEFT);
            Is(GL_CLIP_DEPTH_MODE, GL_ZERO_TO_ONE);
        });
        Group(gl.HasDebugOutput, "HasDebugOutput", DebugOutput);
    }

    /// <summary>The software driver in CI has all these groups. A real one may lack some, which is no mistake.</summary>
    private void Group(bool isThere, string flag, Action run)
    {
        if (isThere)
        {
            run();
            Works($"the commands behind {flag}");
            return;
        }

        Check.That(!gl.GetString(GL_RENDERER)!.Contains("llvmpipe", StringComparison.Ordinal), $"{flag} is false, although Mesa's software driver has these commands.");
        Console.WriteLine($"  not tested: this driver does not have the commands behind {flag}");
    }

    private void TimerQueries()
    {
        var query = new uint[1];
        gl.GenQueries(query);
        gl.QueryCounter(query[0], GL_TIMESTAMP);
        var time = new ulong[1];
        gl.GetQueryObjectui64v(query[0], GL_QUERY_RESULT, time);
        var signed = new long[1];
        gl.GetQueryObjecti64v(query[0], GL_QUERY_RESULT, signed);
        Check.That(time[0] > 0 && signed[0] == (long)time[0], "The time is missing.");
    }

    private void IndexedDrawBuffers()
    {
        gl.Enablei(GL_BLEND, 1);
        Check.That(gl.IsEnabledi(GL_BLEND, 1) && !gl.IsEnabledi(GL_BLEND, 0), "The wrong buffer blends.");
        gl.Disablei(GL_BLEND, 1);
        Check.That(!gl.IsEnabledi(GL_BLEND, 1), "The buffer still blends.");
        gl.BlendEquationi(1, GL_FUNC_SUBTRACT);
        Check.Same([(int)GL_FUNC_ADD, (int)GL_FUNC_SUBTRACT], [Indexed(GL_BLEND_EQUATION_ALPHA, 0), Indexed(GL_BLEND_EQUATION_ALPHA, 1)], "How two buffers blend");
        gl.BlendEquationSeparatei(1, GL_MIN, GL_MAX);
        Check.Same([(int)GL_MIN, (int)GL_MAX], [Indexed(GL_BLEND_EQUATION_RGB, 1), Indexed(GL_BLEND_EQUATION_ALPHA, 1)], "How one buffer blends");
        gl.BlendFunci(1, GL_ONE, GL_SRC_ALPHA);
        Check.Same([(int)GL_ONE, (int)GL_SRC_ALPHA], [Indexed(GL_BLEND_SRC_ALPHA, 1), Indexed(GL_BLEND_DST_RGB, 1)], "The factors");
        gl.BlendFuncSeparatei(1, GL_SRC_COLOR, GL_DST_COLOR, GL_ONE, GL_ZERO);
        Check.Same([(int)GL_SRC_COLOR, (int)GL_DST_COLOR, (int)GL_ONE, (int)GL_ZERO],
            [Indexed(GL_BLEND_SRC_RGB, 1), Indexed(GL_BLEND_DST_RGB, 1), Indexed(GL_BLEND_SRC_ALPHA, 1), Indexed(GL_BLEND_DST_ALPHA, 1)], "The four factors");
        gl.ColorMaski(1, true, false, true, false);
        var mask = new int[4];
        gl.GetIntegeri_v(GL_COLOR_WRITEMASK, 1, mask);
        Check.Same([1, 0, 1, 0], mask, "The mask of the second buffer");
    }

    private void DebugOutput()
    {
        uint[] sources = new uint[3], types = new uint[3], ids = new uint[3], severities = new uint[3];
        var lengths = new int[3];
        var messages = new byte[4096];
        gl.Enable(GL_DEBUG_OUTPUT);
        gl.Enable(GL_DEBUG_OUTPUT_SYNCHRONOUS);
        gl.DebugMessageControl(GL_DONT_CARE, GL_DONT_CARE, GL_DONT_CARE, [], false);
        gl.DebugMessageControl(GL_DEBUG_SOURCE_APPLICATION, GL_DEBUG_TYPE_MARKER, GL_DONT_CARE, [42], true);
        while (gl.GetDebugMessageLog(sources, types, ids, severities, lengths, messages) > 0)
        {
            // What the driver has said by itself until now.
        }

        gl.DebugMessageInsert(GL_DEBUG_SOURCE_APPLICATION, GL_DEBUG_TYPE_MARKER, 41, GL_DEBUG_SEVERITY_NOTIFICATION, "not wanted");
        gl.DebugMessageInsert(GL_DEBUG_SOURCE_APPLICATION, GL_DEBUG_TYPE_MARKER, 42, GL_DEBUG_SEVERITY_NOTIFICATION, "Größe");
        Check.Same(1u, gl.GetDebugMessageLog(sources, types, ids, severities, lengths, messages), "The number of messages");
        Check.Same([GL_DEBUG_SOURCE_APPLICATION, GL_DEBUG_TYPE_MARKER, 42, GL_DEBUG_SEVERITY_NOTIFICATION], [sources[0], types[0], ids[0], severities[0]], "The message");
        Check.Same("Größe\0", Encoding.UTF8.GetString(messages, 0, lengths[0]), "The text of the message");

        string? heard = null;
        DebugCallback callback = (_, _, id, _, length, message, parameter) => heard = $"{id} {Marshal.PtrToStringUTF8(message, length)} {parameter}";
        gl.DebugMessageCallback(Marshal.GetFunctionPointerForDelegate(callback), 7);
        gl.DebugMessageInsert(GL_DEBUG_SOURCE_APPLICATION, GL_DEBUG_TYPE_MARKER, 42, GL_DEBUG_SEVERITY_NOTIFICATION, "called");
        gl.DebugMessageCallback(0, 0);
        GC.KeepAlive(callback);
        Check.Same("42 called 7", heard, "What the driver called with");
    }

    private delegate void SetFloats(int place, ReadOnlySpan<float> values);

    private delegate void SetInts(int place, ReadOnlySpan<int> values);

    private delegate void SetUints(int place, ReadOnlySpan<uint> values);

    private delegate void SetMatrix(int place, bool isTurned, ReadOnlySpan<float> values);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void DebugCallback(uint source, uint type, uint id, uint severity, int length, nint message, nint parameter);
}
