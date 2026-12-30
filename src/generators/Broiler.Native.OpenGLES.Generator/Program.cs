// SPDX-FileCopyrightText: 2026 Broiler Platform contributors
// SPDX-License-Identifier: Apache-2.0
//
// HAIRS Code Assurance
// --------------------
// Relevant units:   3
// Annotated:        3/3
// Exempt:           0
// Human-reviewed:   0/3
// IP risk:          Low
// Security risk:    Low
// Criteria:         0/0
// Resource impact:  1/10 max
// Unverified:       3
//
// GENERATED - DO NOT EDIT MANUALLY

using System;
using System.IO;
using System.Linq;

namespace Broiler.Native.OpenGLES.Generator;

/// <summary>
/// Writes the generated files of Broiler.Native.OpenGLES, or says with <c>--check</c> whether they are
/// what it would write.
/// </summary>
// Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=D26BF0
// Hairs-Human:        PENDING
internal static class Program
{
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=8D7AD6
    // Hairs-Human:        PENDING
    private static int Main(string[] arguments)
    {
        bool isCheck = arguments is ["--check"];
        if (arguments.Length > 0 && !isCheck)
        {
            Console.Error.WriteLine("usage: Broiler.Native.OpenGLES.Generator [--check]");
            return 2;
        }

        string root = FindRoot();
        string registryPath = Path.Combine(root, "artifacts", "registry", "gl.xml");
        if (!File.Exists(registryPath))
        {
            Console.Error.WriteLine($"{registryPath} is missing. Run: node eng/fetch-gl-registry.mjs");
            return 2;
        }

        try
        {
            using FileStream registry = File.OpenRead(registryPath);
            using FileStream list = File.OpenRead(Path.Combine(root, "src", "generators", "Broiler.Native.OpenGLES.Generator", "commands.json"));
            string directory = Path.Combine(root, "src", "Broiler.Native.OpenGLES", "Generated");
            int different = 0;
            foreach ((string name, string text) in new FileWriter(new Registry(registry), new CommandList(list)).Write().ToArray())
            {
                string path = Path.Combine(directory, name);

                // Git may have given the file the line endings of this system.
                if (File.Exists(path) && File.ReadAllText(path).ReplaceLineEndings("\n") == text)
                    continue;
                different++;
                Console.WriteLine(isCheck ? $"{path} is not what the generator writes." : $"{path} has been written.");
                if (!isCheck)
                    File.WriteAllText(path, text);
            }

            if (different == 0)
                Console.WriteLine("The generated files are up to date.");
            return isCheck && different > 0 ? 1 : 0;
        }
        catch (GeneratorException exception)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }
    }

    /// <summary>The folder with the solution, from the current one upwards.</summary>
    // Hairs-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; CS=9; CL=2; Fingerprint=B619D6
    // Hairs-Human:        PENDING
    private static string FindRoot()
    {
        for (string? directory = Directory.GetCurrentDirectory(); directory is not null; directory = Path.GetDirectoryName(directory))
        {
            if (File.Exists(Path.Combine(directory, "Broiler.Native.slnx")))
                return directory;
        }

        throw new InvalidOperationException("Run this inside the repository.");
    }
}
