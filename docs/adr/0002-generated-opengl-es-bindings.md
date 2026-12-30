# 0002: OpenGL ES bindings are generated, and one table serves every platform

Status: Proposed. Merging it accepts it, together with the way in which the generated files are reviewed.

WebGL in Broiler.Graphics needs all 246 commands of OpenGL ES 3.0. The Linux package binds
22 of them and the Android package 23, each with its own copy of the declarations.

## Decision

`Broiler.Native.OpenGLES` is a new package for Linux, Android and Windows. It contains:

- **A function table that is generated.** `Broiler.Native.OpenGLES.Generator` reads the registry that
  Khronos publishes (`gl.xml`) and our own list, `commands.json`, and writes
  `Generated/GlesFunctions.g.cs` and `Generated/GlesConstants.g.cs`. Both are checked in, so a build
  needs neither the generator nor the network.
- **EGL by hand**, for contexts without a window, fences and shared pictures.
- **Loading of the driver**, by name on Linux and Android, or from a folder that the application names.

WGL, its counterpart on Windows, is in `Broiler.Native.Windows`, because it needs that package's window
functions. `GlesFunctions` takes the lookup as a delegate, so neither package refers to the other.

One table serves contexts of OpenGL ES and of desktop OpenGL. Desktop OpenGL has all 246 commands from
version 4.3 on; the generator checks that against the registry.

### The list says why

`commands.json` names the versions and the groups of extensions, each group with the reason why it is
there. It also says what a pointer means where the registry does not. The generator refuses a pointer
that neither of the two describes, so a new command cannot come in with an unsafe signature.

The registry is pinned by revision and SHA-256. `eng/fetch-gl-registry.mjs` downloads it and refuses
anything else.

### No pointer in a signature

| In C | In C# |
| --- | --- |
| A pointer and its count | A span. The count is gone, because the span knows it |
| A pointer to one number that the driver writes | `out` |
| A state of up to 16 values, written without asking how much room there is | A span of any length. The driver writes into a buffer that is always large enough |
| A string | `string`, handed on as UTF-8 |
| Pixels, or an offset into a bound buffer | Two methods, such as `TexImage2D` and `TexImage2DFromBuffer` |
| Pixels whose size depends on the driver's state | A span marked with `[UncheckedLength]` |

Seven commands do not fit any of this. `GlesFunctions.Special.cs` has them, and `commands.json` says why.

Samples of the output:

```csharp
public void BindBuffer(uint target, uint buffer) => _glBindBuffer(target, buffer);

public void Uniform2fv(int location, ReadOnlySpan<float> value)
{
    Guard.Whole(value.Length, 2, nameof(value));
    fixed (float* pValue = value)
        _glUniform2fv(location, value.Length / 2, pValue);
}

public void GetTexParameteriv(uint target, uint pname, Span<int> @params)
{
    Span<int> room = @params.Length >= LargestState ? @params : stackalloc int[LargestState];
    @params.CopyTo(room);
    fixed (int* pParams = room)
        _glGetTexParameteriv(target, pname, pParams);
    room[..@params.Length].CopyTo(@params);
}
```

### An address proves nothing

Some libraries answer with an address for any name at all. So the version and the extensions of the
context decide what it has. A missing core command is an error, and one error names all of them. A
missing group of extensions is a flag, such as `HasRobustness`.

### What a person reviews

The generator, its input and the samples above are the unit of review, not the 268 methods that come
out. `hairs.config.json` excludes `Generated/` for that reason and covers the generator instead.
`eng/check-gl-bindings.mjs` reads the registry a second time, in another language and without any code
of the generator, and compares every type, every argument, every guard and every number. CI runs both.

## Consequences

- The generated files are never edited. Whoever wants a command adds it to the list with a reason.
- `LinuxOpenGlFunctions` and `AndroidGlesNative` stay until the presenters of Broiler.Graphics have
  moved to this package.
- The bindings do not check what depends on the driver's state. The caller has to know how many bytes a
  picture needs and which buffer is bound. In WebGL, the core of Broiler.Graphics does.
- `Broiler.Native` gets its first source that comes from a third party, under the same licence. See
  [THIRD_PARTY_NOTICES.md](../../THIRD_PARTY_NOTICES.md).

## Alternatives

- **Writing the declarations by hand** would mean several copies of them, and nobody could tell a wrong
  one from a right one by looking.
- **A binding from NuGet**, such as Silk.NET or OpenTK, would be the first dependency on a third party
  here, and it would bring far more than is needed.
- **Delegates instead of function pointers** took 14.7 ns per call instead of 3.1.
