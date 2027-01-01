// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   12
// Annotated:        12/12
// Exempt:           0
// Human-reviewed:   0/12
// IP risk:          Low
// Security risk:    High
// Criteria:         6/6
// Resource impact:  2/10 max
// Unverified:       12
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Broiler.Native.OpenGLES.Generator;

/// <summary>Writes the two generated files.</summary>
// Hairs-AI:           Origin=AI; Spec=ADR-0002; IP=Low; Security=High; Resources=2; CS=8; CL=3; Fingerprint=84C223
// Hairs-Falsified-If: eng/check-gl-bindings.mjs reports a problem in the files that it writes from the pinned registry
// Hairs-Human:        PENDING
internal sealed class FileWriter(Registry registry, CommandList list)
{
    /// <summary>Endings of names that say who brought a command.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=354BE7
    // Hairs-Human:        PENDING
    private static readonly string[] Vendors = ["KHR", "EXT", "OES", "ARB"];

    /// <summary>The names of the files and what is in them.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=8; CL=2; Fingerprint=E1509D
    // Hairs-Falsified-If: it answers with files although desktop OpenGL lacks a core command in the version that commands.json names
    // Hairs-Human:        PENDING
    public IEnumerable<(string Name, string Text)> Write()
    {
        Command[] core = [.. list.Features.SelectMany(feature => registry.AddedBy(feature, "command")).Distinct().Select(registry.Command)];
        foreach (Command command in core)
        {
            if (registry.FirstVersionWith(command.Name, "gl") is not { } version || version > list.DesktopVersion)
                throw new GeneratorException($"Desktop OpenGL {list.DesktopVersion / 10}.{list.DesktopVersion % 10} does not have {command.Name}.");
        }

        yield return ("GlesFunctions.g.cs", WriteFunctions(core));
        yield return ("GlesConstants.g.cs", WriteConstants());
        if (list.UnusedRules.Any())
            throw new GeneratorException($"commands.json has rules for parameters that do not exist: {string.Join(", ", list.UnusedRules)}.");
    }

    // ---- functions ---------------------------------------------------------------------------------

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=2; CS=8; CL=3; Fingerprint=D670B5
    // Hairs-Falsified-If: a field is loaded with the address of another command, or a command without a method is not named in commands.json
    // Hairs-Human:        PENDING
    private string WriteFunctions(Command[] core)
    {
        var text = Begin("using System;\nusing System.Runtime.InteropServices;\n\n");
        text.Append("public sealed unsafe partial class GlesFunctions\n{\n");

        (Group Group, Command[] Commands)[] groups = [.. list.Groups.Select(group => (group, group.Commands.Select(registry.Command).ToArray()))];
        foreach (Command command in core.Concat(groups.SelectMany(group => group.Commands)))
            text.Append($"    private readonly {CSharp.PointerTypeOf(command)} _{command.Name};\n");

        text.Append("\n    private GlesFunctions(GlesLoader loader)\n    {\n");
        text.Append(CultureInfo.InvariantCulture, $"        loader.RequireVersion(es: {registry.VersionOf(list.Features[^1])}, desktop: {list.DesktopVersion});\n");
        text.Append("        IsDesktop = loader.IsDesktop;\n        Version = loader.Version;\n        Extensions = loader.Extensions;\n\n");
        foreach (Command command in core)
            text.Append($"        _{command.Name} = ({CSharp.PointerTypeOf(command)})loader.Find(\"{command.Name}\");\n");
        text.Append("        loader.RequireAll();\n");
        foreach ((Group group, Command[] commands) in groups)
            WriteLoading(text, group, commands);
        text.Append("    }\n");

        foreach ((Group group, _) in groups)
            text.Append($"\n    /// <summary>{group.Reason} Without this, these commands throw a <see cref=\"NotSupportedException\"/>: {string.Join(", ", group.Commands.Where(command => !list.Hidden.ContainsKey(command)).Select(command => command[2..]))}.</summary>\n    public bool {FlagOf(group)} {{ get; }}\n");

        foreach ((Command command, string? group) in core.Select(command => (command, (string?)null))
            .Concat(groups.SelectMany(group => group.Commands.Select(command => (command, (string?)FlagOf(group.Group))))))
        {
            if (list.ByHand.ContainsKey(command.Name) || list.Hidden.ContainsKey(command.Name))
                continue;
            text.Append('\n');
            foreach (string line in MethodWriter.Write(list, command, group))
                text.Append(line.Length > 0 ? $"    {line}\n" : "\n");
        }

        return text.Append("}\n").ToString();
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=15A916
    // Hairs-Human:        PENDING
    private static string FlagOf(Group group) => "Has" + group.Name;

    /// <summary>Writes the lines that look for the commands of a group, with every way in which a driver can have them.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=3; Fingerprint=89A145
    // Hairs-Falsified-If: the place of an address in its group is not that of the command whose field gets it
    // Hairs-Human:        PENDING
    private void WriteLoading(StringBuilder text, Group group, Command[] commands)
    {
        string[] stems = [.. commands.Select(command => StemOf(command.Name))];
        string pointers = char.ToLowerInvariant(group.Name[0]) + group.Name[1..];
        text.Append($"\n        nint[] {pointers} = loader.FindGroup(\n            [{string.Join(", ", stems.Select(stem => $"\"{stem}\""))}]");

        int? es = LastOf(commands, "gles2");
        int? desktop = LastOf(commands, "gl");
        if (es is not null || desktop is not null)
            text.Append(CultureInfo.InvariantCulture, $",\n            GlesProvider.Version(es: {es ?? 0}, desktop: {desktop ?? 0})");
        foreach (string extension in group.Extensions)
        {
            string? esEnding = EndingIn(extension, "gles2", commands, stems);
            string? desktopEnding = EndingIn(extension, "gl", commands, stems);
            if (esEnding is null && desktopEnding is null)
                throw new GeneratorException($"{extension} does not have all commands of {group.Name}.");
            text.Append($",\n            GlesProvider.Extension(\"{extension}\", es: {Quote(esEnding)}, desktop: {Quote(desktopEnding)})");
        }

        text.Append(");\n");
        for (int i = 0; i < commands.Length; i++)
            text.Append(CultureInfo.InvariantCulture, $"        _{commands[i].Name} = ({CSharp.PointerTypeOf(commands[i])}){pointers}[{i}];\n");
        text.Append($"        {FlagOf(group)} = {pointers}[0] != 0;\n");

        static string Quote(string? ending) => ending is null ? "null" : $"\"{ending}\"";
    }

    /// <summary>The first version that has all of these commands under these names.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=EBCD4D
    // Hairs-Falsified-If: it names a version that lacks one of the commands
    // Hairs-Human:        PENDING
    private int? LastOf(Command[] commands, string api)
    {
        int?[] versions = [.. commands.Select(command => registry.FirstVersionWith(command.Name, api))];
        return versions.Contains(null) ? null : versions.Max();
    }

    /// <summary>
    /// What an extension puts after the names of all these commands. Null if it does not have them all. The
    /// types have to be the same, because one method calls all variants.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=2; Fingerprint=D86E68
    // Hairs-Falsified-If: it names an ending with which the extension does not bring every command, or accepts a variant with other types
    // Hairs-Human:        PENDING
    private string? EndingIn(string extension, string api, Command[] commands, string[] stems)
    {
        IReadOnlyList<string> brought = registry.BroughtBy(extension, api, "command");
        foreach (string ending in Vendors.Prepend(""))
        {
            if (!stems.All(stem => brought.Contains(stem + ending)))
                continue;
            foreach ((Command command, string stem) in commands.Zip(stems))
            {
                if (CSharp.PointerTypeOf(registry.Command(stem + ending)) != CSharp.PointerTypeOf(command))
                    throw new GeneratorException($"{stem + ending} does not have the same types as {command.Name}.");
            }

            return ending;
        }

        return null;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=66455F
    // Hairs-Human:        PENDING
    private static string StemOf(string command) =>
        Vendors.FirstOrDefault(vendor => command.EndsWith(vendor, StringComparison.Ordinal)) is { } vendor ? command[..^vendor.Length] : command;

    // ---- constants ---------------------------------------------------------------------------------

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=833A0E
    // Hairs-Human:        PENDING
    private string WriteConstants()
    {
        var text = Begin("");
        text.Append("/// <summary>The numbers of OpenGL ES 3.0 and of the extensions that <see cref=\"GlesFunctions\"/> knows, with their names from C.</summary>\n");
        text.Append("public static class GlesConstants\n{\n");
        var written = new HashSet<string>(StringComparer.Ordinal);
        foreach (string feature in list.Features)
            WriteConstants(text, written, feature, registry.AddedBy(feature, "enum"));
        foreach (string extension in list.Groups.SelectMany(group => group.ConstantsOf).Distinct())
            WriteConstants(text, written, extension, registry.BroughtBy(extension, "gl", "enum").DefaultIfEmpty().First() is null
                ? registry.BroughtBy(extension, "gles2", "enum")
                : registry.BroughtBy(extension, "gl", "enum"));
        WriteConstants(text, written, "Others", list.Constants.Keys);
        return text.Append("}\n").ToString();
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=A2D2C0
    // Hairs-Human:        PENDING
    private void WriteConstants(StringBuilder text, HashSet<string> written, string title, IEnumerable<string> names)
    {
        Constant[] constants = [.. names.Where(written.Add).Select(registry.Constant)];
        if (constants.Length == 0)
            return;
        text.Append($"{(written.Count > constants.Length ? "\n" : "")}    // {title}\n");
        foreach (Constant constant in constants)
            text.Append($"    public const {(constant.IsLong ? "ulong" : "uint")} {constant.Name} = {constant.Value};\n");
    }

    // ---- both --------------------------------------------------------------------------------------

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=3EC966
    // Hairs-Human:        PENDING
    private StringBuilder Begin(string usings) => new StringBuilder()
        .Append("// SPDX-FileCopyrightText: 2013-2026 The Khronos Group Inc.\n")
        .Append("// SPDX-FileCopyrightText: 2026 Broiler Platform contributors\n")
        .Append("// SPDX-License-Identifier: Apache-2.0\n//\n")
        .Append("// <auto-generated>\n")
        .Append("// Broiler.Native.OpenGLES.Generator wrote this from commands.json and from the Khronos registry:\n")
        .Append($"// {list.Source}\n")
        .Append("// Change the list or the generator and run it again. docs/developer-guide.md says how.\n")
        .Append("// </auto-generated>\n\n#nullable enable\n\n")
        .Append(usings)
        .Append("namespace Broiler.Native.OpenGLES;\n\n");
}
