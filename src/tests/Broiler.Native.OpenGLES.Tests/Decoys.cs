using System;
using System.IO;
using System.Linq;

namespace Broiler.Native.OpenGLES.Tests;

/// <summary>
/// Libraries that somebody has planted: real ones under a false name, in all the places where a system could
/// look for a library before it looks in its own folder. They would be loaded if they were found.
/// </summary>
internal static class Decoys
{
    /// <summary>
    /// Runs something while decoys lie in the current folder, on the PATH and next to the application.
    /// </summary>
    /// <param name="names">The names of the libraries that the decoys pretend to be.</param>
    public static void With(string[] names, Action run)
    {
        string library = OperatingSystem.IsWindows() ? Path.Combine(Environment.SystemDirectory, "version.dll") : SystemLibrary();
        string folder = Directory.CreateTempSubdirectory("broiler-decoys-").FullName;
        string[] decoys = [.. names.SelectMany(name => new[] { Path.Combine(folder, name), Path.Combine(AppContext.BaseDirectory, name) })];
        string before = Environment.CurrentDirectory;
        string? path = Environment.GetEnvironmentVariable("PATH");
        try
        {
            foreach (string decoy in decoys)
                File.Copy(library, decoy, overwrite: true);
            Environment.CurrentDirectory = folder;
            Environment.SetEnvironmentVariable("PATH", folder + Path.PathSeparator + path);
            run();
        }
        finally
        {
            Environment.CurrentDirectory = before;
            Environment.SetEnvironmentVariable("PATH", path);
            foreach (string decoy in decoys)
                File.Delete(decoy);
            Directory.Delete(folder);
        }
    }

    /// <summary>A small library that every program on Linux has loaded.</summary>
    private static string SystemLibrary() => File.ReadLines("/proc/self/maps").Select(line => line[(line.LastIndexOf(' ') + 1)..])
        .First(path => Path.GetFileName(path).StartsWith("libm.so", StringComparison.Ordinal) || Path.GetFileName(path).StartsWith("libm-", StringComparison.Ordinal));
}
