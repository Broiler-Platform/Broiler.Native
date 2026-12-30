# Broiler.Native Code Assurance

GENERATED - DO NOT EDIT MANUALLY. Regenerate with
`dotnet tool run hairs -- assurance generate --root .`, which rewrites this file,
`HUMAN_REVIEW.md`, `hairs.manifest.json` and every generated source header from the
product tree.

**Human-reviewed: 130 of 1182 relevant units.** This report records what the
annotations state and no more. A decision recorded here is one person's, bound to one
version of one declaration, and it is not a claim that the code is assured or safe.

## Summary

| Metric | Value |
|---|---:|
| Files scanned | 81 |
| Files not covered | 2 |
| Files carrying an annotation | 81 |
| Code units | 2928 |
| Relevant | 1182 |
| Exempt by predicate | 1746 |
| Annotated | 1182 of 1182 (100%) |
| Human reviewed | 130 of 1182 (11%) |
| Unverified | 1052 |

## Review states

| State | Count |
|---|---:|
| NEW | 0 |
| AI_ASSESSED | 0 |
| HUMAN_PENDING | 1052 |
| HUMAN_APPROVED_PENDING_FINGERPRINT | 0 |
| VERIFIED | 130 |
| STALE | 0 |
| EXEMPT | 1746 |

## IP risk

| Value | Units |
|---|---:|
| None | 60 |
| Low | 1122 |
| Medium | 0 |
| High | 0 |
| Unknown | 0 |
| *not annotated* | 0 |

## Security risk

| Value | Units |
|---|---:|
| None | 3 |
| Low | 294 |
| Medium | 2 |
| High | 605 |
| Critical | 278 |
| *not annotated* | 0 |

## Resource impact

| Metric | Value |
|---|---:|
| Maximum | 8 / 10 |
| Average over annotated units | 1.0 / 10 |
| Units scored | 1182 |

## High-security review areas

- `Broiler.Native.Android.AndroidEglNative` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=Critical, human line MaiRat; Fingerprint=CCDC42
- `Broiler.Native.Android.AndroidEglNative.GetDisplay(IntPtr)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=885D32
- `Broiler.Native.Android.AndroidEglNative.Initialize(IntPtr, out int, out int)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=B5AA7C
- `Broiler.Native.Android.AndroidEglNative.Terminate(IntPtr)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=365B80
- `Broiler.Native.Android.AndroidEglNative.BindApi(int)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=D9992F
- `Broiler.Native.Android.AndroidEglNative.ChooseConfig(IntPtr, int[], IntPtr[], int, out int)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=Critical, human line MaiRat; Fingerprint=314663
- `Broiler.Native.Android.AndroidEglNative.GetConfigAttrib(IntPtr, IntPtr, int, out int)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=D9277A
- `Broiler.Native.Android.AndroidEglNative.CreateContext(IntPtr, IntPtr, IntPtr, int[])` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=Critical, human line MaiRat; Fingerprint=B24254
- `Broiler.Native.Android.AndroidEglNative.DestroyContext(IntPtr, IntPtr)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=4D4D42
- `Broiler.Native.Android.AndroidEglNative.CreatePbufferSurface(IntPtr, IntPtr, int[])` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=Critical, human line MaiRat; Fingerprint=7ACFAF
- `Broiler.Native.Android.AndroidEglNative.CreateWindowSurface(IntPtr, IntPtr, IntPtr, int[]?)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=Critical, human line MaiRat; Fingerprint=DAD63B
- `Broiler.Native.Android.AndroidEglNative.DestroySurface(IntPtr, IntPtr)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=A060B1
- `Broiler.Native.Android.AndroidEglNative.MakeCurrent(IntPtr, IntPtr, IntPtr, IntPtr)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=BA9F32
- `Broiler.Native.Android.AndroidEglNative.SwapBuffers(IntPtr, IntPtr)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=1968CA
- `Broiler.Native.Android.AndroidEglNative.SwapInterval(IntPtr, int)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=2D465B
- `Broiler.Native.Android.AndroidEglNative.QuerySurface(IntPtr, IntPtr, int, out int)` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=6B6DBC
- `Broiler.Native.Android.AndroidEglNative.GetError()` in `src/Broiler.Native.Android/AndroidEglNative.cs` - Security=High, human line MaiRat; Fingerprint=B71C87
- `Broiler.Native.Android.AndroidGlesNative` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=Critical, human line MaiRat; Fingerprint=1454CE
- `Broiler.Native.Android.AndroidGlesNative.GenTextures(int, out uint)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=Critical, human line MaiRat; Fingerprint=AD9690
- `Broiler.Native.Android.AndroidGlesNative.DeleteTextures(int, ref uint)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=Critical, human line MaiRat; Fingerprint=0A6CA2
- `Broiler.Native.Android.AndroidGlesNative.BindTexture(int, uint)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=38241C
- `Broiler.Native.Android.AndroidGlesNative.TexParameteri(int, int, int)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=A34865
- `Broiler.Native.Android.AndroidGlesNative.TexImage2D(int, int, int, int, int, int, int, int, IntPtr)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=Critical, human line MaiRat; Fingerprint=A9CDA8
- `Broiler.Native.Android.AndroidGlesNative.GenFramebuffers(int, out uint)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=Critical, human line MaiRat; Fingerprint=4EFD10
- `Broiler.Native.Android.AndroidGlesNative.DeleteFramebuffers(int, ref uint)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=Critical, human line MaiRat; Fingerprint=9D2CF0
- `Broiler.Native.Android.AndroidGlesNative.BindFramebuffer(int, uint)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=BC9CAF
- `Broiler.Native.Android.AndroidGlesNative.FramebufferTexture2D(int, int, int, uint, int)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=EC63D1
- `Broiler.Native.Android.AndroidGlesNative.CheckFramebufferStatus(int)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=3C9771
- `Broiler.Native.Android.AndroidGlesNative.Viewport(int, int, int, int)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=71E586
- `Broiler.Native.Android.AndroidGlesNative.ClearColor(float, float, float, float)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=D00842
- `Broiler.Native.Android.AndroidGlesNative.Clear(int)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=10E14B
- `Broiler.Native.Android.AndroidGlesNative.ReadPixels(int, int, int, int, int, int, IntPtr)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=Critical, human line MaiRat; Fingerprint=944115
- `Broiler.Native.Android.AndroidGlesNative.BlitFramebuffer(int, int, int, int, int, int, int, int, int, int)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=EFD1E6
- `Broiler.Native.Android.AndroidGlesNative.PixelStorei(int, int)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=Critical, human line MaiRat; Fingerprint=8D640E
- `Broiler.Native.Android.AndroidGlesNative.Enable(int)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=E9E50C
- `Broiler.Native.Android.AndroidGlesNative.Disable(int)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=D5E5DF
- `Broiler.Native.Android.AndroidGlesNative.Scissor(int, int, int, int)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=5190C4
- `Broiler.Native.Android.AndroidGlesNative.Flush()` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=17C3C7
- `Broiler.Native.Android.AndroidGlesNative.Finish()` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=539514
- `Broiler.Native.Android.AndroidGlesNative.GetError()` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=F60C77
- `Broiler.Native.Android.AndroidGlesNative.GetString(uint)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=D8D88A
- `Broiler.Native.Android.AndroidGlesNative.GetStringValue(uint)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=Critical, human line MaiRat; Fingerprint=46DE45
- `Broiler.Native.Android.AndroidGlesNative.ThrowIfError(string)` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=High, human line MaiRat; Fingerprint=A25A60
- `Broiler.Native.Android.AndroidGlesNative.GetDriverInfo()` in `src/Broiler.Native.Android/AndroidGlesNative.cs` - Security=Critical, human line MaiRat; Fingerprint=10652C
- `Broiler.Native.Android.AndroidNativeLibraries` in `src/Broiler.Native.Android/AndroidNativeLibraries.cs` - Security=High, human line MaiRat; Fingerprint=D71B08
- `Broiler.Native.Android.AndroidNativeLibraries.s_gate` in `src/Broiler.Native.Android/AndroidNativeLibraries.cs` - Security=High, human line MaiRat; Fingerprint=E33051
- `Broiler.Native.Android.AndroidNativeLibraries.EnsureRegistered()` in `src/Broiler.Native.Android/AndroidNativeLibraries.cs` - Security=High, human line MaiRat; Fingerprint=AFC9D0
- `Broiler.Native.Android.AndroidNativeLibraries.Resolve(string, Assembly, DllImportSearchPath?)` in `src/Broiler.Native.Android/AndroidNativeLibraries.cs` - Security=High, human line MaiRat; Fingerprint=CE82F0
- `Broiler.Native.Android.AndroidNativeLibraries.TryLoadAny(IReadOnlyList<string>, out string)` in `src/Broiler.Native.Android/AndroidNativeLibraries.cs` - Security=High, human line MaiRat; Fingerprint=C11A03
- `Broiler.Native.Android.AndroidNativeWindowNative` in `src/Broiler.Native.Android/AndroidNativeWindowNative.cs` - Security=Critical, human line MaiRat; Fingerprint=8121EE
- `Broiler.Native.Android.AndroidNativeWindowNative.FromSurface(IntPtr, IntPtr)` in `src/Broiler.Native.Android/AndroidNativeWindowNative.cs` - Security=Critical, human line MaiRat; Fingerprint=F68393
- `Broiler.Native.Android.AndroidNativeWindowNative.Acquire(IntPtr)` in `src/Broiler.Native.Android/AndroidNativeWindowNative.cs` - Security=High, human line MaiRat; Fingerprint=F2F5A1
- `Broiler.Native.Android.AndroidNativeWindowNative.Release(IntPtr)` in `src/Broiler.Native.Android/AndroidNativeWindowNative.cs` - Security=High, human line MaiRat; Fingerprint=8A97DE
- `Broiler.Native.Android.AndroidNativeWindowNative.GetWidth(IntPtr)` in `src/Broiler.Native.Android/AndroidNativeWindowNative.cs` - Security=High, human line MaiRat; Fingerprint=914A39
- `Broiler.Native.Android.AndroidNativeWindowNative.GetHeight(IntPtr)` in `src/Broiler.Native.Android/AndroidNativeWindowNative.cs` - Security=High, human line MaiRat; Fingerprint=ABB058
- `Broiler.Native.Android.AndroidNativeWindowNative.GetFormat(IntPtr)` in `src/Broiler.Native.Android/AndroidNativeWindowNative.cs` - Security=High, human line MaiRat; Fingerprint=16B613
- `Broiler.Native.Android.AndroidNativeWindowNative.SetBuffersGeometry(IntPtr, int, int, int)` in `src/Broiler.Native.Android/AndroidNativeWindowNative.cs` - Security=High, human line MaiRat; Fingerprint=5A7772
- `Broiler.Native.Linux.Input.LinuxNativeMethods` in `src/Broiler.Native.Linux/Input/LinuxNativeMethods.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Input.LinuxNativeMethods.Open(string, int)` in `src/Broiler.Native.Linux/Input/LinuxNativeMethods.cs` - Security=High, human line MaiRat; Fingerprint=B96AC4
- `Broiler.Native.Linux.Input.LinuxNativeMethods.Read(int, byte[], nuint)` in `src/Broiler.Native.Linux/Input/LinuxNativeMethods.cs` - Security=Critical, human line MaiRat; Fingerprint=B87244
- `Broiler.Native.Linux.Input.LinuxNativeMethods.Poll(PollFd[], nuint, int)` in `src/Broiler.Native.Linux/Input/LinuxNativeMethods.cs` - Security=Critical, human line MaiRat; Fingerprint=D0C8DE
- `Broiler.Native.Linux.Input.LinuxNativeMethods.IoctlClockId(int, nuint, ref int)` in `src/Broiler.Native.Linux/Input/LinuxNativeMethods.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Input.LinuxNativeMethods.IoctlAbsInfo(int, nuint, byte[])` in `src/Broiler.Native.Linux/Input/LinuxNativeMethods.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Input.LinuxNativeMethods.TrySetMonotonicClock(int)` in `src/Broiler.Native.Linux/Input/LinuxNativeMethods.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Input.LinuxNativeMethods.TryGetAbsInfo(int, ushort, out int, out int, out int)` in `src/Broiler.Native.Linux/Input/LinuxNativeMethods.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Input.LinuxNativeMethods.EviocgAbs(ushort)` in `src/Broiler.Native.Linux/Input/LinuxNativeMethods.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Input.LinuxNativeMethods.PollFd` in `src/Broiler.Native.Linux/Input/LinuxNativeMethods.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Memory.UnixMemoryNative.Mmap(void*, nuint, int, int, int, nint)` in `src/Broiler.Native.Linux/Memory/UnixMemoryNative.cs` - Security=Critical, human line MaiRat; Fingerprint=34ED90
- `Broiler.Native.Linux.Memory.UnixMemoryNative.Mprotect(void*, nuint, int)` in `src/Broiler.Native.Linux/Memory/UnixMemoryNative.cs` - Security=Critical, human line MaiRat; Fingerprint=B16874
- `Broiler.Native.Linux.Memory.UnixMemoryNative.Munmap(void*, nuint)` in `src/Broiler.Native.Linux/Memory/UnixMemoryNative.cs` - Security=High, human line MaiRat; Fingerprint=C7DB4F
- `Broiler.Native.Linux.OpenGL.LinuxEglNative` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=Critical, human line MaiRat; Fingerprint=9489E2
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.GetDisplay(IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=High, human line MaiRat; Fingerprint=BD56B4
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.Initialize(IntPtr, out int, out int)` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=High, human line MaiRat; Fingerprint=89B711
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.Terminate(IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=High, human line MaiRat; Fingerprint=C32377
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.BindApi(int)` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=High, human line MaiRat; Fingerprint=7F31B4
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.ChooseConfig(IntPtr, int[], IntPtr[], int, out int)` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=Critical, human line MaiRat; Fingerprint=7A0D75
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.CreateContext(IntPtr, IntPtr, IntPtr, int[])` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=Critical, human line MaiRat; Fingerprint=9110AD
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.DestroyContext(IntPtr, IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=High, human line MaiRat; Fingerprint=CEE9B9
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.CreatePbufferSurface(IntPtr, IntPtr, int[])` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=Critical, human line MaiRat; Fingerprint=E5C06E
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.CreateWindowSurface(IntPtr, IntPtr, IntPtr, int[])` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=Critical, human line MaiRat; Fingerprint=26BB95
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.DestroySurface(IntPtr, IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=High, human line MaiRat; Fingerprint=645A11
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.MakeCurrent(IntPtr, IntPtr, IntPtr, IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=High, human line MaiRat; Fingerprint=B3981D
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.SwapBuffers(IntPtr, IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=High, human line MaiRat; Fingerprint=BE06C5
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.GetError()` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=High, human line MaiRat; Fingerprint=7C4EE1
- `Broiler.Native.Linux.OpenGL.LinuxEglNative.GetProcAddress(string)` in `src/Broiler.Native.Linux/OpenGL/LinuxEglNative.cs` - Security=High, human line MaiRat; Fingerprint=774421
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=B1E919
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.LinuxOpenGlFunctions()` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=A9BC99
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.LoadCurrentContext()` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=9FD27C
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GetString(uint)` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=525EF7
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GetDriverInfo()` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=AAF5FB
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.ThrowIfError(string)` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=470A06
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.Load<TDelegate>(string)` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=0A9223
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlGenTexturesProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=A6564B
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlDeleteTexturesProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=987158
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlBindTextureProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=86B3EB
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlTexParameteriProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=72149D
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlTexImage2DProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=53B054
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlGenFramebuffersProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=918023
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlDeleteFramebuffersProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=74B8E4
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlBindFramebufferProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=E22C59
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlFramebufferTexture2DProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=89CAEA
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlCheckFramebufferStatusProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=7B20CF
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlViewportProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=45AE3A
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlClearColorProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=181780
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlClearProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=ED39A6
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlReadPixelsProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=4D8968
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlBlitFramebufferProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=2FE5E1
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlPixelStoreiProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=Critical, human line MaiRat; Fingerprint=C7EF03
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlEnableProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=DE694A
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlDisableProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=524E32
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlScissorProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=EB992B
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlFlushProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=89AA1E
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlGetErrorProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=8ACE41
- `Broiler.Native.Linux.OpenGL.LinuxOpenGlFunctions.GlGetStringProc` in `src/Broiler.Native.Linux/OpenGL/LinuxOpenGlFunctions.cs` - Security=High, human line MaiRat; Fingerprint=C7F9A4
- `Broiler.Native.Linux.OpenGL.LinuxX11Native` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.OpenDisplay(IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=Critical, human line MaiRat; Fingerprint=929967
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.CloseDisplay(IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line MaiRat; Fingerprint=876CC0
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.DefaultScreen(IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line MaiRat; Fingerprint=84D7AA
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.RootWindow(IntPtr, int)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line MaiRat; Fingerprint=0B2C4A
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.BlackPixel(IntPtr, int)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line MaiRat; Fingerprint=224BE2
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.WhitePixel(IntPtr, int)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line MaiRat; Fingerprint=48663B
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.CreateSimpleWindow(IntPtr, IntPtr, int, int, uint, uint, uint, IntPtr, IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line MaiRat; Fingerprint=464005
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.StoreName(IntPtr, IntPtr, string)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line MaiRat; Fingerprint=EEE573
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.SelectInput(IntPtr, IntPtr, long)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.MapWindow(IntPtr, IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.ResizeWindow(IntPtr, IntPtr, uint, uint)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.DestroyWindow(IntPtr, IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.Flush(IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.Pending(IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.NextEvent(IntPtr, out XEvent)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.InternAtom(IntPtr, string, int)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.ChangeProperty(IntPtr, IntPtr, IntPtr, IntPtr, int, int, byte[], int)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.SetWmProtocols(IntPtr, IntPtr, IntPtr[], int)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.SetInputFocus(IntPtr, IntPtr, int, int)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.QueryPointer(IntPtr, IntPtr, out IntPtr, out IntPtr, out int, out int, out int, out int, out uint)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.Sync(IntPtr, int)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.GetInputFocus(IntPtr, out IntPtr, out int)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.SetErrorHandler(IntPtr)` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.OpenGL.LinuxX11Native.XEvent` in `src/Broiler.Native.Linux/OpenGL/LinuxX11Native.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.GetDests(IntPtr, out IntPtr)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.FreeDests(int, IntPtr)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.GetOption(string, int, IntPtr)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.AddOption(string, string, int, ref IntPtr)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.FreeOptions(int, IntPtr)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.CopyDestInfo(IntPtr, IntPtr)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.FreeDestInfo(IntPtr)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.GetDestMediaCount(IntPtr, IntPtr, IntPtr, uint)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.GetDestMediaByIndex(IntPtr, IntPtr, IntPtr, int, uint, out CupsSize)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.GetDestMediaDefault(IntPtr, IntPtr, IntPtr, uint, out CupsSize)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.CheckDestSupported(IntPtr, IntPtr, IntPtr, string, string?)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.PrintFile(IntPtr, string, string, string, int, IntPtr)` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Printing.CupsNative.LastErrorString()` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Printing.CupsDest` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Printing.CupsOption` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Printing.CupsSize` in `src/Broiler.Native.Linux/Printing/CupsNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.Init(out int, IntPtr)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.Exit()` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.GetDevices(out IntPtr, int)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.Open(string, out IntPtr)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.Close(IntPtr)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.GetOptionDescriptor(IntPtr, int)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.ControlOption(IntPtr, int, SaneAction, IntPtr, out int)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.GetParameters(IntPtr, out SaneParameters)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.Start(IntPtr)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.Read(IntPtr, IntPtr, int, out int)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.Cancel(IntPtr)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.SetIoMode(IntPtr, int)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.GetSelectFd(IntPtr, out int)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Scanner.LinuxSaneNative.StrStatus(SaneStatus)` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Scanner.SaneDevice` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Scanner.SaneOptionDescriptor` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Scanner.SaneRange` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Scanner.SaneParameters` in `src/Broiler.Native.Linux/Scanner/LinuxSaneNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.GetSupportedInstanceVersion()` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.ThrowIfFailed(int, string)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.GetPhysicalDeviceInfo(IntPtr)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.EnumerateInstanceVersion(out uint)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.CreateInstance(ref VkInstanceCreateInfo, IntPtr, out IntPtr)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.DestroyInstance(IntPtr, IntPtr)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.EnumeratePhysicalDevices(IntPtr, ref uint, IntPtr[]?)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.GetPhysicalDeviceQueueFamilyProperties(IntPtr, ref uint, VkQueueFamilyProperties[]?)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.GetPhysicalDeviceProperties(IntPtr, IntPtr)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.CreateDevice(IntPtr, ref VkDeviceCreateInfo, IntPtr, out IntPtr)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.DestroyDevice(IntPtr, IntPtr)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.GetDeviceQueue(IntPtr, uint, uint, out IntPtr)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.DeviceWaitIdle(IntPtr)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.VkApplicationInfo` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.VkInstanceCreateInfo` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.VkDeviceQueueCreateInfo` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.VkDeviceCreateInfo` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.VkQueueFamilyProperties` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.VkExtent3D` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Linux.Vulkan.LinuxVulkanNative.ReadUInt32(IntPtr, int)` in `src/Broiler.Native.Linux/Vulkan/LinuxVulkanNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.EglAttributes` in `src/Broiler.Native.OpenGLES/EglAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglAttributes.WithEnd(ReadOnlySpan<int>)` in `src/Broiler.Native.OpenGLES/EglAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglAttributes.WithEnd(ReadOnlySpan<nint>)` in `src/Broiler.Native.OpenGLES/EglAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglAttributes.NarrowWithEnd(ReadOnlySpan<nint>)` in `src/Broiler.Native.OpenGLES/EglAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglAttributes.RequirePairs(int)` in `src/Broiler.Native.OpenGLES/EglAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.EglDisplay(EglFunctions, nint, Version)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.QueryString(int)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.ChooseConfig(ReadOnlySpan<int>, Span<nint>, out int)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.GetConfigAttrib(nint, int, out int)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.CreateContext(nint, nint, ReadOnlySpan<int>)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.DestroyContext(nint)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.MakeCurrent(nint, nint, nint)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.CreatePbufferSurface(nint, ReadOnlySpan<int>)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.DestroySurface(nint)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.CreateSync(uint, ReadOnlySpan<nint>)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.DestroySync(nint)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.ClientWaitSync(nint, int, ulong)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.WaitSync(nint, int)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.CreateImage(nint, uint, nint, ReadOnlySpan<nint>)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.DestroyImage(nint)` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglDisplay.Terminate()` in `src/Broiler.Native.OpenGLES/EglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglFunctions` in `src/Broiler.Native.OpenGLES/EglFunctions.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.EglFunctions.EglFunctions(nint)` in `src/Broiler.Native.OpenGLES/EglFunctions.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.EglFunctions.OpenDisplay(nint)` in `src/Broiler.Native.OpenGLES/EglFunctions.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglFunctions.OpenPlatformDisplay(uint, nint, ReadOnlySpan<nint>)` in `src/Broiler.Native.OpenGLES/EglFunctions.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglFunctions.BindAPI(uint)` in `src/Broiler.Native.OpenGLES/EglFunctions.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglFunctions.ReleaseThread()` in `src/Broiler.Native.OpenGLES/EglFunctions.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.EglFunctions.GetProcAddress(string)` in `src/Broiler.Native.OpenGLES/EglFunctions.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.EglFunctions.Initialize(nint, string)` in `src/Broiler.Native.OpenGLES/EglFunctions.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions` in `src/Broiler.Native.OpenGLES/GlesFunctions.Special.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions.BufferData(uint, nint, uint)` in `src/Broiler.Native.OpenGLES/GlesFunctions.Special.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions.DebugMessageInsert(uint, uint, uint, uint, string)` in `src/Broiler.Native.OpenGLES/GlesFunctions.Special.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions.EGLImageTargetTexStorageEXT(uint, nint)` in `src/Broiler.Native.OpenGLES/GlesFunctions.Special.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions.GetActiveUniformBlockiv(uint, uint, uint, Span<int>)` in `src/Broiler.Native.OpenGLES/GlesFunctions.Special.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions.GetUniformIndices(uint, ReadOnlySpan<string>, Span<uint>)` in `src/Broiler.Native.OpenGLES/GlesFunctions.Special.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions.ReadPixels(int, int, int, int, uint, uint, Span<byte>)` in `src/Broiler.Native.OpenGLES/GlesFunctions.Special.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions.ReadPixelsToBuffer(int, int, int, int, uint, uint, nint)` in `src/Broiler.Native.OpenGLES/GlesFunctions.Special.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions.ShaderSource(uint, string)` in `src/Broiler.Native.OpenGLES/GlesFunctions.Special.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions.TransformFeedbackVaryings(uint, ReadOnlySpan<string>, uint)` in `src/Broiler.Native.OpenGLES/GlesFunctions.Special.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions` in `src/Broiler.Native.OpenGLES/GlesFunctions.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions.LoadCurrentContext(Func<string, nint>)` in `src/Broiler.Native.OpenGLES/GlesFunctions.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesFunctions.RequireRoomForList(uint, int)` in `src/Broiler.Native.OpenGLES/GlesFunctions.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesLibrary` in `src/Broiler.Native.OpenGLES/GlesLibrary.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesLibrary.TryOpenSystem(out GlesLibrary?, out string)` in `src/Broiler.Native.OpenGLES/GlesLibrary.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesLibrary.OpenFrom(string)` in `src/Broiler.Native.OpenGLES/GlesLibrary.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesLibrary.GetProcAddress(string)` in `src/Broiler.Native.OpenGLES/GlesLibrary.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesLoader` in `src/Broiler.Native.OpenGLES/GlesLoader.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesLoader.GlesLoader(Func<string, nint>)` in `src/Broiler.Native.OpenGLES/GlesLoader.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesLoader.RequireVersion(int, int)` in `src/Broiler.Native.OpenGLES/GlesLoader.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesLoader.Find(string)` in `src/Broiler.Native.OpenGLES/GlesLoader.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesLoader.RequireAll()` in `src/Broiler.Native.OpenGLES/GlesLoader.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesLoader.FindGroup(string[], params ReadOnlySpan<GlesProvider>)` in `src/Broiler.Native.OpenGLES/GlesLoader.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.GlesLoader.IsAtLeast(int, int)` in `src/Broiler.Native.OpenGLES/GlesLoader.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesLoader.ParseVersion(string)` in `src/Broiler.Native.OpenGLES/GlesLoader.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesLoader.ReadExtensions()` in `src/Broiler.Native.OpenGLES/GlesLoader.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.GlesProvider.EndingFor(GlesLoader)` in `src/Broiler.Native.OpenGLES/GlesLoader.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Guard` in `src/Broiler.Native.OpenGLES/Guard.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.Guard.Has(bool, string)` in `src/Broiler.Native.OpenGLES/Guard.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.Guard.AtLeast(int, int, string)` in `src/Broiler.Native.OpenGLES/Guard.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.Guard.Same(int, int, string)` in `src/Broiler.Native.OpenGLES/Guard.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.NativeText` in `src/Broiler.Native.OpenGLES/NativeText.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.NativeText.Encode(string, Span<byte>)` in `src/Broiler.Native.OpenGLES/NativeText.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.NativeText.Encode(ReadOnlySpan<string>, out nint[])` in `src/Broiler.Native.OpenGLES/NativeText.cs` - Security=Critical, human line PENDING
- `Broiler.Native.OpenGLES.NativeText.ToAddresses(byte*, nint[])` in `src/Broiler.Native.OpenGLES/NativeText.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.IStream` in `src/Broiler.Native.Windows/ComNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.IStream.Read(IntPtr, uint, out uint)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.IStream.Write(IntPtr, uint, out uint)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.IStream.Seek(long, uint, out ulong)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.IStream.SetSize(ulong)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.IStream.CopyTo(IStream, ulong, out ulong, out ulong)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.IStream.Commit(uint)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.IStream.Revert()` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.IStream.LockRegion(ulong, ulong, uint)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.IStream.UnlockRegion(ulong, ulong, uint)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.IStream.Stat(IntPtr, uint)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.IStream.Clone(out IStream)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.ComNative` in `src/Broiler.Native.Windows/ComNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.ComNative.s_comWrappers` in `src/Broiler.Native.Windows/ComNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.ComNative.CoInitializeEx(IntPtr, uint)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.ComNative.CoUninitialize()` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.ComNative.OleInitialize(IntPtr)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.ComNative.OleUninitialize()` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.ComNative.CoTaskMemFree(IntPtr)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.ComNative.CoCreateInstance(in Guid, IntPtr, uint, in Guid, out IntPtr)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.ComNative.CoCreateInstance(ref Guid, IntPtr, uint, ref Guid, out object?)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.ComNative.CoCreateInstance(in Guid, IntPtr, uint, in Guid, out WicNative.IWICImagingFactory)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.ComNative.CreateStreamOnHGlobal(IntPtr, bool, out IStream)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.ComNative.GetOrCreateComObject<TInterface>(IntPtr)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.ComNative.ReleaseIUnknown(IntPtr)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.ComNative.ReleaseComObject(object?)` in `src/Broiler.Native.Windows/ComNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Credentials.CredentialNative.CREDENTIAL` in `src/Broiler.Native.Windows/Credentials/CredentialNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Credentials.CredentialNative.CredRead(string, uint, uint, out IntPtr)` in `src/Broiler.Native.Windows/Credentials/CredentialNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Credentials.CredentialNative.CredWrite(ref CREDENTIAL, uint)` in `src/Broiler.Native.Windows/Credentials/CredentialNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Credentials.CredentialNative.CredDelete(string, uint, uint)` in `src/Broiler.Native.Windows/Credentials/CredentialNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Credentials.CredentialNative.CredFree(IntPtr)` in `src/Broiler.Native.Windows/Credentials/CredentialNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Dialogs.FileDialogNative.OPENFILENAME` in `src/Broiler.Native.Windows/Dialogs/FileDialogNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Dialogs.FileDialogNative.BROWSEINFO` in `src/Broiler.Native.Windows/Dialogs/FileDialogNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Dialogs.FileDialogNative.GetOpenFileName(ref OPENFILENAME)` in `src/Broiler.Native.Windows/Dialogs/FileDialogNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Dialogs.FileDialogNative.GetSaveFileName(ref OPENFILENAME)` in `src/Broiler.Native.Windows/Dialogs/FileDialogNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Dialogs.FileDialogNative.SHBrowseForFolder(ref BROWSEINFO)` in `src/Broiler.Native.Windows/Dialogs/FileDialogNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Dialogs.FileDialogNative.SHGetPathFromIDListEx(IntPtr, char*, int, int)` in `src/Broiler.Native.Windows/Dialogs/FileDialogNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.ComPtr` in `src/Broiler.Native.Windows/Direct2D/ComPtr.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.ComPtr.QueryInterfaceProc` in `src/Broiler.Native.Windows/Direct2D/ComPtr.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.ComPtr.AddRefProc` in `src/Broiler.Native.Windows/Direct2D/ComPtr.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.ComPtr.ReleaseProc` in `src/Broiler.Native.Windows/Direct2D/ComPtr.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.ComPtr.Attach(IntPtr)` in `src/Broiler.Native.Windows/Direct2D/ComPtr.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.ComPtr.AddRef()` in `src/Broiler.Native.Windows/Direct2D/ComPtr.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.ComPtr.QueryInterface(in Guid, out IntPtr)` in `src/Broiler.Native.Windows/Direct2D/ComPtr.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.ComPtr.Release()` in `src/Broiler.Native.Windows/Direct2D/ComPtr.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.ComVtable` in `src/Broiler.Native.Windows/Direct2D/ComVtable.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.ComVtable.Delegates` in `src/Broiler.Native.Windows/Direct2D/ComVtable.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.ComVtable.Method<TDelegate>(IntPtr, int)` in `src/Broiler.Native.Windows/Direct2D/ComVtable.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.D2D1_SIZE_U` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.D2D1_MAPPED_RECT` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.D2D1_PIXEL_FORMAT` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.D2D1_BITMAP_PROPERTIES` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.D2D1_BITMAP_PROPERTIES1` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.D2D1_COLOR_F` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.D2D1_POINT_2F` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.D2D1_RECT_F` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.D2D1_ROUNDED_RECT` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.D2D1_MATRIX_3X2_F` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.CreateDeviceContextProc` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.D2DNative.SetTargetProc` in `src/Broiler.Native.Windows/Direct2D/D2DNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DWriteNative` in `src/Broiler.Native.Windows/Direct2D/DWriteNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DWriteNative.DWRITE_TEXT_METRICS` in `src/Broiler.Native.Windows/Direct2D/DWriteNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DWriteNative.CreateTextFormatProc` in `src/Broiler.Native.Windows/Direct2D/DWriteNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DDeviceApi` in `src/Broiler.Native.Windows/Direct2D/Direct2DDeviceApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DDeviceApi.CreateD2DDeviceProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DDeviceApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DImageStoreApi` in `src/Broiler.Native.Windows/Direct2D/Direct2DImageStoreApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DImageStoreApi.CreateBitmapProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DImageStoreApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DOffscreenSurfaceApi` in `src/Broiler.Native.Windows/Direct2D/Direct2DOffscreenSurfaceApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DOffscreenSurfaceApi.CreateBitmap1Proc` in `src/Broiler.Native.Windows/Direct2D/Direct2DOffscreenSurfaceApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DOffscreenSurfaceApi.CopyFromBitmapProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DOffscreenSurfaceApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DOffscreenSurfaceApi.MapProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DOffscreenSurfaceApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DOffscreenSurfaceApi.UnmapProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DOffscreenSurfaceApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.BeginDrawProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.EndDrawProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.ClearProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.SetAntialiasModeProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.SetTextAntialiasModeProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.SetTransformProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.CreateSolidColorBrushProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.FillRectangleProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.GetFactoryProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.CreatePathGeometryProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.PathGeometryOpenProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.GeometrySinkSetFillModeProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.GeometrySinkBeginFigureProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.GeometrySinkAddLinesProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.GeometrySinkEndFigureProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.GeometrySinkCloseProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.FillGeometryProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.DrawRectangleProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.FillRoundedRectangleProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.DrawRoundedRectangleProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.DrawTextProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.DrawBitmapProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.PushAxisAlignedClipProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DRendererApi.PopAxisAlignedClipProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DRendererApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DSurfaceApi` in `src/Broiler.Native.Windows/Direct2D/Direct2DSurfaceApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DSurfaceApi.CreateSwapChainForCompositionProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DSurfaceApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DSurfaceApi.CreateSwapChainForHwndProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DSurfaceApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DSurfaceApi.GetBufferProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DSurfaceApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DSurfaceApi.ResizeBuffersProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DSurfaceApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DSurfaceApi.CreateBitmapFromDxgiSurfaceProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DSurfaceApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DSurfaceApi.SetDpiProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DSurfaceApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.Direct2DSurfaceApi.PresentProc` in `src/Broiler.Native.Windows/Direct2D/Direct2DSurfaceApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DirectWriteFontFamiliesApi` in `src/Broiler.Native.Windows/Direct2D/DirectWriteFontFamiliesApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.DirectWriteFontFamiliesApi.GetSystemFontCollectionProc` in `src/Broiler.Native.Windows/Direct2D/DirectWriteFontFamiliesApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DirectWriteFontFamiliesApi.GetFontFamilyCountProc` in `src/Broiler.Native.Windows/Direct2D/DirectWriteFontFamiliesApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DirectWriteFontFamiliesApi.GetFontFamilyProc` in `src/Broiler.Native.Windows/Direct2D/DirectWriteFontFamiliesApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DirectWriteFontFamiliesApi.GetFamilyNamesProc` in `src/Broiler.Native.Windows/Direct2D/DirectWriteFontFamiliesApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DirectWriteFontFamiliesApi.FindLocaleNameProc` in `src/Broiler.Native.Windows/Direct2D/DirectWriteFontFamiliesApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DirectWriteFontFamiliesApi.GetStringLengthProc` in `src/Broiler.Native.Windows/Direct2D/DirectWriteFontFamiliesApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DirectWriteFontFamiliesApi.GetStringProc` in `src/Broiler.Native.Windows/Direct2D/DirectWriteFontFamiliesApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.DirectWriteTextMetricsProviderApi` in `src/Broiler.Native.Windows/Direct2D/DirectWriteTextMetricsProviderApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.DirectWriteTextMetricsProviderApi.CreateTextLayoutProc` in `src/Broiler.Native.Windows/Direct2D/DirectWriteTextMetricsProviderApi.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.DirectWriteTextMetricsProviderApi.GetMetricsProc` in `src/Broiler.Native.Windows/Direct2D/DirectWriteTextMetricsProviderApi.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DxgiNative` in `src/Broiler.Native.Windows/Direct2D/DxgiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DxgiNative.DXGI_SAMPLE_DESC` in `src/Broiler.Native.Windows/Direct2D/DxgiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.DxgiNative.DXGI_SWAP_CHAIN_DESC1` in `src/Broiler.Native.Windows/Direct2D/DxgiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.NativeMethods` in `src/Broiler.Native.Windows/Direct2D/NativeMethods.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.NativeMethods.D3D11CreateDevice(IntPtr, D3D11Native.D3D_DRIVER_TYPE, IntPtr, uint, IntPtr, uint, uint, out IntPtr, out D3D11Native.D3D_FEATURE_LEVEL, out IntPtr)` in `src/Broiler.Native.Windows/Direct2D/NativeMethods.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.NativeMethods.CreateDXGIFactory1(in Guid, out IntPtr)` in `src/Broiler.Native.Windows/Direct2D/NativeMethods.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.NativeMethods.D2D1CreateFactory(D2DNative.D2D1_FACTORY_TYPE, in Guid, IntPtr, out IntPtr)` in `src/Broiler.Native.Windows/Direct2D/NativeMethods.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Direct2D.NativeMethods.DWriteCreateFactory(DWriteNative.DWRITE_FACTORY_TYPE, in Guid, out IntPtr)` in `src/Broiler.Native.Windows/Direct2D/NativeMethods.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.NativeMethods.Succeeded(int)` in `src/Broiler.Native.Windows/Direct2D/NativeMethods.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Direct2D.NativeMethods.ThrowIfFailed(int, string)` in `src/Broiler.Native.Windows/Direct2D/NativeMethods.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HwndNative` in `src/Broiler.Native.Windows/HwndNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HwndNative.IsWindow(nint)` in `src/Broiler.Native.Windows/HwndNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvGetCapability(WhvCapabilityCode, void*, uint, uint*)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvCreatePartition(nint*)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvSetupPartition(nint)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvDeletePartition(nint)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvSetPartitionProperty(nint, WhvPartitionPropertyCode, void*, uint)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvGetPartitionProperty(nint, WhvPartitionPropertyCode, void*, uint, uint*)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvMapGpaRange(nint, void*, ulong, ulong, WhvMapGpaRangeFlags)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvUnmapGpaRange(nint, ulong, ulong)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvTranslateGva(nint, uint, ulong, WhvTranslateGvaFlags, WhvTranslateGvaResultCode*, ulong*)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvCreateVirtualProcessor(nint, uint, uint)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvDeleteVirtualProcessor(nint, uint)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvRunVirtualProcessor(nint, uint, void*, uint)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvCancelRunVirtualProcessor(nint, uint, uint)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvGetVirtualProcessorRegisters(nint, uint, WhvRegisterName*, uint, WhvRegisterValue*)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvSetVirtualProcessorRegisters(nint, uint, WhvRegisterName*, uint, WhvRegisterValue*)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvEmulatorCreateEmulator(WhvEmulatorCallbacks*, nint*)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvEmulatorDestroyEmulator(nint)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvEmulatorTryIoEmulation(nint, void*, WhvVpExitContext*, WhvIoPortAccessContext*, WhvEmulatorStatus*)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvNative.WHvEmulatorTryMmioEmulation(nint, void*, WhvVpExitContext*, WhvMemoryAccessContext*, WhvEmulatorStatus*)` in `src/Broiler.Native.Windows/HyperV/WhvNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvSegmentRegister` in `src/Broiler.Native.Windows/HyperV/WhvTypes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvTableRegister` in `src/Broiler.Native.Windows/HyperV/WhvTypes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvRegisterValue` in `src/Broiler.Native.Windows/HyperV/WhvTypes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvVpExitContext` in `src/Broiler.Native.Windows/HyperV/WhvTypes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvMemoryAccessContext` in `src/Broiler.Native.Windows/HyperV/WhvTypes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvIoPortAccessContext` in `src/Broiler.Native.Windows/HyperV/WhvTypes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvRunVpExitContext` in `src/Broiler.Native.Windows/HyperV/WhvTypes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvEmulatorMemoryAccessInfo` in `src/Broiler.Native.Windows/HyperV/WhvTypes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvEmulatorIoAccessInfo` in `src/Broiler.Native.Windows/HyperV/WhvTypes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvEmulatorCallbacks` in `src/Broiler.Native.Windows/HyperV/WhvTypes.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.HyperV.WhvEmulatorStatus` in `src/Broiler.Native.Windows/HyperV/WhvTypes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Input.RawInputReaderNative` in `src/Broiler.Native.Windows/Input/RawInputReaderNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Input.RawInputReaderNative.RawInputHeader` in `src/Broiler.Native.Windows/Input/RawInputReaderNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Input.RawInputReaderNative.RawMouse` in `src/Broiler.Native.Windows/Input/RawInputReaderNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Input.RawInputReaderNative.RawKeyboard` in `src/Broiler.Native.Windows/Input/RawInputReaderNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Input.RawInputReaderNative.GetRawInputData(IntPtr, uint, IntPtr, ref uint, uint)` in `src/Broiler.Native.Windows/Input/RawInputReaderNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Input.RawInputRegistrationNative` in `src/Broiler.Native.Windows/Input/RawInputRegistrationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Input.RawInputRegistrationNative.RawInputDevice` in `src/Broiler.Native.Windows/Input/RawInputRegistrationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Input.RawInputRegistrationNative.RegisterRawInputDevices(RawInputDevice[], uint, uint)` in `src/Broiler.Native.Windows/Input/RawInputRegistrationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.WindowsMediaFoundationNative` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.WindowsMediaFoundationNative.MFEnumDeviceSources(IMFAttributes, out IntPtr, out uint)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.WindowsMediaFoundationNative.MFCreateDeviceSource(IMFAttributes, out IMFMediaSource)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.WindowsMediaFoundationNative.MFCreateSourceReaderFromMediaSource(IMFMediaSource, IMFAttributes?, out IMFSourceReader)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFActivate` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFActivate.ActivateObject(ref Guid, out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFActivate.ShutdownObject()` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFActivate.DetachObject()` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaSource` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaSource.GetEvent(int, out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaSource.BeginGetEvent(IntPtr, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaSource.EndGetEvent(IntPtr, out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaSource.QueueEvent(int, ref Guid, int, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaSource.GetCharacteristics(out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaSource.CreatePresentationDescriptor(out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaSource.Start(IntPtr, ref Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaSource.Stop()` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaSource.Pause()` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaSource.Shutdown()` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaType` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaType.GetMajorType(out Guid)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaType.IsCompressedFormat(out bool)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaType.IsEqual(IMFMediaType, out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaType.GetRepresentation(Guid, out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaType.FreeRepresentation(Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSourceReader` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSourceReader.GetStreamSelection(int, out bool)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSourceReader.SetStreamSelection(int, bool)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSourceReader.GetNativeMediaType(int, int, out IMFMediaType)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSourceReader.GetCurrentMediaType(int, out IMFMediaType)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSourceReader.SetCurrentMediaType(int, IntPtr, IMFMediaType)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSourceReader.SetCurrentPosition(ref Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSourceReader.ReadSample(int, int, out int, out SourceReaderFlags, out long, out IMFSample?)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSourceReader.Flush(int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSourceReader.GetServiceForStream(int, ref Guid, ref Guid, out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSourceReader.GetPresentationAttribute(int, ref Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetItem(ref Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetItemType(ref Guid, out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.CompareItem(ref Guid, IntPtr, out bool)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.Compare(IMFAttributes, int, out bool)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetUINT32(ref Guid, out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetUINT64(ref Guid, out long)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetDouble(ref Guid, out double)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetGUID(ref Guid, out Guid)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetStringLength(ref Guid, out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetString(ref Guid, IntPtr, int, out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetAllocatedString(ref Guid, out IntPtr, out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetBlobSize(ref Guid, out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetBlob(ref Guid, IntPtr, int, out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetAllocatedBlob(ref Guid, out IntPtr, out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetUnknown(ref Guid, ref Guid, out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.SetItem(ref Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.DeleteItem(ref Guid)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.DeleteAllItems()` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.SetUINT32(ref Guid, int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.SetUINT64(ref Guid, long)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.SetDouble(ref Guid, double)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.SetGUID(ref Guid, ref Guid)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.SetString(ref Guid, string)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.SetBlob(ref Guid, IntPtr, int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.SetUnknown(ref Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.LockStore()` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.UnlockStore()` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetCount(out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetItemByIndex(int, out Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.CopyAllItems(IMFAttributes)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetSampleFlags(out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.SetSampleFlags(int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetSampleTime(out long)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.SetSampleTime(long)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetSampleDuration(out long)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.SetSampleDuration(long)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetBufferCount(out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetBufferByIndex(int, out IMFMediaBuffer)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.ConvertToContiguousBuffer(out IMFMediaBuffer)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.AddBuffer(IMFMediaBuffer)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.RemoveBufferByIndex(int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.RemoveAllBuffers()` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.GetTotalLength(out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFSample.CopyToBuffer(IMFMediaBuffer)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaBuffer` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaBuffer.Lock(out IntPtr, out int, out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaBuffer.Unlock()` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaBuffer.GetCurrentLength(out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaBuffer.SetCurrentLength(int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.Capture.IMFMediaBuffer.GetMaxLength(out int)` in `src/Broiler.Native.Windows/MediaFoundation/Capture/WindowsMediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetItem(ref Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetItemType(ref Guid, out int)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.CompareItem(ref Guid, IntPtr, out bool)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.Compare(IMFAttributes, int, out bool)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetUINT32(ref Guid, out int)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetUINT64(ref Guid, out long)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetDouble(ref Guid, out double)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetGUID(ref Guid, out Guid)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetStringLength(ref Guid, out int)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetString(ref Guid, IntPtr, int, out int)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetAllocatedString(ref Guid, out IntPtr, out int)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetBlobSize(ref Guid, out int)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetBlob(ref Guid, IntPtr, int, out int)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetAllocatedBlob(ref Guid, out IntPtr, out int)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetUnknown(ref Guid, ref Guid, out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.SetItem(ref Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.DeleteItem(ref Guid)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.DeleteAllItems()` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.SetUINT32(ref Guid, int)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.SetUINT64(ref Guid, long)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.SetDouble(ref Guid, double)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.SetGUID(ref Guid, ref Guid)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.SetString(ref Guid, string)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.SetBlob(ref Guid, IntPtr, int)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.SetUnknown(ref Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.LockStore()` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.UnlockStore()` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetCount(out int)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.GetItemByIndex(int, out Guid, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.IMFAttributes.CopyAllItems(IMFAttributes)` in `src/Broiler.Native.Windows/MediaFoundation/IMFAttributes.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngineNotify` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngineNotify.EventNotify(uint, UIntPtr, uint)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngineClassFactory` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngineClassFactory.CreateInstance(uint, IMFAttributes, out IMFMediaEngine)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngineClassFactory.CreateTimeRange(out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngineClassFactory.CreateError(out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetError(out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.SetErrorCode(int)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.SetSourceElements(IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.SetSource(string)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetCurrentSource(out string?)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetNetworkState()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetPreload()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.SetPreload(int)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetBuffered(out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.Load()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.CanPlayType(string, out int)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetReadyState()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.IsSeeking()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetCurrentTime()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.SetCurrentTime(double)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetStartTime()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetDuration()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.IsPaused()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetDefaultPlaybackRate()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.SetDefaultPlaybackRate(double)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetPlaybackRate()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.SetPlaybackRate(double)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetPlayed(out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetSeekable(out IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.IsEnded()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetAutoPlay()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.SetAutoPlay(int)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetLoop()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.SetLoop(int)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.Play()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.Pause()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetMuted()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.SetMuted(int)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetVolume()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.SetVolume(double)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.HasVideo()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.HasAudio()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetNativeVideoSize(out uint, out uint)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.GetVideoAspectRatio(out uint, out uint)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.Shutdown()` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.TransferVideoFrame(IntPtr, IntPtr, IntPtr, IntPtr)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaEngine.IMFMediaEngine.OnVideoStreamTick(out long)` in `src/Broiler.Native.Windows/MediaFoundation/MediaEngine/MediaFoundationNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaFoundationPlatformNative` in `src/Broiler.Native.Windows/MediaFoundation/MediaFoundationPlatformNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaFoundationPlatformNative.MFStartup(int, int)` in `src/Broiler.Native.Windows/MediaFoundation/MediaFoundationPlatformNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaFoundationPlatformNative.MFShutdown()` in `src/Broiler.Native.Windows/MediaFoundation/MediaFoundationPlatformNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaFoundationPlatformNative.MFCreateAttributes(out IMFAttributes, uint)` in `src/Broiler.Native.Windows/MediaFoundation/MediaFoundationPlatformNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.MediaFoundation.MediaFoundationPlatformNative.MFCreateAttributes(out IntPtr, uint)` in `src/Broiler.Native.Windows/MediaFoundation/MediaFoundationPlatformNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Memory.VirtualMemoryNative.VirtualAlloc(void*, nuint, uint, uint)` in `src/Broiler.Native.Windows/Memory/VirtualMemoryNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Memory.VirtualMemoryNative.VirtualProtect(void*, nuint, uint, uint*)` in `src/Broiler.Native.Windows/Memory/VirtualMemoryNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Memory.VirtualMemoryNative.VirtualFree(void*, nuint, uint)` in `src/Broiler.Native.Windows/Memory/VirtualMemoryNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Memory.VirtualMemoryNative.FlushInstructionCache(void*, void*, nuint)` in `src/Broiler.Native.Windows/Memory/VirtualMemoryNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Network.IpHelperNative.GetExtendedTcpTable(IntPtr, ref int, bool, int, int, uint)` in `src/Broiler.Native.Windows/Network/IpHelperNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Network.IpHelperNative.GetExtendedUdpTable(IntPtr, ref int, bool, int, int, uint)` in `src/Broiler.Native.Windows/Network/IpHelperNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglDisplay` in `src/Broiler.Native.Windows/OpenGL/WglDisplay.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglDisplay.s_windowProcedure` in `src/Broiler.Native.Windows/OpenGL/WglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglDisplay.WglDisplay()` in `src/Broiler.Native.Windows/OpenGL/WglDisplay.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglDisplay.CreateContext(ReadOnlySpan<int>, nint)` in `src/Broiler.Native.Windows/OpenGL/WglDisplay.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglDisplay.DeleteContext(nint)` in `src/Broiler.Native.Windows/OpenGL/WglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglDisplay.MakeCurrent(nint)` in `src/Broiler.Native.Windows/OpenGL/WglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglDisplay.GetProcAddress(string)` in `src/Broiler.Native.Windows/OpenGL/WglDisplay.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglDisplay.Dispose()` in `src/Broiler.Native.Windows/OpenGL/WglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglDisplay.RegisterWindowClass()` in `src/Broiler.Native.Windows/OpenGL/WglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglDisplay.SetPixelFormat(nint)` in `src/Broiler.Native.Windows/OpenGL/WglDisplay.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglDisplay.AskDriver()` in `src/Broiler.Native.Windows/OpenGL/WglDisplay.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglNative` in `src/Broiler.Native.Windows/OpenGL/WglNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglNative.PIXELFORMATDESCRIPTOR` in `src/Broiler.Native.Windows/OpenGL/WglNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglNative.ChoosePixelFormat(IntPtr, in PIXELFORMATDESCRIPTOR)` in `src/Broiler.Native.Windows/OpenGL/WglNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.OpenGL.WglNative.SetPixelFormat(IntPtr, int, in PIXELFORMATDESCRIPTOR)` in `src/Broiler.Native.Windows/OpenGL/WglNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.PerformanceCounterNative` in `src/Broiler.Native.Windows/PerformanceCounterNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.PerformanceCounterNative.QueryPerformanceCounter(out long)` in `src/Broiler.Native.Windows/PerformanceCounterNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.PerformanceCounterNative.QueryPerformanceFrequency(out long)` in `src/Broiler.Native.Windows/PerformanceCounterNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.PrintDeviceNative` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.PrintDeviceNative.CreateDC(string?, string, string?, IntPtr)` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Printing.PrintDeviceNative.DeleteDC(IntPtr)` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.PrintDeviceNative.StartDoc(IntPtr, in DOCINFOW)` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Printing.PrintDeviceNative.EndDoc(IntPtr)` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.PrintDeviceNative.AbortDoc(IntPtr)` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.PrintDeviceNative.StartPage(IntPtr)` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.PrintDeviceNative.EndPage(IntPtr)` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.PrintDeviceNative.StretchDIBits(IntPtr, int, int, int, int, int, int, int, int, byte*, in WindowNative.BITMAPINFOHEADER, uint, uint)` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Printing.PrintDeviceNative.SetStretchBltMode(IntPtr, int)` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.PrintDeviceNative.SetBrushOrgEx(IntPtr, int, int, IntPtr)` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.DOCINFOW` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.DEVMODEW` in `src/Broiler.Native.Windows/Printing/PrintDeviceNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Printing.PrintSpoolerNative` in `src/Broiler.Native.Windows/Printing/PrintSpoolerNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.PrintSpoolerNative.EnumPrinters(uint, string?, uint, IntPtr, uint, out uint, out uint)` in `src/Broiler.Native.Windows/Printing/PrintSpoolerNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Printing.PrintSpoolerNative.GetDefaultPrinter(char*, ref uint)` in `src/Broiler.Native.Windows/Printing/PrintSpoolerNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Printing.PrintSpoolerNative.OpenPrinter(string, out IntPtr, IntPtr)` in `src/Broiler.Native.Windows/Printing/PrintSpoolerNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.PrintSpoolerNative.ClosePrinter(IntPtr)` in `src/Broiler.Native.Windows/Printing/PrintSpoolerNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Printing.PrintSpoolerNative.DocumentProperties(IntPtr, IntPtr, string, IntPtr, IntPtr, uint)` in `src/Broiler.Native.Windows/Printing/PrintSpoolerNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Printing.PrintSpoolerNative.DeviceCapabilities(string, string?, ushort, IntPtr, IntPtr)` in `src/Broiler.Native.Windows/Printing/PrintSpoolerNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Printing.PRINTER_INFO_4W` in `src/Broiler.Native.Windows/Printing/PrintSpoolerNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.RegistryNative.RegGetValue(IntPtr, string?, string?, uint, out uint, out int, ref uint)` in `src/Broiler.Native.Windows/RegistryNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.WindowsWasapiNative` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.WindowsWasapiNative.PropVariantClear(ref PropVariant)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.WindowsWasapiNative.CreateEventW(IntPtr, bool, bool, string?)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.WindowsWasapiNative.SetEvent(IntPtr)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.WindowsWasapiNative.CloseHandle(IntPtr)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.WindowsWasapiNative.WaitForSingleObject(IntPtr, uint)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.PropertyKey` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.PropVariant` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.WaveFormatEx` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.WaveFormatExtensible` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDeviceEnumerator` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDeviceEnumerator.EnumAudioEndpoints(EDataFlow, DeviceState, out IMMDeviceCollection)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDeviceEnumerator.GetDefaultAudioEndpoint(EDataFlow, ERole, out IMMDevice)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDeviceEnumerator.GetDevice(string, out IMMDevice)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDeviceEnumerator.RegisterEndpointNotificationCallback(IMMNotificationClient)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDeviceEnumerator.UnregisterEndpointNotificationCallback(IMMNotificationClient)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDeviceCollection` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDeviceCollection.GetCount(out uint)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDeviceCollection.Item(uint, out IMMDevice)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDevice` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDevice.Activate(ref Guid, uint, IntPtr, out IntPtr)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDevice.OpenPropertyStore(StorageAccess, out IPropertyStore)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDevice.GetId(out IntPtr)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMDevice.GetState(out DeviceState)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IPropertyStore` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IPropertyStore.GetCount(out uint)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IPropertyStore.GetAt(uint, out PropertyKey)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IPropertyStore.GetValue(ref PropertyKey, out PropVariant)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IPropertyStore.SetValue(ref PropertyKey, ref PropVariant)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IPropertyStore.Commit()` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMNotificationClient` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMNotificationClient.OnDeviceStateChanged(string, DeviceState)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMNotificationClient.OnDeviceAdded(string)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMNotificationClient.OnDeviceRemoved(string)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMNotificationClient.OnDefaultDeviceChanged(EDataFlow, ERole, string)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IMMNotificationClient.OnPropertyValueChanged(string, PropertyKey)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.Initialize(AudioClientShareMode, AudioClientStreamFlags, long, long, IntPtr, IntPtr)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.GetBufferSize(out uint)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.GetStreamLatency(out long)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.GetCurrentPadding(out uint)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.IsFormatSupported(AudioClientShareMode, IntPtr, out IntPtr)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.GetMixFormat(out IntPtr)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.GetDevicePeriod(out long, out long)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.Start()` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.Stop()` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.Reset()` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.SetEventHandle(IntPtr)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioClient.GetService(ref Guid, out IntPtr)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioCaptureClient` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioCaptureClient.GetBuffer(out IntPtr, out uint, out AudioClientBufferFlags, out ulong, out ulong)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioCaptureClient.ReleaseBuffer(uint)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.IAudioCaptureClient.GetNextPacketSize(out uint)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wasapi.WasapiExtensions` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.WasapiExtensions.Activate<TInterface>(this IMMDevice, uint, IntPtr, out TInterface?)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wasapi.WasapiExtensions.GetService<TInterface>(this IAudioClient, out TInterface?)` in `src/Broiler.Native.Windows/Wasapi/WindowsWasapiNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.PropSpec` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.WiaTransferParams` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaDevMgr2` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaDevMgr2.EnumDeviceInfo(int, out IEnumWIA_DEV_INFO)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaDevMgr2.CreateDevice(int, string, out IWiaItem2)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWIA_DEV_INFO` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWIA_DEV_INFO.Next(uint, out IntPtr, out uint)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWIA_DEV_INFO.Skip(uint)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWIA_DEV_INFO.Reset()` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWIA_DEV_INFO.Clone(out IEnumWIA_DEV_INFO)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWIA_DEV_INFO.GetCount(out uint)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaPropertyStorage` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaPropertyStorage.ReadMultiple(uint, IntPtr, IntPtr)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaPropertyStorage.WriteMultiple(uint, IntPtr, IntPtr, uint)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaItem2` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaItem2.CreateChildItem(int, int, string, out IWiaItem2)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaItem2.DeleteItem(int)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaItem2.EnumChildItems(IntPtr, out IEnumWiaItem2)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaItem2.FindItemByName(int, string, out IWiaItem2)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaItem2.GetItemCategory(out Guid)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaItem2.GetItemType(out int)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWiaItem2` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWiaItem2.Next(uint, out IntPtr, out uint)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWiaItem2.Skip(uint)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWiaItem2.Reset()` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWiaItem2.Clone(out IEnumWiaItem2)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IEnumWiaItem2.GetCount(out uint)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaTransfer` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaTransfer.Download(int, IWiaTransferCallback)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaTransfer.Upload(int, IStream, IWiaTransferCallback)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaTransfer.Cancel()` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaTransferCallback` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaTransferCallback.TransferCallback(int, ref WiaTransferParams)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wia.IWiaTransferCallback.GetNextStream(int, string, string, out IStream)` in `src/Broiler.Native.Windows/Wia/WindowsWiaNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapFrameDecode` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapFrameDecode.GetSize(out uint, out uint)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapFrameDecode.GetPixelFormat(out Guid)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapFrameDecode.GetResolution(out double, out double)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapFrameDecode.CopyPalette(IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapFrameDecode.CopyPixels(IntPtr, uint, uint, IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapFrameDecode.GetMetadataQueryReader(out IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapFrameDecode.GetColorContexts(uint, IntPtr, out uint)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapFrameDecode.GetThumbnail(out IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICFormatConverter` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICFormatConverter.GetSize(out uint, out uint)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICFormatConverter.GetPixelFormat(out Guid)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICFormatConverter.GetResolution(out double, out double)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICFormatConverter.CopyPalette(IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICFormatConverter.CopyPixels(IntPtr, uint, uint, IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICFormatConverter.Initialize(IWICBitmapFrameDecode, ref Guid, int, IntPtr, double, int)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICFormatConverter.CanConvert(ref Guid, ref Guid, out int)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder.QueryCapability(IStream, out uint)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder.Initialize(IStream, int)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder.GetContainerFormat(out Guid)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder.GetDecoderInfo(out IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder.CopyPalette(IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder.GetMetadataQueryReader(out IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder.GetPreview(out IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder.GetColorContexts(uint, IntPtr, out uint)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder.GetThumbnail(out IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder.GetFrameCount(out uint)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICBitmapDecoder.GetFrame(uint, out IWICBitmapFrameDecode)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICImagingFactory` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICImagingFactory.CreateDecoderFromFilename(string, IntPtr, uint, int, out IWICBitmapDecoder)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICImagingFactory.CreateDecoderFromStream(IStream, IntPtr, int, out IWICBitmapDecoder)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICImagingFactory.CreateDecoderFromFileHandle(IntPtr, IntPtr, int, out IWICBitmapDecoder)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICImagingFactory.CreateComponentInfo(ref Guid, out IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICImagingFactory.CreateDecoder(ref Guid, IntPtr, out IWICBitmapDecoder)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICImagingFactory.CreateEncoder(ref Guid, IntPtr, out IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICImagingFactory.CreatePalette(out IntPtr)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.Wic.WicNative.IWICImagingFactory.CreateFormatConverter(out IWICFormatConverter)` in `src/Broiler.Native.Windows/Wic/WicNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.SetWindowLongPtr(IntPtr, int, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetWindowLongPtr(IntPtr, int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetClassLongPtr(IntPtr, int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.WndProc` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.WNDCLASSEX` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.RECT` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.POINT` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.TRACKMOUSEEVENT` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.MSG` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.CREATESTRUCT` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetModuleHandle(string?)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.RegisterClassEx(ref WNDCLASSEX)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.CreateWindowEx(uint, string, string, uint, int, int, int, int, IntPtr, IntPtr, IntPtr, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.AdjustWindowRectEx(ref RECT, uint, bool, uint)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.AdjustWindowRectExForDpi(ref RECT, uint, bool, uint, uint)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetSystemMetrics(int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.ShowWindow(IntPtr, int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.UpdateWindow(IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetMessage(out MSG, IntPtr, uint, uint)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.TranslateMessage(ref MSG)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.DispatchMessage(ref MSG)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.DefWindowProc(IntPtr, uint, IntPtr, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.PostQuitMessage(int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.PostMessage(IntPtr, uint, IntPtr, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.InvalidateRect(IntPtr, IntPtr, bool)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.ValidateRect(IntPtr, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.MoveWindow(IntPtr, int, int, int, int, bool)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.DestroyWindow(IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetParent(IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.SetTimer(IntPtr, nuint, uint, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.KillTimer(IntPtr, nuint)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.SetFocus(IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetKeyState(int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.ScreenToClient(IntPtr, ref POINT)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.TrackMouseEvent(ref TRACKMOUSEEVENT)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetClientRect(IntPtr, out RECT)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetDpiForWindow(IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetDC(IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.ReleaseDC(IntPtr, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetDeviceCaps(IntPtr, int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.LoadCursor(IntPtr, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.LoadIcon(IntPtr, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetSysColorBrush(int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.SetWindowLongPtr64(IntPtr, int, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.SetWindowLong32(IntPtr, int, int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetWindowLongPtr64(IntPtr, int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetWindowLong32(IntPtr, int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetClassLongPtr64(IntPtr, int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetClassLong32(IntPtr, int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.SetWindowText(IntPtr, string)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.SendMessage(IntPtr, uint, IntPtr, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.ReleaseCapture()` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.IsIconic(IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.IsZoomed(IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetWindowRect(IntPtr, out RECT)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.MonitorFromWindow(IntPtr, uint)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetMonitorInfo(IntPtr, ref MONITORINFO)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.DestroyIcon(IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.CreateIconIndirect(ref ICONINFO)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.CreateDIBSection(IntPtr, ref BITMAPINFOHEADER, uint, out IntPtr, IntPtr, uint)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.CreateBitmap(int, int, uint, uint, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.DeleteObject(IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.MONITORINFO` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.ICONINFO` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.BITMAPINFOHEADER` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.SetProcessDpiAwarenessContext(IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetWindowText(IntPtr, char*, int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetWindowText(IntPtr, Span<char>)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.GetWindowText(IntPtr, StringBuilder, int)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=Critical, human line PENDING
- `Broiler.Native.Windows.WindowNative.EnumDisplayMonitors(IntPtr, IntPtr, delegate* unmanaged<IntPtr, IntPtr, RECT*, IntPtr, int>, IntPtr)` in `src/Broiler.Native.Windows/WindowNative.cs` - Security=High, human line PENDING
- `Broiler.Native.NativeLibraryProbe` in `src/Broiler.Native/NativeLibraryProbe.cs` - Security=High, human line MaiRat; Fingerprint=82A0F5
- `Broiler.Native.NativeLibraryProbe.IsAvailable(string)` in `src/Broiler.Native/NativeLibraryProbe.cs` - Security=High, human line MaiRat; Fingerprint=A7B31A
- `Broiler.Native.OpenGLES.Generator.CSharp` in `src/generators/Broiler.Native.OpenGLES.Generator/CSharp.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.CSharp.TypeOf(string)` in `src/generators/Broiler.Native.OpenGLES.Generator/CSharp.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.CSharp.ElementOf(string)` in `src/generators/Broiler.Native.OpenGLES.Generator/CSharp.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.CSharp.IsReadOnly(string)` in `src/generators/Broiler.Native.OpenGLES.Generator/CSharp.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.CSharp.PointerTypeOf(Command)` in `src/generators/Broiler.Native.OpenGLES.Generator/CSharp.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.CSharp.ReturnTypeOf(Command)` in `src/generators/Broiler.Native.OpenGLES.Generator/CSharp.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.CSharp.NativeTypeOf(string)` in `src/generators/Broiler.Native.OpenGLES.Generator/CSharp.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.CommandList.CommandList(Stream)` in `src/generators/Broiler.Native.OpenGLES.Generator/CommandList.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.CommandList.RuleFor(Command, Parameter, out string)` in `src/generators/Broiler.Native.OpenGLES.Generator/CommandList.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.CommandList.MayBeList(Command, Parameter)` in `src/generators/Broiler.Native.OpenGLES.Generator/CommandList.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.CommandList.LengthFor(Command, Parameter)` in `src/generators/Broiler.Native.OpenGLES.Generator/CommandList.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.FileWriter` in `src/generators/Broiler.Native.OpenGLES.Generator/FileWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.FileWriter.Write()` in `src/generators/Broiler.Native.OpenGLES.Generator/FileWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.FileWriter.WriteFunctions(Command[])` in `src/generators/Broiler.Native.OpenGLES.Generator/FileWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.FileWriter.WriteLoading(StringBuilder, Group, Command[])` in `src/generators/Broiler.Native.OpenGLES.Generator/FileWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.FileWriter.LastOf(Command[], string)` in `src/generators/Broiler.Native.OpenGLES.Generator/FileWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.FileWriter.EndingIn(string, string, Command[], string[])` in `src/generators/Broiler.Native.OpenGLES.Generator/FileWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.MethodWriter(CommandList, Command, string?, bool)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.Lines(string)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.AddCount(Parameter, List<(string Span, int Elements)>)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.AddPointer(Parameter, bool)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.AddDescribed(Parameter)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.AddSpan(Parameter, string, string)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.AddText(Parameter)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.AddState(Parameter)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.AddValues(Parameter)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.AddOffset(string)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.AddPixels(Parameter)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.MethodWriter.CountOf(Parameter)` in `src/generators/Broiler.Native.OpenGLES.Generator/MethodWriter.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.Registry` in `src/generators/Broiler.Native.OpenGLES.Generator/Registry.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.Registry.FirstVersionWith(string, string)` in `src/generators/Broiler.Native.OpenGLES.Generator/Registry.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.Registry.BroughtBy(string, string, string)` in `src/generators/Broiler.Native.OpenGLES.Generator/Registry.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.Registry.ReadCommand(XElement)` in `src/generators/Broiler.Native.OpenGLES.Generator/Registry.cs` - Security=High, human line PENDING
- `Broiler.Native.OpenGLES.Generator.Registry.ReadDeclaration(XElement)` in `src/generators/Broiler.Native.OpenGLES.Generator/Registry.cs` - Security=High, human line PENDING

## Falsification criteria

| Metric | Value |
|---|---:|
| Units carrying a criterion | 883 |
| Units required to carry one | 883 |
| Required and missing | 0 |

A `// Hairs-Falsified-If:` line states, at the declaration, the observation that would make
the unit wrong. `Security=High` says a unit is risky, which is a set and not a test; the
criterion is the test. It is required where `Security` is `High` or `Critical` and written
nowhere else: `dotnet tool run hairs -- assurance check --root .` names every unit that owes one and carries none, and
every unit below `High` that carries one.

The line is a comment, so it is outside every fingerprint by construction: rewording a
criterion moves no recorded value here, in a file header or in
`hairs.manifest.json`, and invalidates nothing. That is the intended reading - a
criterion is an instruction to whoever reads the unit, not part of what a review is bound to.

## Exemption

Exemption is decided by one predicate in `CSharpAssuranceScanner`, not per unit, so
that the rule is reviewable in one place rather than in several hundred.

| Case | Units |
|---|---:|
| TrivialPropertyOrAccessor | 42 |
| ParameterAssigningConstructor | 2 |
| TrivialExpressionBodiedMember | 31 |
| CompilerSuppliedRecordOrEnumMember | 0 |
| DelegatingOverrideOrOperator | 0 |
| InsideAssemblyMarker | 0 |
| FieldDeclaringStorage | 530 |
| EnumMemberOfADeclaredVocabulary | 294 |
| NamedValue | 847 |
| DeclaredInSource | 0 |

`NamedValue` is this component's choice (`"namedValues": "watched"`): a `const`
field, an enum declaration and a `static readonly` `Guid`, `IntPtr`, `UIntPtr`, `nint` or `nuint`
stated by literals alone is a value with a name and carries no decision to assess, so it
carries no annotation. It is still a unit with an entry in `hairs.manifest.json`, so a
change to its value moves a fingerprint the check compares.

## Per-unit exemptions

| Metric | Value |
|---|---:|
| Per-unit exemptions | 0 |

A per-unit `EXEMPT=<reason>` line exempts one unit by a reason a human wrote, for what the
predicate cannot see. Nothing mechanical checks that the reason is true, that it describes
the unit it sits on, or that it says anything at all, so every use is counted and named
here.

No unit in this component states a per-unit exemption.

## Files not covered

These files are under a covered project, or compiled into one, and are left out of the
record. They carry no generated header, no unit of theirs is in `hairs.manifest.json`, and
no figure in this report counts them. A path ending in `/` is a directory the tool does not
enter, and none of its files is covered.

| File | Reason |
|---|---|
| `src/Broiler.Native.OpenGLES/Generated/GlesConstants.g.cs` | Generated. The generator, its input commands.json and the samples in ADR 0002 are reviewed instead. CI runs the generator again, and eng/check-gl-bindings.mjs compares the files with the Khronos registry on its own. |
| `src/Broiler.Native.OpenGLES/Generated/GlesFunctions.g.cs` | Generated. The generator, its input commands.json and the samples in ADR 0002 are reviewed instead. CI runs the generator again, and eng/check-gl-bindings.mjs compares the files with the Khronos registry on its own. |

## Change detection

`hairs.manifest.json` lists **every** code unit in the 7 covered assemblies -
2928 of them, exempt and relevant alike - with the fingerprint of its declaration.
This manifest is a change-detection record, not a review. A unit listed there is watched, not reviewed:
the entry records what the declaration's tokens hashed to when the generator last ran, and
nothing else. What the manifest adds is that a unit the exemption predicate treats as
trivial is no longer invisible: a semantic change to one moves a value in a generated file
the check compares byte for byte. `dotnet tool run hairs -- assurance check --root .` holds the manifest to the tree.

Beside the units it lists **every covered file** - 81 of them - with a
fingerprint over the complete token stream of its compilation unit. A unit entry exists only
for a declaration kind the scanner enumerates, and an enumeration is a whitelist: an
`[assembly: ...]` attribute is a member of nothing and can be in no unit at all.
Nothing in a covered file can change without something moving here, whatever kind of declaration it is. Comments are outside the stream, because a token's
text is its own characters, so the generated header above and the annotation lines below move
no file fingerprint - which is what lets one generation be a fixed point.

## Verification

The generator and the check are one computation: `dotnet tool run hairs -- assurance check --root .` works out what the
generator would write and compares it with the tree byte for byte, so a record edited by
hand, or left behind by code that moved, is reported rather than trusted.

| Mode | Command | Effect |
|---|---|---|
| Generate | `dotnet tool run hairs -- assurance generate --root .` | Fills every `Fingerprint=TBF`, refreshes a decision the code has outrun into `STALE; Previous=...`, rewrites the generated headers, `HUMAN_REVIEW.md`, `hairs.manifest.json` and this file. |
| Check | `dotnet tool run hairs -- assurance check --root .` | Reports every generated artefact that is not byte-identical to what the generator would produce, every relevant unit with no annotation, every annotation this system cannot read, every fingerprint out of date and every unit at the top of the security vocabulary without a criterion, or below it with one. |
| Release | `dotnet tool run hairs -- assurance check --root . --release` | The check, and additionally every relevant unit left in a state that blocks a release. |

The fingerprint is six hex characters - 24 bits - of SHA-256 over the declaration's token
texts, joined by single spaces. Trivia is excluded because a token's text is its own
characters and never the comments or whitespace around it, so `dotnet format` moves no
fingerprint and an annotation is never part of what it describes. The value answers whether a
unit changed since it was reviewed. It is not a collision-free identifier across units and it
is not a cryptographic commitment.
