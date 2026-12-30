// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   17
// Annotated:        17/17
// Exempt:           10
// Human-reviewed:   0/17
// IP risk:          Low
// Security risk:    High
// Criteria:         13/13
// Resource impact:  2/10 max
// Unverified:       17
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Broiler.Native.OpenGLES.Generator;

/// <summary>
/// Turns one command into a C# method without pointers. A count that belongs to a pointer goes away,
/// because a span knows its own length. A pointer to one number that the driver writes becomes
/// <c>out</c>. Everything else needs a rule from the list.
/// </summary>
// Hairs-AI:           Origin=AI; Spec=ADR-0002; IP=Low; Security=High; Resources=2; CS=8; CL=3; Fingerprint=EF1223
// Hairs-Falsified-If: a method that it writes hands over the address of a span whose length the driver neither learns nor may take for granted, without a mark
// Hairs-Human:        PENDING
internal sealed class MethodWriter
{
    private readonly CommandList _list;
    private readonly Command _command;
    private readonly string? _group;

    /// <summary>For each count, the spans that it belongs to, and how many elements one of the counted things has.</summary>
    private readonly Dictionary<string, List<(string Span, int Elements)>> _counted = new(StringComparer.Ordinal);

    private readonly List<string> _declared = [];
    private readonly List<string> _documented = [];
    private readonly List<string> _before = [];
    private readonly List<string> _pinned = [];
    private readonly List<string> _passed = [];
    private readonly List<string> _after = [];

    /// <param name="group">The property that says whether the driver has the command. Null if every driver has it.</param>
    /// <param name="fromBuffer">Pixels come from a buffer that is bound, and not from memory.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=2; Fingerprint=B64894
    // Hairs-Falsified-If: the arguments of the written call are in another order than the parameters of the command
    // Hairs-Human:        PENDING
    private MethodWriter(CommandList list, Command command, string? group, bool fromBuffer)
    {
        _list = list;
        _command = command;
        _group = group;
        foreach (Parameter parameter in command.Parameters.Where(parameter => parameter.IsPointer))
        {
            if (CountOf(parameter) is (string count, int elements) && !(fromBuffer && IsPixels(parameter)))
            {
                if (!_counted.TryGetValue(count, out List<(string, int)>? spans))
                    _counted.Add(count, spans = []);
                spans.Add((CSharp.NameOf(parameter.Name), elements));
            }
        }

        foreach (Parameter parameter in command.Parameters)
        {
            if (parameter.IsPointer)
                AddPointer(parameter, fromBuffer);
            else if (_counted.TryGetValue(parameter.Name, out List<(string, int)>? spans))
                AddCount(parameter, spans);
            else
                AddNumber(parameter);
        }
    }

    /// <summary>The lines of all methods for a command. There are two if it takes pixels.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=792B57
    // Hairs-Human:        PENDING
    public static IEnumerable<string> Write(CommandList list, Command command, string? group)
    {
        IEnumerable<string> lines = new MethodWriter(list, command, group, fromBuffer: false).Lines(command.Name[2..]);
        bool hasPixels = command.Parameters.Any(parameter => list.RuleFor(command, parameter, out _) == PointerRule.Pixels);
        return hasPixels
            ? lines.Append("").Concat(new MethodWriter(list, command, group, fromBuffer: true).Lines(command.Name[2..] + "FromBuffer"))
            : lines;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=2; Fingerprint=3D5EFB
    // Hairs-Falsified-If: the call to the driver is written before one of the guards, or outside of the block in which its pointers are fixed
    // Hairs-Human:        PENDING
    private IEnumerable<string> Lines(string name)
    {
        yield return $"/// <summary><c>{_command.Prototype.Replace("&", "&amp;", StringComparison.Ordinal)}</c></summary>";
        foreach (string line in _documented)
            yield return line;

        string returned = CSharp.ReturnTypeOf(_command);
        string call = CSharp.ReturnedFrom(_command, $"_{_command.Name}({string.Join(", ", _passed)})");
        string head = $"public {returned} {name}({string.Join(", ", _declared)})";
        if (_group is null && _before.Count + _pinned.Count + _after.Count == 0)
        {
            yield return $"{head} => {call};";
            yield break;
        }

        yield return head;
        yield return "{";
        if (_group is not null)
            yield return $"    Guard.Has({_group}, nameof({_group}));";
        foreach (string line in _before)
            yield return "    " + line;
        foreach (string line in _pinned)
            yield return $"    fixed ({line})";
        yield return $"{(_pinned.Count > 0 ? "        " : "    ")}{(returned == "void" ? "" : "return ")}{call};";
        foreach (string line in _after)
            yield return "    " + line;
        yield return "}";
    }

    // ---- one parameter -----------------------------------------------------------------------------

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=E2C8E0
    // Hairs-Human:        PENDING
    private void AddNumber(Parameter parameter)
    {
        string name = CSharp.NameOf(parameter.Name);
        _declared.Add($"{CSharp.TypeOf(parameter.Type)} {name}");
        _passed.Add(parameter.Type == "GLboolean" ? $"ToByte({name})" : name);
    }

    /// <summary>A count that spans know. If there are several of them, they have to agree.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=2; Fingerprint=97237E
    // Hairs-Falsified-If: the written count can be greater than what one of its spans holds
    // Hairs-Human:        PENDING
    private void AddCount(Parameter parameter, List<(string Span, int Elements)> spans)
    {
        (string first, int elements) = spans[0];
        if (elements > 1)
            _before.Add($"Guard.Whole({first}.Length, {elements}, nameof({first}));");
        foreach ((string other, int otherElements) in spans.Skip(1))
        {
            if (otherElements != elements)
                throw new GeneratorException($"{_command.Name}: {first} and {other} count differently.");
            _before.Add($"Guard.Same({first}.Length, {other}.Length, nameof({other}));");
        }

        string count = elements > 1 ? $"{first}.Length / {elements}" : $"{first}.Length";
        _passed.Add(CSharp.TypeOf(parameter.Type) == "uint" ? $"(uint){count}" : count);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=2; Fingerprint=591540
    // Hairs-Falsified-If: a pointer is written in another way than its rule in commands.json asks for
    // Hairs-Human:        PENDING
    private void AddPointer(Parameter parameter, bool fromBuffer)
    {
        switch (_list.RuleFor(_command, parameter, out string target))
        {
            case PointerRule.Text:
                AddText(parameter);
                break;
            case PointerRule.State:
                AddState(parameter);
                break;
            case PointerRule.Values:
                AddValues(parameter);
                break;
            case PointerRule.Offset:
                AddOffset(target);
                break;
            case PointerRule.Pixels when fromBuffer:
                AddOffset("GL_PIXEL_UNPACK_BUFFER");
                break;
            case PointerRule.Pixels:
                AddPixels(parameter);
                break;
            case PointerRule.Address:
                _declared.Add($"nint {CSharp.NameOf(parameter.Name)}");
                _passed.Add($"(void*){CSharp.NameOf(parameter.Name)}");
                break;
            default:
                AddDescribed(parameter);
                break;
        }
    }

    /// <summary>A pointer whose length the registry, or the list, says.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=2; Fingerprint=C317FF
    // Hairs-Falsified-If: a pointer that neither the registry nor commands.json describes gets a method instead of stopping the generator
    // Hairs-Human:        PENDING
    private void AddDescribed(Parameter parameter)
    {
        string name = CSharp.NameOf(parameter.Name);
        if (CountOf(parameter) is not null)
        {
            AddSpan(parameter, name);
        }
        else if (int.TryParse(_list.LengthFor(_command, parameter), NumberStyles.None, CultureInfo.InvariantCulture, out int length))
        {
            if (length == 1 && !CSharp.IsReadOnly(parameter.Type))
            {
                string type = parameter.Type == "void **" ? "nint" : CSharp.ElementOf(parameter.Type);
                _declared.Add($"out {type} {name}");
                _before.Add($"{name} = 0;");
                _pinned.Add($"{type}* {CSharp.PointerName(parameter.Name)} = &{name}");
                _passed.Add((parameter.Type == "void **" ? "(void**)" : "") + CSharp.PointerName(parameter.Name));
                return;
            }

            AddSpan(parameter, name);
            _before.Add($"Guard.AtLeast({name}.Length, {length}, nameof({name}));");
        }
        else
        {
            throw new GeneratorException($"{_command.Name}.{parameter.Name}: the registry says '{parameter.Length}', and commands.json has no rule for it.");
        }
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=2543B0
    // Hairs-Falsified-If: a pointer that the driver writes through becomes a ReadOnlySpan
    // Hairs-Human:        PENDING
    private void AddSpan(Parameter parameter, string name, string attribute = "")
    {
        string element = CSharp.ElementOf(parameter.Type);
        _declared.Add($"{attribute}{(CSharp.IsReadOnly(parameter.Type) ? "ReadOnlySpan" : "Span")}<{element}> {name}");
        _pinned.Add($"{element}* {CSharp.PointerName(parameter.Name)} = {name}");
        _passed.Add(CSharp.PointerName(parameter.Name));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=383A52
    // Hairs-Falsified-If: the written code hands over a text that did not go through NativeText
    // Hairs-Human:        PENDING
    private void AddText(Parameter parameter)
    {
        string name = CSharp.NameOf(parameter.Name);
        _declared.Add($"string {name}");
        _pinned.Add($"byte* {CSharp.PointerName(parameter.Name)} = NativeText.Encode({name}, stackalloc byte[NativeText.ShortLength])");
        _passed.Add(CSharp.PointerName(parameter.Name));
    }

    /// <summary>
    /// The driver writes a state and does not ask how much room there is. So it gets enough for any state,
    /// and what fits is copied. If it writes nothing, because of an error, the caller's values stay.
    /// </summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=2; Fingerprint=EDAF3F
    // Hairs-Falsified-If: the written code hands over a buffer with fewer than 16 places
    // Hairs-Human:        PENDING
    private void AddState(Parameter parameter)
    {
        string name = CSharp.NameOf(parameter.Name);
        string element = CSharp.ElementOf(parameter.Type);
        _declared.Add($"Span<{element}> {name}");
        if (_list.MayBeList(_command, parameter))
            _before.Add($"RequireRoomForList(pname, {name}.Length);");
        _before.Add($"Span<{element}> room = {name}.Length >= LargestState ? {name} : stackalloc {element}[LargestState];");
        _before.Add($"{name}.CopyTo(room);");
        _pinned.Add($"{element}* {CSharp.PointerName(parameter.Name)} = room");
        _passed.Add(CSharp.PointerName(parameter.Name));
        _after.Add($"room[..{name}.Length].CopyTo({name});");
    }

    /// <summary>The driver reads one value or up to four. It always gets four, with zeros for those that are missing.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=2; Fingerprint=F3A3C3
    // Hairs-Falsified-If: the written code hands over a buffer with fewer than four values
    // Hairs-Human:        PENDING
    private void AddValues(Parameter parameter)
    {
        string name = CSharp.NameOf(parameter.Name);
        string element = CSharp.ElementOf(parameter.Type);
        _declared.Add($"ReadOnlySpan<{element}> {name}");
        _before.Add($"Guard.AtLeast({name}.Length, 1, nameof({name}));");
        _before.Add($"Span<{element}> room = stackalloc {element}[4];");
        _before.Add($"{name}[..Math.Min({name}.Length, 4)].CopyTo(room);");
        _pinned.Add($"{element}* {CSharp.PointerName(parameter.Name)} = room");
        _passed.Add(CSharp.PointerName(parameter.Name));
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=229579
    // Hairs-Falsified-If: the written documentation does not say that the driver takes the offset for an address if no buffer is bound
    // Hairs-Human:        PENDING
    private void AddOffset(string target)
    {
        _declared.Add("nint offset");
        Document("offset", $"An offset into the buffer that is bound to {target}. If there is none, the driver takes it for an address.");
        _passed.Add("(void*)offset");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=2; Fingerprint=22FB4A
    // Hairs-Falsified-If: a span of pixels whose length the driver does not learn is written without the mark of UncheckedLength
    // Hairs-Human:        PENDING
    private void AddPixels(Parameter parameter)
    {
        string name = CSharp.NameOf(parameter.Name);
        if (CountOf(parameter) is not null)
        {
            AddSpan(parameter, name);
            return;
        }

        AddSpan(parameter, name, "[UncheckedLength] ");
        Document(name, "As many bytes as the driver reads for this size, format and type with the GL_UNPACK settings of the context. It would read on beyond the end of a shorter span. Empty for no pixels at all. No buffer may be bound to GL_PIXEL_UNPACK_BUFFER.");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=A18FB8
    // Hairs-Human:        PENDING
    private void Document(string parameter, string text) => _documented.Add($"/// <param name=\"{parameter.TrimStart('@')}\">{text}</param>");

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=440DBC
    // Hairs-Human:        PENDING
    private bool IsPixels(Parameter parameter) => _list.RuleFor(_command, parameter, out _) == PointerRule.Pixels;

    /// <summary>The count that a pointer's length is, such as <c>count*4</c>, if it is one of the parameters.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=2; Fingerprint=AC4F4A
    // Hairs-Falsified-If: for a length such as count*4 it names another parameter than count, or a smaller number than 4
    // Hairs-Human:        PENDING
    private (string Count, int Elements)? CountOf(Parameter parameter)
    {
        if (_list.RuleFor(_command, parameter, out _) is not (PointerRule.None or PointerRule.Pixels) || _list.LengthFor(_command, parameter) is not { } length)
            return null;
        string[] factors = length.Split('*');
        return _command.Parameters.Any(other => other.Name == factors[0])
            ? (factors[0], factors.Length > 1 ? int.Parse(factors[1], CultureInfo.InvariantCulture) : 1)
            : null;
    }
}
