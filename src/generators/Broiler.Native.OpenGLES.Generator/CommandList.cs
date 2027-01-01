// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   11
// Annotated:        11/11
// Exempt:           20
// Human-reviewed:   0/11
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  1/10 max
// Unverified:       11
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Broiler.Native.OpenGLES.Generator;

/// <summary>What a pointer means if the registry does not say it.</summary>
internal enum PointerRule
{
    /// <summary>The registry says it.</summary>
    None,

    /// <summary>A string that ends with a zero.</summary>
    Text,

    /// <summary>The driver writes as many values as a state has.</summary>
    State,

    /// <summary>The driver reads one value or up to four.</summary>
    Values,

    /// <summary>An offset into a buffer that is bound.</summary>
    Offset,

    /// <summary>Pixels in memory, or an offset into a buffer that is bound.</summary>
    Pixels,

    /// <summary>Handed on as it is.</summary>
    Address,
}

/// <summary>Commands that belong together and that a driver may lack.</summary>
/// <param name="Extensions">The extensions that bring them, the preferred one first.</param>
/// <param name="ConstantsOf">The extensions whose constants are wanted.</param>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=8; CL=3; Fingerprint=5FC575
// Hairs-Human:        PENDING
internal sealed record Group(string Name, string Reason, IReadOnlyList<string> Commands, IReadOnlyList<string> Extensions, IReadOnlyList<string> ConstantsOf);

/// <summary>What commands.json asks for.</summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=8; CL=3; Fingerprint=920CF4
// Hairs-Human:        PENDING
internal sealed class CommandList
{
    private readonly Dictionary<string, PointerRule> _rules = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _targets = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _lengths = new(StringComparer.Ordinal);
    private readonly HashSet<string> _withLists;
    private readonly HashSet<string> _unused = new(StringComparer.Ordinal);

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=8; CL=3; Fingerprint=78E2B6
    // Hairs-Falsified-If: a parameter gets the rule of another heading than the one under which commands.json lists it
    // Hairs-Human:        PENDING
    public CommandList(Stream file)
    {
        using JsonDocument document = JsonDocument.Parse(file);
        JsonElement root = document.RootElement;
        Source = root.GetProperty("registry").GetProperty("url").GetString()!;
        JsonElement core = root.GetProperty("core");
        Features = Strings(core.GetProperty("features"));
        DesktopVersion = int.Parse(core.GetProperty("desktopVersion").GetString()!.Replace(".", "", StringComparison.Ordinal), System.Globalization.CultureInfo.InvariantCulture);
        Groups = [.. root.GetProperty("groups").EnumerateArray().Select(group => new Group(
            group.GetProperty("name").GetString()!, group.GetProperty("reason").GetString()!, Strings(group.GetProperty("commands")),
            Strings(group.GetProperty("extensions")), Strings(group.GetProperty("constantsOf"))))];
        Constants = Pairs(root.GetProperty("constants"));
        ByHand = Pairs(root.GetProperty("byHand"));
        Hidden = Pairs(root.GetProperty("hidden"));

        JsonElement pointers = root.GetProperty("pointers");
        foreach ((string property, PointerRule rule) in new[]
        {
            ("text", PointerRule.Text), ("state", PointerRule.State), ("values", PointerRule.Values), ("pixels", PointerRule.Pixels), ("address", PointerRule.Address),
        })
        {
            foreach (string parameter in Strings(pointers.GetProperty(property).GetProperty("parameters")))
                AddRule(parameter, rule);
        }

        _withLists = [.. Strings(pointers.GetProperty("state").GetProperty("withLists"))];
        foreach (JsonProperty target in pointers.GetProperty("offset").EnumerateObject().Where(IsNoComment))
        {
            foreach (string parameter in Strings(target.Value))
            {
                AddRule(parameter, PointerRule.Offset);
                _targets.Add(parameter, target.Name);
            }
        }

        foreach ((string parameter, string length) in Pairs(pointers.GetProperty("length")))
        {
            _lengths.Add(parameter, length);
            _unused.Add(parameter);
        }
    }

    /// <summary>Where the registry comes from.</summary>
    public string Source { get; }

    /// <summary>The versions whose commands and constants a driver has to have.</summary>
    public IReadOnlyList<string> Features { get; }

    /// <summary>The version of desktop OpenGL from which on it has all these commands, such as 43.</summary>
    public int DesktopVersion { get; }

    public IReadOnlyList<Group> Groups { get; }

    /// <summary>Single constants, each with its reason.</summary>
    public IReadOnlyDictionary<string, string> Constants { get; }

    /// <summary>Commands whose methods are written by hand, each with its reason.</summary>
    public IReadOnlyDictionary<string, string> ByHand { get; }

    /// <summary>Commands without a method, each with its reason.</summary>
    public IReadOnlyDictionary<string, string> Hidden { get; }

    /// <summary>Rules for parameters that nobody has asked for. That can only be a mistake in the list.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=8; CL=3; Fingerprint=EC7F8A
    // Hairs-Human:        PENDING
    public IEnumerable<string> UnusedRules => _unused.Order(StringComparer.Ordinal);

    /// <summary>What a pointer means.</summary>
    /// <param name="target">For an offset, the target that the buffer is bound to.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=308DC4
    // Hairs-Falsified-If: it answers None for a parameter that commands.json has a rule for
    // Hairs-Human:        PENDING
    public PointerRule RuleFor(Command command, Parameter parameter, out string target)
    {
        string key = $"{command.Name}.{parameter.Name}";
        _unused.Remove(key);
        target = _targets.GetValueOrDefault(key, "");
        return _rules.GetValueOrDefault(key);
    }

    /// <summary>Whether the driver can also write a list that is longer than any other state.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=DF4ABA
    // Hairs-Falsified-If: it answers false for a parameter that commands.json lists under withLists
    // Hairs-Human:        PENDING
    public bool MayBeList(Command command, Parameter parameter) => _withLists.Contains($"{command.Name}.{parameter.Name}");

    /// <summary>The length of what a pointer leads to: the list's own words, or else those of the registry.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=3A0C15
    // Hairs-Falsified-If: the words of the registry win over those of commands.json
    // Hairs-Human:        PENDING
    public string? LengthFor(Command command, Parameter parameter)
    {
        string key = $"{command.Name}.{parameter.Name}";
        _unused.Remove(key);
        return _lengths.GetValueOrDefault(key, parameter.Length!);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=8; CL=3; Fingerprint=76DA9F
    // Hairs-Human:        PENDING
    private void AddRule(string parameter, PointerRule rule)
    {
        if (!_rules.TryAdd(parameter, rule))
            throw new GeneratorException($"commands.json has two rules for {parameter}.");
        _unused.Add(parameter);
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=8; CL=3; Fingerprint=70965C
    // Hairs-Human:        PENDING
    private static string[] Strings(JsonElement list) => [.. list.EnumerateArray().Select(item => item.GetString()!)];

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=8; CL=3; Fingerprint=1F7FC6
    // Hairs-Human:        PENDING
    private static Dictionary<string, string> Pairs(JsonElement element) =>
        element.EnumerateObject().Where(IsNoComment).ToDictionary(property => property.Name, property => property.Value.GetString()!, StringComparer.Ordinal);

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=8; CL=3; Fingerprint=172BBC
    // Hairs-Human:        PENDING
    private static bool IsNoComment(JsonProperty property) => property.Name != "$comment";
}
