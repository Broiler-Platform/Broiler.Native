# Roadmap

- [x] Establish core, Windows, Linux, Android, and All packages.
- [x] Extract native declarations from Graphics, Input, and Media.
- [x] Keep domain behavior and error mapping in the consumer components.
- [x] Add ABI and native ownership checks and a cross-platform CI workflow.
- [x] Streamline CI/CD pipeline to publish exclusively to NuGet.org.
- [x] Finalize end-user and developer documentation.
- [x] Generate OpenGL ES 3.0 bindings for Linux, Android, and Windows, and bind EGL and WGL for contexts without a window.
- [ ] Try the WGL bindings on Windows PCs with drivers of NVIDIA, AMD and Intel. So far they have run under Wine.
- [ ] Move the presenters of Broiler.Graphics to `Broiler.Native.OpenGLES`, and remove `LinuxOpenGlFunctions` and `AndroidGlesNative`.
- [ ] Validate live graphics and device access on Linux and Android hardware.
- [ ] Publish the initial Native packages before releasing updated consumers.
