// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   5
// Annotated:        5/5
// Exempt:           2
// Human-reviewed:   0/5
// IP risk:          Low
// Security risk:    High
// Criteria:         4/4
// Resource impact:  3/10 max
// Unverified:       5
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.InteropServices;

namespace Broiler.Native.OpenGLES;

/// <summary>
/// An OpenGL ES driver: the library with EGL, and the one with OpenGL ES if there is any.
/// </summary>
/// <remarks>It stays loaded until the process ends, because drivers do not expect to be unloaded.</remarks>
// Hairs-AI:           Origin=AI; Spec=ADR-0002; IP=Low; Security=High; Resources=3; CS=9; CL=2; Fingerprint=32E95E
// Hairs-Falsified-If: a library is unloaded while its commands can still be called, or one is loaded from a place that neither the system's rules nor the caller has named
// Hairs-Human:        PENDING
public sealed class GlesLibrary
{
    private readonly nint _gles;

    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; CS=10; CL=1; Fingerprint=CCB47B
    // Hairs-Human:        PENDING
    private GlesLibrary(nint egl, nint gles)
    {
        _gles = gles;
        Egl = new EglFunctions(egl);
    }

    /// <summary>EGL, which opens displays and creates contexts.</summary>
    public EglFunctions Egl { get; }

    /// <summary>Opens the driver of the system by its known names. Only Linux and Android bring one.</summary>
    /// <param name="diagnostic">Why there is none. Empty if there is one.</param>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=9; CL=2; Fingerprint=E86374
    // Hairs-Falsified-If: a file named libEGL.so.1 in the current folder or next to the application is loaded although the rules of the system do not lead there
    // Hairs-Human:        PENDING
    public static bool TryOpenSystem([NotNullWhen(true)] out GlesLibrary? library, out string diagnostic)
    {
        library = null;
        string[] eglNames;
        string[] glesNames;
        if (OperatingSystem.IsAndroid())
        {
            (eglNames, glesNames) = (["libEGL.so"], ["libGLESv3.so", "libGLESv2.so"]);
        }
        else if (OperatingSystem.IsLinux())
        {
            (eglNames, glesNames) = (["libEGL.so.1", "libEGL.so"], ["libGLESv2.so.2", "libGLESv2.so"]);
        }
        else
        {
            diagnostic = "Only Linux and Android bring an OpenGL ES driver.";
            return false;
        }

        // A name without a folder. The system then looks in its own places, and not next to the application.
        nint egl = LoadFirst(eglNames);
        if (egl == 0)
        {
            diagnostic = $"There is no OpenGL ES driver: neither of {string.Join(" and ", eglNames)} can be loaded.";
            return false;
        }

        try
        {
            library = new GlesLibrary(egl, LoadFirst(glesNames));
            diagnostic = "";
            return true;
        }
        catch (GlesException exception)
        {
            diagnostic = exception.Message;
            return false;
        }

        static nint LoadFirst(string[] names)
        {
            foreach (string name in names)
            {
                if (NativeLibrary.TryLoad(name, out nint handle))
                    return handle;
            }

            return 0;
        }
    }

    /// <summary>
    /// Opens another OpenGL ES library. It is looked for in this folder and nowhere else, so a library that
    /// somebody has put on the search path is not taken for it.
    /// </summary>
    /// <param name="absoluteDirectory">The folder with libEGL, and with libGLESv2 if that is a file of its own.</param>
    /// <exception cref="GlesException">There is no such library, or it cannot be loaded.</exception>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=3; CS=9; CL=1; Fingerprint=40FAEF
    // Hairs-Falsified-If: it accepts a path that is not absolute, or loads libEGL or libGLESv2 from any other folder
    // Hairs-Human:        PENDING
    public static GlesLibrary OpenFrom(string absoluteDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(absoluteDirectory);
        if (!Path.IsPathFullyQualified(absoluteDirectory))
            throw new ArgumentException("The folder has to be an absolute path.", nameof(absoluteDirectory));

        bool isWindows = OperatingSystem.IsWindows();
        nint egl = LoadFirst(isWindows ? ["libEGL.dll"] : ["libEGL.so.1", "libEGL.so"]);
        if (egl == 0)
            throw new GlesException($"There is no EGL library in {absoluteDirectory}.");
        return new GlesLibrary(egl, LoadFirst(isWindows ? ["libGLESv2.dll"] : ["libGLESv2.so.2", "libGLESv2.so"]));

        nint LoadFirst(string[] names)
        {
            foreach (string name in names)
            {
                string path = Path.Combine(absoluteDirectory, name);
                if (!File.Exists(path))
                    continue;
                try
                {
                    // On Windows, what the library itself needs comes from the same folder or from the system.
                    return NativeLibrary.Load(path, typeof(GlesLibrary).Assembly,
                        DllImportSearchPath.UseDllDirectoryForDependencies | DllImportSearchPath.System32);
                }
                catch (Exception exception) when (exception is DllNotFoundException or BadImageFormatException)
                {
                    throw new GlesException($"{path} cannot be loaded: {exception.Message}", exception);
                }
            }

            return 0;
        }
    }

    /// <summary>The address of a command, or zero.</summary>
    /// <remarks>
    /// An address does not mean that the context has the command. <see cref="GlesFunctions.LoadCurrentContext"/>
    /// takes this method and looks at the version and the extensions too.
    /// </remarks>
    // Hairs-AI:           Origin=AI; IP=Low; Security=High; Resources=1; CS=9; CL=1; Fingerprint=5AB4E7
    // Hairs-Falsified-If: the address of another name comes back, or the exports of the OpenGL ES library win over the answer of eglGetProcAddress
    // Hairs-Human:        PENDING
    public nint GetProcAddress(string name)
    {
        nint address = Egl.GetProcAddress(name);

        // Before EGL 1.5, eglGetProcAddress only had to find extensions.
        return address == 0 && _gles != 0 && NativeLibrary.TryGetExport(_gles, name, out nint export) ? export : address;
    }
}
