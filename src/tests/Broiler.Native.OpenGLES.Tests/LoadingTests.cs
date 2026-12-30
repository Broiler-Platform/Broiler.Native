using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using static Broiler.Native.OpenGLES.GlesConstants;

namespace Broiler.Native.OpenGLES.Tests;

/// <summary>What happens before the first command: finding a driver, and finding out what it has.</summary>
internal static class LoadingTests
{
    public static readonly (string Name, Action Run)[] All =
    [
        ("libraries on the search path are not taken for the driver", Decoys),
        ("a library comes from a folder that is named, or not at all", Folders),
        ("a lookup that is not one of OpenGL is refused", () =>
            Check.Fails<GlesException>(() => GlesFunctions.LoadCurrentContext(_ => 0), "does not find glGetString")),
        ("nothing works without a context", () =>
            Check.Fails<GlesException>(() => new FakeDriver(null, "", "").Load(), "No OpenGL context is current")),
        ("Windows without a graphics driver is recognised", () =>
            Check.Fails<GlesException>(() => new FakeDriver("1.1.0", "Microsoft Corporation", "GDI Generic").Load(),
                "desktop OpenGL 4.3", "GDI Generic", "without the driver of the graphics card")),
        ("contexts that are too old are refused", () =>
        {
            Check.Fails<GlesException>(() => new FakeDriver("OpenGL ES 2.0 build 1", "Vendor", "Card").Load(), "OpenGL ES 3.0 is needed", "\"OpenGL ES 2.0 build 1\"");
            Check.Fails<GlesException>(() => new FakeDriver("OpenGL ES-CM 1.1", "Vendor", "Card").Load(), "OpenGL ES 3.0 is needed");
            Check.Fails<GlesException>(() => new FakeDriver("4.2.13 Core Profile Context", "Vendor", "Card").Load(), "desktop OpenGL 4.3");
            Check.Fails<GlesException>(() => new FakeDriver("no number", "Vendor", "Card").Load(), "cannot be read", "no number");
        }),
        ("one error names every command that is missing", () =>
        {
            var driver = new FakeDriver("OpenGL ES 3.0", "Vendor", "Card");
            driver.Missing.UnionWith(["glActiveTexture", "glFenceSync", "glTexStorage3D"]);
            Check.Fails<GlesException>(() => driver.Load(), "lacks 3 commands: glActiveTexture, glFenceSync, glTexStorage3D");
        }),
        ("the version and the kind of context are read", Versions),
        ("what a driver lacks is a flag, and calling it says so", Flags),
        ("extensions are asked by the names that this kind of context uses", Endings),
        ("a driver cannot write past the end of a span", Bounds),
        ("spans that do not fit are refused", Refused),
    ];

    /// <summary>
    /// Puts a library that is not a driver next to the application and into the current folder. This has to
    /// run before anything else opens the driver, because the system finds a loaded library again by name.
    /// </summary>
    private static void Decoys()
    {
        if (!OperatingSystem.IsLinux())
            return;
        string library = File.ReadLines("/proc/self/maps").Select(line => line[(line.LastIndexOf(' ') + 1)..])
            .First(path => Path.GetFileName(path).StartsWith("libm.so", StringComparison.Ordinal) || Path.GetFileName(path).StartsWith("libm-", StringComparison.Ordinal));
        string before = Environment.CurrentDirectory;
        string folder = Directory.CreateTempSubdirectory("broiler-decoys-").FullName;
        string[] decoys = [.. new[] { "libEGL.so.1", "libEGL.so" }.SelectMany(name => new[] { Path.Combine(folder, name), Path.Combine(AppContext.BaseDirectory, name) })];
        try
        {
            foreach (string decoy in decoys)
                File.Copy(library, decoy, overwrite: true);
            Environment.CurrentDirectory = folder;
            GlesLibrary.TryOpenSystem(out _, out string diagnostic);
            Check.That(!diagnostic.Contains("lacks", StringComparison.Ordinal), $"A decoy was loaded: {diagnostic}");
        }
        finally
        {
            Environment.CurrentDirectory = before;
            foreach (string decoy in decoys)
                File.Delete(decoy);
            Directory.Delete(folder);
        }
    }

    private static void Folders()
    {
        Check.Fails<ArgumentException>(() => GlesLibrary.OpenFrom("drivers"), "absolute path");
        string folder = Directory.CreateTempSubdirectory("broiler-empty-").FullName;
        try
        {
            Check.Fails<GlesException>(() => GlesLibrary.OpenFrom(folder), "no EGL library", folder);
            string broken = Path.Combine(folder, OperatingSystem.IsWindows() ? "libEGL.dll" : "libEGL.so.1");
            File.WriteAllText(broken, "This is not a library.");
            Check.Fails<GlesException>(() => GlesLibrary.OpenFrom(folder), "cannot be loaded", broken);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    private static void Versions()
    {
        foreach ((string text, bool isDesktop, Version version) in new[]
        {
            ("OpenGL ES 3.2 Mesa 25.2.8-0ubuntu0.24.04.1", false, new Version(3, 2)),
            ("OpenGL ES 3.0", false, new Version(3, 0)),
            ("4.6.0 NVIDIA 580.65", true, new Version(4, 6)),
            ("4.5 (Core Profile) Mesa 25.2.8", true, new Version(4, 5)),
        })
        {
            GlesFunctions gl = new FakeDriver(text, "Vendor", "Card").Load();
            Check.Same(isDesktop, gl.IsDesktop, $"The kind of \"{text}\"");
            Check.Same(version, gl.Version, $"The version of \"{text}\"");
        }

        GlesFunctions withExtensions = new FakeDriver("OpenGL ES 3.0", "Vendor", "Card", "GL_A_b", "GL_C_d").Load();
        Check.Same(["GL_A_b", "GL_C_d"], [.. withExtensions.Extensions.Order(StringComparer.Ordinal)], "The list of extensions");
    }

    private static void Flags()
    {
        GlesFunctions bare = new FakeDriver("OpenGL ES 3.0", "Vendor", "Card").Load();
        Check.That(!bare.HasRobustness && !bare.HasDebugOutput && !bare.HasEglImage && !bare.HasEglImageStorage
            && !bare.HasParallelCompile && !bare.HasTimerQueries && !bare.HasIndexedDrawBuffers && !bare.HasClipControl, "OpenGL ES 3.0 has none of the groups by itself.");
        Check.Fails<NotSupportedException>(() => bare.GetGraphicsResetStatus(), "HasRobustness");
        Check.Fails<NotSupportedException>(() => bare.ColorMaski(0, true, true, true, true), "HasIndexedDrawBuffers");
        Check.Fails<NotSupportedException>(() => bare.EGLImageTargetTexStorageEXT(GL_TEXTURE_2D, 1), "HasEglImageStorage");
        Check.Fails<NotSupportedException>(() => bare.DebugMessageInsert(0, 0, 0, 0, ""), "HasDebugOutput");

        GlesFunctions desktop = new FakeDriver("4.6.0 NVIDIA 580.65", "Vendor", "Card").Load();
        Check.That(desktop.HasRobustness && desktop.HasDebugOutput && desktop.HasTimerQueries && desktop.HasIndexedDrawBuffers && desktop.HasClipControl, "OpenGL 4.6 has these groups by itself.");
        Check.That(!desktop.HasEglImage && !desktop.HasEglImageStorage && !desktop.HasParallelCompile, "OpenGL 4.6 does not have these groups by itself.");

        // The driver names an extension and then does not have one of its commands.
        var broken = new FakeDriver("OpenGL ES 3.0", "Vendor", "Card", "GL_OES_draw_buffers_indexed");
        broken.Missing.Add("glColorMaskiOES");
        Check.That(!broken.Load().HasIndexedDrawBuffers, "A group is there only as a whole.");
    }

    private static void Endings()
    {
        AsksFor(new FakeDriver("OpenGL ES 3.2", "Vendor", "Card"), "glColorMaski", "glDebugMessageCallback", "glGetGraphicsResetStatus");
        AsksFor(new FakeDriver("OpenGL ES 3.0", "Vendor", "Card", "GL_OES_draw_buffers_indexed", "GL_EXT_draw_buffers_indexed"), "glColorMaskiOES");
        AsksFor(new FakeDriver("OpenGL ES 3.0", "Vendor", "Card", "GL_EXT_draw_buffers_indexed"), "glColorMaskiEXT");
        AsksFor(new FakeDriver("OpenGL ES 3.0", "Vendor", "Card", "GL_KHR_debug", "GL_KHR_robustness"), "glDebugMessageCallbackKHR", "glGetGraphicsResetStatusKHR", "glReadnPixelsKHR");
        AsksFor(new FakeDriver("OpenGL ES 3.0", "Vendor", "Card", "GL_EXT_robustness", "GL_EXT_disjoint_timer_query", "GL_EXT_clip_control"), "glReadnPixelsEXT", "glQueryCounterEXT", "glClipControlEXT");
        AsksFor(new FakeDriver("4.3", "Vendor", "Card", "GL_KHR_robustness"), "glGetGraphicsResetStatus", "glQueryCounter", "glColorMaski", "glDebugMessageCallback");
        AsksFor(new FakeDriver("4.3", "Vendor", "Card", "GL_ARB_robustness", "GL_ARB_clip_control", "GL_ARB_parallel_shader_compile"), "glReadnPixelsARB", "glClipControl", "glMaxShaderCompilerThreadsARB");

        static void AsksFor(FakeDriver driver, params string[] names)
        {
            driver.Load();
            string[] variants = ["", "KHR", "OES", "EXT", "ARB"];
            foreach (string name in names)
            {
                string stem = variants.Skip(1).Aggregate(name, (stem, variant) => stem.EndsWith(variant, StringComparison.Ordinal) ? stem[..^3] : stem);
                Check.Same([name], [.. variants.Select(variant => stem + variant).Where(driver.Asked.Contains)], $"The names for {stem}");
            }
        }
    }

    private static void Bounds()
    {
        FakeDriver driver = new FakeDriver("OpenGL ES 3.0", "Vendor", "Card")
            .Set<FakeDriver.GetTextureValues>("glGetTexParameteriv", (_, _, values) => Fill(values, 16));
        driver.Set<FakeDriver.GetValues>("glGetIntegerv", (name, values) =>
        {
            if (name is GL_NUM_EXTENSIONS or GL_NUM_COMPRESSED_TEXTURE_FORMATS)
                Marshal.WriteInt32(values, name == GL_NUM_EXTENSIONS ? 0 : 20);
            else if (name == GL_COMPRESSED_TEXTURE_FORMATS)
                Fill(values, 20);
            else if (name != GL_NONE)
                Fill(values, 16);
        });
        GlesFunctions gl = driver.Load();

        var values = new int[6];
        Array.Fill(values, -1);
        gl.GetIntegerv(GL_VIEWPORT, values.AsSpan(1, 4));
        Check.Same([-1, 1, 2, 3, 4, -1], values, "The span and its neighbours");
        gl.GetTexParameteriv(GL_TEXTURE_2D, GL_TEXTURE_WRAP_S, values.AsSpan(5, 1));
        Check.Same([-1, 1, 2, 3, 4, 1], values, "The span and its neighbours");

        // The driver writes nothing if something is wrong. Then the values stay as they are.
        gl.GetIntegerv(GL_NONE, values.AsSpan(1, 4));
        Check.Same([-1, 1, 2, 3, 4, 1], values, "What the driver did not write");

        // A list that is longer than any other state.
        Check.Fails<ArgumentException>(() => gl.GetIntegerv(GL_COMPRESSED_TEXTURE_FORMATS, new int[19]), "room for 20 values, not 19");
        var list = new int[21];
        gl.GetIntegerv(GL_COMPRESSED_TEXTURE_FORMATS, list);
        Check.Same([.. Enumerable.Range(1, 20), 0], list, "The list");

        static void Fill(nint values, int count)
        {
            for (int i = 0; i < count; i++)
                Marshal.WriteInt32(values, i * 4, i + 1);
        }
    }

    private static void Refused()
    {
        int count = -1;
        int length = -1;
        GlesFunctions gl = new FakeDriver("OpenGL ES 3.0", "Vendor", "Card", "GL_KHR_robustness")
            .Set<FakeDriver.SetUniform>("glUniform2fv", (_, number, _) => count = number)
            .Set<FakeDriver.ReadWithLength>("glReadnPixelsKHR", (_, _, _, _, _, _, bytes, _) => length = bytes)
            .Load();
        gl.Uniform2fv(0, [1, 2, 3, 4]);
        Check.Same(2, count, "The count of two pairs");
        Check.Fails<ArgumentException>(() => gl.Uniform2fv(0, [1, 2, 3]), "3 values", "groups of 2");
        Check.Fails<ArgumentException>(() => gl.VertexAttrib4fv(0, [1, 2, 3]), "room for 4 values, not 3");
        Check.Fails<ArgumentException>(() => gl.TexParameterfv(GL_TEXTURE_2D, GL_TEXTURE_MAX_LOD, []), "room for 1 values, not 0");
        Check.Fails<ArgumentException>(() => gl.GetActiveUniformsiv(1, [0, 1], GL_UNIFORM_TYPE, new int[1]), "belong together");
        Check.Fails<ArgumentException>(() => gl.GetUniformLocation(1, "a\0b"), "cannot contain a zero");

        // Where the driver can check the length, it learns it.
        gl.ReadPixels(0, 0, 1, 1, GL_RGBA, GL_UNSIGNED_BYTE, new byte[7]);
        Check.Same(7, length, "The length that the driver was told");
        gl = new FakeDriver("OpenGL ES 3.0", "Vendor", "Card").Set<FakeDriver.Read>("glReadPixels", (_, _, _, _, _, _, _) => length = 0).Load();
        gl.ReadPixels(0, 0, 1, 1, GL_RGBA, GL_UNSIGNED_BYTE, new byte[4]);
        Check.Same(0, length, "The call without a length");
    }
}
