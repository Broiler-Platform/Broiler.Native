# Broiler.Native

Shared native API bindings for `Broiler.Graphics`, `Broiler.Input`, `Broiler.Media`, and `Broiler.Hosting`.
The component owns native entry points, ABI structures, constants, COM contracts,
function delegates, and library probing. It has no dependency on those consumers.

## Packages

| Package | Target | Description |
| :--- | :--- | :--- |
| [`Broiler.Native`](src/Broiler.Native) | Any (`net10.0`) | Lightweight core with `NativeLibraryProbe` for non-throwing library probing. Zero external dependencies. |
| [`Broiler.Native.Windows`](src/Broiler.Native.Windows) | Windows (`net10.0`) | Win32 windowing, DWM, clipboard, registry, credentials, file dialogs, UI Automation, IMM, performance counters, Raw Input, WGL, DirectX (D2D, DWrite, DXGI, D3D11), WIC, WIA scanning, WASAPI, Media Foundation, printing (`winspool.drv` and `gdi32`), virtual memory, IP Helper, and Hyper-V WHV. |
| [`Broiler.Native.Linux`](src/Broiler.Native.Linux) | Linux (`net10.0`) | libc/evdev input, `poll`, Unix memory (`mmap`/`mprotect`), X11, EGL/OpenGL dynamic loading and driver queries, Vulkan device enumeration, CUPS printing (`libcups.so.2`), and SANE scanning (`libsane.so.1`, probe before use). |
| [`Broiler.Native.Android`](src/Broiler.Native.Android) | Android (`net10.0`) | EGL, OpenGL ES 2.0 / 3.0, `ANativeWindow`, and assembly-scoped dynamic soname resolver. |
| [`Broiler.Native.OpenGLES`](src/Broiler.Native.OpenGLES) | Linux, Android, Windows (`net10.0`) | All 246 commands of OpenGL ES 3.0, generated from the Khronos registry and callable without unsafe code, on contexts of OpenGL ES or of desktop OpenGL 4.3 and later. EGL without a window, with fences and shared pictures. |
| [`Broiler.Native.All`](src/Broiler.Native.All) | Any (`net10.0`) | Convenience meta-package referencing all platform packages for multi-target or cross-platform codebases. |

All projects target `net10.0` and are annotated with `<IsAotCompatible>true</IsAotCompatible>`.
A reference to a platform package does not eagerly load its native libraries; call platform APIs only on a compatible host with the required libraries installed.

---

## Quickstart for Consumers

Install packages via NuGet:

```sh
dotnet add package Broiler.Native.Windows
# or for multi-platform projects:
dotnet add package Broiler.Native.All
```

### Probing Library Availability

```csharp
using Broiler.Native;

if (OperatingSystem.IsWindows() && NativeLibraryProbe.IsAvailable("d2d1.dll"))
{
    // Direct2D is available
}
```

### High-Precision Timing

```csharp
using Broiler.Native.Windows;

PerformanceCounterNative.QueryPerformanceFrequency(out long frequency);
PerformanceCounterNative.QueryPerformanceCounter(out long start);
// ... work ...
PerformanceCounterNative.QueryPerformanceCounter(out long end);
double elapsedSeconds = (double)(end - start) / frequency;
```

For complete consumer documentation, platform requirements, and detailed subsystem examples, see the [End-User and Consumer Guide](docs/consumer-guide.md).

---

## Developer Quickstart

Requires the .NET 10 SDK, Node.js 24, and PowerShell 7 (or Windows PowerShell).

```sh
# Build solution
dotnet build Broiler.Native.slnx -c Release

# Run the test suites
bash ./eng/run-tests.sh Release

# Test version resolution engine
node --test eng/resolve-preview-version.test.mjs

# Validate review annotations, fingerprints and generated reports
dotnet tool restore --configfile NuGet.config
dotnet tool run hairs -- assurance check --root .

# Pack and verify shipping packages locally
pwsh -File eng/pack.ps1 -Configuration Release

# Verify consumer restoration against NuGet.org
pwsh -File eng/verify-feed.ps1 -Packages artifacts
```

For guidelines on authoring bindings, COM interfaces under NativeAOT, struct layout verification, and release workflows, see the [Developer and Contributor Guide](docs/developer-guide.md).

---

## Documentation Index

- [End-User and Consumer Guide](docs/consumer-guide.md): Package selection, host prerequisites, probing patterns, subsystem guides, and code examples.
- [Developer and Contributor Guide](docs/developer-guide.md): Architecture scope, development setup, building, testing, binding conventions, and packaging.
- [CI, Packages, and Releases](docs/packaging.md): Preview version calculation, feed rules, packaging validation, and NuGet.org release workflow.
- [Architecture Decision Record: 0001 Native API Ownership](docs/adr/0001-native-api-ownership.md): Decision context and rationale for native API extraction.
- [Architecture Decision Record: 0002 Generated OpenGL ES Bindings](docs/adr/0002-generated-opengl-es-bindings.md): Why these bindings are generated, and how they are reviewed.
- [Native API Extraction Inventory](docs/native-api-inventory.md): Mapping of extracted types from legacy sibling components.
- [Roadmap](docs/roadmap.md): Current implementation status and milestones.

---

## License

Licensed under [Apache-2.0](LICENSE). `Broiler.Native.OpenGLES` contains data of the Khronos Group under the same licence; see the [third-party notices](THIRD_PARTY_NOTICES.md).
