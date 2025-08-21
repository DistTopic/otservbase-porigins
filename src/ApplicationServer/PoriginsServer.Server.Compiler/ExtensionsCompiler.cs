using System.IO;
using System.Linq;
using PoriginsServer.Server.Compiler.Compilers;

namespace PoriginsServer.Server.Compiler;

public static class ExtensionsCompiler
{
    /// <summary>
    ///     Compiles all C# files in Extensions folder
    /// </summary>
    /// <param name="basePath"></param>
    /// <param name="extensionsFolder"></param>
    /// <returns>Number of files</returns>
    public static int Compile(string basePath, string extensionsFolder)
    {
        var sourcesPath = Path.Combine(basePath, extensionsFolder);

        // Check if the folder exists and is really a directory (following Canary's approach)
        if (!Directory.Exists(sourcesPath))
        {
            // Return 0 files compiled if directory doesn't exist
            return 0;
        }

        var files = Directory.GetFiles(sourcesPath, "*.cs", new EnumerationOptions
        {
            AttributesToSkip = FileAttributes.Temporary,
            IgnoreInaccessible = true,
            RecurseSubdirectories = true
        }).AsParallel().Where(file => !file.Contains("\\bin\\") && !file.Contains("\\obj\\"));

        var sources = files.Select(file => new Source(file, File.ReadAllText(file))).ToArray();
        var sourceCodes = sources.Select(x => x.Code).ToArray();

        // If no sources found, return 0 compiled files
        if (sources.Length == 0)
        {
            return 0;
        }

        if (ExtensionsMetadata.SameHash(sourceCodes) &&
            !string.IsNullOrWhiteSpace(ExtensionsMetadata.Metadata?.AssemblyName))
        {
            ExtensionsAssembly.LoadFromDll(ExtensionsMetadata.Metadata.AssemblyName);
            return sourceCodes.Length;
        }

        var (assemblyLoaded, assemblyStream, symbolsStream) = CSharpCompiler.Compile(sources);

        ExtensionsMetadata.Save(assemblyLoaded, sources.Select(x => x.Code).ToArray());
        ExtensionsAssembly.Save(assemblyLoaded, assemblyStream, symbolsStream);

        return sources.Length;
    }
}