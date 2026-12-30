// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   21
// Annotated:        21/21
// Exempt:           3
// Human-reviewed:   0/21
// IP risk:          Low
// Security risk:    High
// Criteria:         5/5
// Resource impact:  2/10 max
// Unverified:       21
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Broiler.Native.OpenGLES.Generator;

/// <summary>A parameter of a command, as C declares it.</summary>
/// <param name="Type">Such as <c>GLuint</c> or <c>const GLfloat *</c>.</param>
/// <param name="Length">How many elements a pointer leads to, in the words of the registry. Null if it says nothing.</param>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=B7AD37
// Hairs-Human:        PENDING
internal sealed record Parameter(string Name, string Type, string? Length)
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=C11772
    // Hairs-Human:        PENDING
    public bool IsPointer => Type.Contains('*');
}

/// <summary>A command of OpenGL, as C declares it.</summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=DF574D
// Hairs-Human:        PENDING
internal sealed record Command(string Name, string ReturnType, IReadOnlyList<Parameter> Parameters)
{
    /// <summary>The declaration in C.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=19A963
    // Hairs-Human:        PENDING
    public string Prototype => $"{Glue(ReturnType, Name)}({(Parameters.Count == 0 ? "void" : string.Join(", ", Parameters.Select(parameter => Glue(parameter.Type, parameter.Name))))})";

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=E588E7
    // Hairs-Human:        PENDING
    private static string Glue(string type, string name) => type.EndsWith('*') ? type + name : $"{type} {name}";
}

/// <summary>A named number.</summary>
/// <param name="Value">As the registry writes it.</param>
/// <param name="IsLong">It has 64 bits.</param>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=3C3388
// Hairs-Human:        PENDING
internal sealed record Constant(string Name, string Value, bool IsLong);

/// <summary>What the Khronos registry of OpenGL (gl.xml) says.</summary>
// Hairs-AI:           Origin=AI; Spec=ADR-0002; IP=Low; Security=High; Resources=2; CS=9; CL=1; Fingerprint=AE91E4
// Hairs-Falsified-If: it says anything else about a command than the pinned gl.xml
// Hairs-Human:        PENDING
internal sealed class Registry
{
    private readonly XElement _root;
    private readonly Dictionary<string, Command> _commands;
    private readonly ILookup<string, XElement> _constants;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=1C7EA2
    // Hairs-Human:        PENDING
    public Registry(Stream file)
    {
        _root = XDocument.Load(file).Root!;
        _commands = _root.Element("commands")!.Elements("command").Select(ReadCommand).ToDictionary(command => command.Name, StringComparer.Ordinal);
        _constants = _root.Elements("enums").Elements("enum").ToLookup(constant => constant.Attribute("name")!.Value, StringComparer.Ordinal);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=C289A2
    // Hairs-Human:        PENDING
    public Command Command(string name) => _commands.TryGetValue(name, out Command? command)
        ? command
        : throw new GeneratorException($"The registry has no command {name}.");

    /// <summary>A constant. Where the numbers of OpenGL and OpenGL ES differ, this is the one for OpenGL ES.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=CD06A9
    // Hairs-Human:        PENDING
    public Constant Constant(string name)
    {
        XElement constant = _constants[name].OrderBy(element => element.Attribute("api")?.Value switch { null => 0, "gles2" => 1, _ => 2 }).FirstOrDefault()
            ?? throw new GeneratorException($"The registry has no constant {name}.");
        return new Constant(name, constant.Attribute("value")!.Value, constant.Attribute("type")?.Value == "ull");
    }

    /// <summary>The names of the commands or constants that a version of OpenGL adds.</summary>
    /// <param name="kind"><c>command</c> or <c>enum</c>.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=F7CC00
    // Hairs-Human:        PENDING
    public IEnumerable<string> AddedBy(string feature, string kind) => NamesIn(Feature(feature), "require", kind);

    /// <summary>The number of a version, such as 30 for GL_ES_VERSION_3_0.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=A51BCD
    // Hairs-Human:        PENDING
    public int VersionOf(string feature) => NumberOf(Feature(feature));

    /// <summary>
    /// The first version that has a command, such as 45 for 4.5. Null if there is none.
    /// </summary>
    /// <param name="api"><c>gles2</c>, which is also OpenGL ES 3, or <c>gl</c>.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=9F6A94
    // Hairs-Falsified-If: it names a version that does not have the command, or one although a later version has taken the command out
    // Hairs-Human:        PENDING
    public int? FirstVersionWith(string command, string api)
    {
        XElement[] features = [.. _root.Elements("feature").Where(feature => feature.Attribute("api")!.Value == api)];

        // The core profile has lost some commands on the way. None of them is of use here.
        if (features.Any(feature => NamesIn(feature, "remove", "command").Contains(command)))
            return null;
        return features.Where(feature => NamesIn(feature, "require", "command").Contains(command))
            .Select(feature => (int?)NumberOf(feature)).Min();
    }

    /// <summary>What an extension brings to OpenGL or OpenGL ES. Empty if it is not for that one.</summary>
    /// <param name="api"><c>gles2</c> or <c>gl</c>.</param>
    /// <param name="kind"><c>command</c> or <c>enum</c>.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=B292A2
    // Hairs-Falsified-If: it lists a command that the extension only brings to the other kind of OpenGL
    // Hairs-Human:        PENDING
    public IReadOnlyList<string> BroughtBy(string extension, string api, string kind)
    {
        XElement element = _root.Element("extensions")!.Elements("extension").SingleOrDefault(candidate => candidate.Attribute("name")!.Value == extension)
            ?? throw new GeneratorException($"The registry has no extension {extension}.");
        return element.Attribute("supported")!.Value.Split('|').Contains(api)
            ? [.. element.Elements("require").Where(part => IsFor(part, api)).Elements(kind).Select(item => item.Attribute("name")!.Value)]
            : [];
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=7A530A
    // Hairs-Human:        PENDING
    private XElement Feature(string name) => _root.Elements("feature").SingleOrDefault(element => element.Attribute("name")!.Value == name)
        ?? throw new GeneratorException($"The registry has no version {name}.");

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=051513
    // Hairs-Human:        PENDING
    private static int NumberOf(XElement feature) => decimal.ToInt32(decimal.Parse(feature.Attribute("number")!.Value, CultureInfo.InvariantCulture) * 10);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=C75970
    // Hairs-Human:        PENDING
    private static IEnumerable<string> NamesIn(XElement feature, string change, string kind) =>
        feature.Elements(change).Elements(kind).Select(item => item.Attribute("name")!.Value);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=EB2DBD
    // Hairs-Human:        PENDING
    private static bool IsFor(XElement part, string api) =>
        (part.Attribute("api")?.Value ?? api) == api && part.Attribute("profile")?.Value != "compatibility";

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=BEB09B
    // Hairs-Falsified-If: the parameters are in another order than in the registry, or one is missing
    // Hairs-Human:        PENDING
    private static Command ReadCommand(XElement element)
    {
        (string type, string name) = ReadDeclaration(element.Element("proto")!);
        return new Command(name, type, [.. element.Elements("param").Select(parameter =>
        {
            (string parameterType, string parameterName) = ReadDeclaration(parameter);
            return new Parameter(parameterName, parameterType, parameter.Attribute("len")?.Value);
        })]);
    }

    /// <summary>
    /// Takes a declaration apart, such as <c>const &lt;ptype&gt;GLuint&lt;/ptype&gt; *&lt;name&gt;ids&lt;/name&gt;</c>.
    /// The type is what is left without the name, with single spaces.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=1C9A01
    // Hairs-Falsified-If: a const or a star of the declaration is lost, or the name is still part of the type
    // Hairs-Human:        PENDING
    private static (string Type, string Name) ReadDeclaration(XElement declaration)
    {
        string name = declaration.Element("name")!.Value;
        string type = string.Concat(declaration.DescendantNodes().OfType<XText>().Where(text => text.Parent!.Name != "name").Select(text => text.Value));
        type = string.Join(' ', type.Replace("*", " * ", StringComparison.Ordinal).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return (type.Replace("* const *", "*const *", StringComparison.Ordinal).Replace("* *", "**", StringComparison.Ordinal), name);
    }
}

/// <summary>The list or the registry does not say what is needed, or they do not fit together.</summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=576F85
// Hairs-Human:        PENDING
internal sealed class GeneratorException(string message) : Exception(message);
