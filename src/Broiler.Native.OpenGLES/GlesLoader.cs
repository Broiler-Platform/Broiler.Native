// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   13
// Annotated:        13/13
// Exempt:           12
// Human-reviewed:   0/13
// IP risk:          Low
// Security risk:    Critical
// Criteria:         10/10
// Resource impact:  2/10 max
// Unverified:       13
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Broiler.Native.OpenGLES;

/// <summary>
/// Finds the commands of the context that is current. That a lookup finds a command says little: some
/// libraries answer with an address for any name. So the version and the extensions of the context decide
/// what it has.
/// </summary>
// Hairs-AI:           Origin=AI; Spec=ADR-0002; IP=Low; Security=High; Resources=2; CS=8; CL=2; Fingerprint=46B4C7
// Hairs-Falsified-If: a command counts as present only because the lookup gave an address for it, although neither the version nor an extension of the context brings it
// Hairs-Human:        PENDING
internal sealed unsafe class GlesLoader
{
    private readonly Func<string, nint> _getProcAddress;
    private readonly List<string> _missing = [];
    private readonly string _description;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=2; CS=8; CL=2; Fingerprint=634E5A
    // Hairs-Falsified-If: it calls through an address of zero, or through a signature other than that of glGetString, glGetIntegerv or glGetStringi in GLES3/gl3.h
    // Hairs-Human:        PENDING
    public GlesLoader(Func<string, nint> getProcAddress)
    {
        _getProcAddress = getProcAddress;
        var getString = (delegate* unmanaged<uint, byte*>)getProcAddress("glGetString");
        if (getString is null)
            throw new GlesException("The lookup does not find glGetString, so it is not the one of an OpenGL driver.");
        string version = Marshal.PtrToStringUTF8((nint)getString(GlesConstants.GL_VERSION))
            ?? throw new GlesException("No OpenGL context is current on this thread.");

        IsDesktop = !version.StartsWith("OpenGL ES", StringComparison.Ordinal);
        Version = ParseVersion(version);
        _description = $"\"{version}\" from \"{Marshal.PtrToStringUTF8((nint)getString(GlesConstants.GL_VENDOR))}\", \"{Marshal.PtrToStringUTF8((nint)getString(GlesConstants.GL_RENDERER))}\"";
        Extensions = Version.Major >= 3 ? ReadExtensions() : new HashSet<string>();
    }

    /// <summary>The context is one of desktop OpenGL, not of OpenGL ES.</summary>
    public bool IsDesktop { get; }

    public Version Version { get; }

    public IReadOnlySet<string> Extensions { get; }

    /// <summary>Refuses a context that is too old. The versions are numbers such as 43 for 4.3.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=CA8DC3
    // Hairs-Falsified-If: it returns for the OpenGL 1.1 of Windows, or for OpenGL ES 2.0
    // Hairs-Human:        PENDING
    public void RequireVersion(int es, int desktop)
    {
        if (IsAtLeast(es, desktop))
            return;
        string hint = IsDesktop && Version.Major == 1 ? " This is all that Windows has without the driver of the graphics card." : "";
        throw new GlesException($"OpenGL ES {es / 10}.{es % 10} is needed, or desktop OpenGL {desktop / 10}.{desktop % 10}. This context is {_description}.{hint}");
    }

    /// <summary>A command that every driver has to have. <see cref="RequireAll"/> reports what is missing.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=54A8DD
    // Hairs-Falsified-If: a name without an address is not remembered, so that RequireAll lets the table pass
    // Hairs-Human:        PENDING
    public nint Find(string name)
    {
        nint address = _getProcAddress(name);
        if (address == 0)
            _missing.Add(name);
        return address;
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=10; CL=1; Fingerprint=13CF42
    // Hairs-Falsified-If: it returns although a name was remembered as missing
    // Hairs-Human:        PENDING
    public void RequireAll()
    {
        if (_missing.Count > 0)
            throw new GlesException($"The driver lacks {_missing.Count} commands: {string.Join(", ", _missing)}. This context is {_description}.");
    }

    /// <summary>Commands that a driver may lack: all of them, or a zero for each.</summary>
    /// <param name="stems">Their names without what an extension puts at the end, such as KHR.</param>
    /// <param name="providers">What can bring them. The first that the context has is taken.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Critical; Resources=1; CS=8; CL=2; Fingerprint=96C4EE
    // Hairs-Falsified-If: the answer has addresses for some of the names and zeros for others
    // Hairs-Human:        PENDING
    public nint[] FindGroup(string[] stems, params ReadOnlySpan<GlesProvider> providers)
    {
        foreach (GlesProvider provider in providers)
        {
            if (provider.EndingFor(this) is not { } ending)
                continue;
            nint[] found = [.. stems.Select(stem => _getProcAddress(stem + ending))];
            if (!found.Contains(0))
                return found;
        }

        return new nint[stems.Length];
    }

    /// <summary>Whether the context has a version. A zero stands for one that does not exist.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=35994C
    // Hairs-Falsified-If: it says yes to a needed version of zero, which stands for one that does not exist
    // Hairs-Human:        PENDING
    public bool IsAtLeast(int es, int desktop)
    {
        int needed = IsDesktop ? desktop : es;
        return needed > 0 && Version >= new Version(needed / 10, needed % 10);
    }

    /// <summary>Reads texts such as <c>OpenGL ES 3.2 Mesa 25.2.8</c> and <c>4.6.0 NVIDIA 580.65</c>.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=9; CL=1; Fingerprint=C9AE47
    // Hairs-Falsified-If: it reads anything but 3.2 from "OpenGL ES 3.2 Mesa 25.2.8" or anything but 4.6 from "4.6.0 NVIDIA 580.65"
    // Hairs-Human:        PENDING
    private static Version ParseVersion(string text)
    {
        ReadOnlySpan<char> number = text.AsSpan(Math.Max(text.AsSpan().IndexOfAnyInRange('0', '9'), 0));
        int end = number.IndexOfAnyExcept("0123456789.");
        string[] parts = number[..(end < 0 ? number.Length : end)].ToString().Split('.');
        return parts.Length >= 2 && int.TryParse(parts[0], out int major) && int.TryParse(parts[1], out int minor)
            ? new Version(major, minor)
            : throw new GlesException($"The driver's version cannot be read: \"{text}\".");
    }

    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=968DFF
    // Hairs-Falsified-If: it asks glGetStringi for an index that is not smaller than GL_NUM_EXTENSIONS
    // Hairs-Human:        PENDING
    private HashSet<string> ReadExtensions()
    {
        var getIntegerv = (delegate* unmanaged<uint, int*, void>)_getProcAddress("glGetIntegerv");
        var getStringi = (delegate* unmanaged<uint, uint, byte*>)_getProcAddress("glGetStringi");
        var extensions = new HashSet<string>(StringComparer.Ordinal);
        if (getIntegerv is null || getStringi is null)
            return extensions;
        int count = 0;
        getIntegerv(GlesConstants.GL_NUM_EXTENSIONS, &count);
        for (uint i = 0; i < count; i++)
        {
            if (Marshal.PtrToStringUTF8((nint)getStringi(GlesConstants.GL_EXTENSIONS, i)) is { } name)
                extensions.Add(name);
        }

        return extensions;
    }
}

/// <summary>What can bring a group of commands: a version of OpenGL, or an extension.</summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=2; Fingerprint=3999D9
// Hairs-Human:        PENDING
internal readonly struct GlesProvider
{
    private readonly int _esVersion;
    private readonly int _desktopVersion;
    private readonly string? _extension;
    private readonly string? _esEnding;
    private readonly string? _desktopEnding;

    private GlesProvider(int esVersion, int desktopVersion, string? extension, string? esEnding, string? desktopEnding)
    {
        _esVersion = esVersion;
        _desktopVersion = desktopVersion;
        _extension = extension;
        _esEnding = esEnding;
        _desktopEnding = desktopEnding;
    }

    /// <summary>The first versions that have the commands, such as 32 for 3.2. Zero if there is none.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=A80234
    // Hairs-Human:        PENDING
    public static GlesProvider Version(int es, int desktop) => new(es, desktop, null, "", "");

    /// <summary>An extension, and what it puts at the end of a command's name. Null if it is not for that kind of context.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=9; CL=1; Fingerprint=17F593
    // Hairs-Human:        PENDING
    public static GlesProvider Extension(string name, string? es, string? desktop) => new(0, 0, name, es, desktop);

    /// <summary>What the names end with if the context has this. Otherwise null.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=0; CS=8; CL=2; Fingerprint=A876CF
    // Hairs-Falsified-If: a context of OpenGL ES gets the ending for desktop OpenGL, or a version or an extension counts that the context does not have
    // Hairs-Human:        PENDING
    public string? EndingFor(GlesLoader loader) =>
        (_extension is null ? loader.IsAtLeast(_esVersion, _desktopVersion) : loader.Extensions.Contains(_extension))
            ? loader.IsDesktop ? _desktopEnding : _esEnding
            : null;
}
