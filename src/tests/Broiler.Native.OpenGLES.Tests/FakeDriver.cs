using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Broiler.Native.OpenGLES.Tests;

/// <summary>
/// A driver made of delegates. It has every command, but only a few of them do anything, and it says what
/// it is told to say about itself.
/// </summary>
internal sealed class FakeDriver
{
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    public delegate void GetValues(uint name, nint values);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    public delegate void GetTextureValues(uint target, uint name, nint values);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    public delegate void Read(int x, int y, int width, int height, uint format, uint type, nint pixels);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    public delegate void ReadWithLength(int x, int y, int width, int height, uint format, uint type, int length, nint pixels);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    public delegate void SetUniform(int location, int count, nint values);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate nint GetText(uint name);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate nint GetIndexedText(uint name, uint index);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void Nothing();

    private readonly Dictionary<string, nint> _commands = new(StringComparer.Ordinal);
    private readonly List<Delegate> _alive = [];
    private readonly nint _nothing;

    /// <summary>A table does not know its driver, so somebody else has to keep the delegates alive.</summary>
    private static readonly List<FakeDriver> s_alive = [];

    /// <param name="version">Null as long as no context is current.</param>
    public FakeDriver(string? version, string vendor, string renderer, params string[] extensions)
    {
        _nothing = AddressOf<Nothing>(() => { });

        // The texts are never freed. A driver does not free them either.
        nint versionText = Marshal.StringToCoTaskMemUTF8(version);
        nint vendorText = Marshal.StringToCoTaskMemUTF8(vendor);
        nint rendererText = Marshal.StringToCoTaskMemUTF8(renderer);
        nint[] extensionTexts = Array.ConvertAll(extensions, Marshal.StringToCoTaskMemUTF8);
        Set<GetText>("glGetString", name => name switch
        {
            GlesConstants.GL_VERSION => versionText,
            GlesConstants.GL_VENDOR => vendorText,
            GlesConstants.GL_RENDERER => rendererText,
            _ => 0,
        });
        Set<GetIndexedText>("glGetStringi", (name, index) => name == GlesConstants.GL_EXTENSIONS ? extensionTexts[index] : 0);
        Set<GetValues>("glGetIntegerv", (name, values) =>
        {
            if (name == GlesConstants.GL_NUM_EXTENSIONS)
                Marshal.WriteInt32(values, extensionTexts.Length);
        });
    }

    /// <summary>Commands that this driver does not have.</summary>
    public HashSet<string> Missing { get; } = new(StringComparer.Ordinal);

    /// <summary>The names that were looked for.</summary>
    public HashSet<string> Asked { get; } = new(StringComparer.Ordinal);

    /// <summary>Says what a command does.</summary>
    public FakeDriver Set<T>(string name, T action)
        where T : Delegate
    {
        _commands[name] = AddressOf(action);
        return this;
    }

    public nint Find(string name)
    {
        Asked.Add(name);
        return Missing.Contains(name) ? 0 : _commands.GetValueOrDefault(name, _nothing);
    }

    public GlesFunctions Load()
    {
        GlesFunctions gl = GlesFunctions.LoadCurrentContext(Find);
        s_alive.Add(this);
        return gl;
    }

    private nint AddressOf<T>(T action)
        where T : Delegate
    {
        _alive.Add(action);
        return Marshal.GetFunctionPointerForDelegate(action);
    }
}
