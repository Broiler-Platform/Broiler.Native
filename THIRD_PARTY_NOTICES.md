# Third-party notices

Broiler.Native is licensed under Apache-2.0. See [LICENSE](LICENSE). No package contains a native binary
or depends on a package of a third party. One of them contains data from a third party:

## Khronos OpenGL registry

`Broiler.Native.OpenGLES` contains the names, types and numbers of OpenGL commands and constants. They
come from `gl.xml` in the [OpenGL registry](https://github.com/KhronosGroup/OpenGL-Registry), at the
revision that `src/generators/Broiler.Native.OpenGLES.Generator/commands.json` names. The files in
`src/Broiler.Native.OpenGLES/Generated` were written from it by a generator, so they are a changed form of
the original.

Copyright 2013-2026 The Khronos Group Inc.
Licensed under the Apache License, Version 2.0.

Khronos has not reviewed or endorsed Broiler.Native.
