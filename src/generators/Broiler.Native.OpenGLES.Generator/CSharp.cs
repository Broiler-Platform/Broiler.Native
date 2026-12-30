// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   11
// Annotated:        11/11
// Exempt:           0
// Human-reviewed:   0/11
// IP risk:          Low
// Security risk:    High
// Criteria:         7/7
// Resource impact:  0/10 max
// Unverified:       11
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Linq;

namespace Broiler.Native.OpenGLES.Generator;

/// <summary>How things from C are called in C#.</summary>
// Hairs-AI:           Origin=AI; Spec=ADR-0002; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=93770D
// Hairs-Falsified-If: a type of C is called something in C# that the driver would read differently
// Hairs-Human:        PENDING
internal static class CSharp
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=D0A082
    // Hairs-Human:        PENDING
    private static readonly string[] Keywords = ["params", "ref", "string"];

    /// <summary>The type of a number in a method. A pointer or a handle is an <c>nint</c>.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=826107
    // Hairs-Falsified-If: a type gets a C# type of another size or sign than the C compiler gives it with GLES3/gl3.h, such as anything but uint for GLenum
    // Hairs-Human:        PENDING
    public static string TypeOf(string type) => type switch
    {
        "GLboolean" => "bool",
        "GLenum" or "GLbitfield" or "GLuint" => "uint",
        "GLint" or "GLsizei" => "int",
        "GLfloat" => "float",
        "GLint64" => "long",
        "GLuint64" => "ulong",
        "GLintptr" or "GLsizeiptr" or "GLsync" or "GLeglImageOES" or "GLDEBUGPROC" or "GLDEBUGPROCARB" or "GLDEBUGPROCKHR" => "nint",
        "void" => "void",
        _ => throw new GeneratorException($"There is no C# type for '{type}'."),
    };

    /// <summary>The type of what a pointer leads to, as an element of a span. Letters and plain memory are bytes.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=6EBA02
    // Hairs-Falsified-If: a span gets elements of another size than those that the pointer leads to
    // Hairs-Human:        PENDING
    public static string ElementOf(string type)
    {
        string element = type.Replace("const ", "", StringComparison.Ordinal).TrimEnd('*').TrimEnd();
        return element is "void" or "GLchar" or "GLubyte" or "GLboolean" ? "byte" : TypeOf(element);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=03DCCC
    // Hairs-Falsified-If: a pointer that the driver writes through is taken for one that it only reads
    // Hairs-Human:        PENDING
    public static bool IsReadOnly(string type) => type.StartsWith("const ", StringComparison.Ordinal);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=44CB07
    // Hairs-Human:        PENDING
    public static string NameOf(string parameter) => Keywords.Contains(parameter) ? "@" + parameter : parameter;

    /// <summary>Such as <c>pBuffers</c> for <c>buffers</c>.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=045415
    // Hairs-Human:        PENDING
    public static string PointerName(string parameter) => $"p{char.ToUpperInvariant(parameter[0])}{parameter[1..]}";

    /// <summary>The type of a pointer to a command.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=9582C5
    // Hairs-Falsified-If: the types are in another order than the parameters of the command, or the type of the answer is not the last one
    // Hairs-Human:        PENDING
    public static string PointerTypeOf(Command command) =>
        $"delegate* unmanaged<{string.Concat(command.Parameters.Select(parameter => NativeTypeOf(parameter.Type) + ", "))}{NativeTypeOf(command.ReturnType)}>";

    /// <summary>What a method gives back. Text becomes a string, and memory an address.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=07AD35
    // Hairs-Falsified-If: an answer of the driver gets a narrower type than it has, such as int for a GLsync
    // Hairs-Human:        PENDING
    public static string ReturnTypeOf(Command command) => command.ReturnType switch
    {
        "const GLubyte *" => "string?",
        "void *" => "nint",
        _ => TypeOf(command.ReturnType),
    };

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=7088C6
    // Hairs-Human:        PENDING
    public static string ReturnedFrom(Command command, string call) => command.ReturnType switch
    {
        "const GLubyte *" => $"Marshal.PtrToStringUTF8((nint){call})",
        "void *" => $"(nint){call}",
        "GLboolean" => $"{call} != 0",
        _ => call,
    };

    /// <summary>A type as the driver sees it.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=2; Fingerprint=4EE317
    // Hairs-Falsified-If: a type with two stars loses one of them, or GLboolean becomes anything but one byte
    // Hairs-Human:        PENDING
    private static string NativeTypeOf(string type)
    {
        if (type == "GLboolean")
            return "byte";
        int stars = type.Count(character => character == '*');
        if (stars == 0)
            return TypeOf(type);
        string element = type.Replace("const", "", StringComparison.Ordinal).Replace("*", "", StringComparison.Ordinal).Trim();
        return (element == "void" ? "void" : ElementOf(element)) + new string('*', stars);
    }
}
