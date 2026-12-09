using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace HoneygainGatherersOrchestrator.ArchitectureTests
{
    internal static class ArchitectureTestSources
    {
        internal static string RootDirectory { get; } = FindRootDirectory();

        internal static IEnumerable<string> ProjectNames =>
        [
            "HoneygainGatherersOrchestrator",
            "HoneygainGatherersOrchestrator.ArchitectureTests",
            "HoneygainGatherersOrchestrator.IntegrationTests",
            "HoneygainGatherersOrchestrator.UnitTests"
        ];

        internal static IEnumerable<SyntaxTree> Trees { get; } = LoadTrees().ToArray();

        internal static IEnumerable<string> ProductionAssemblyNames => ["HoneygainGatherersOrchestrator"];

        internal static IEnumerable<SyntaxTree> ProductionTrees =>
            Trees.Where(tree => Equals(GetProjectName(tree), "HoneygainGatherersOrchestrator"));

        internal static string GetProjectName(SyntaxTree tree) =>
            Path.GetRelativePath(RootDirectory, tree.FilePath).Split(Path.DirectorySeparatorChar)[0];

        internal static string Describe(SyntaxNode node, string reason)
        {
            FileLinePositionSpan location = node.GetLocation().GetLineSpan();

            return $"{Path.GetRelativePath(RootDirectory, location.Path)}:" +
                $"{location.StartLinePosition.Line + 1}: {reason}";
        }

        internal static CSharpCompilation BuildCompilation(string projectName)
        {
            string[] assemblyPaths = Directory.GetFiles(AppContext.BaseDirectory, "*.dll");
            string? platformAssemblies = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string;
            ArgumentException.ThrowIfNullOrWhiteSpace(platformAssemblies);
            IEnumerable<MetadataReference> references = assemblyPaths
                .Concat(platformAssemblies.Split(Path.PathSeparator))
                .Distinct(StringComparer.Ordinal)
                .Where(path => !ProjectNames.Contains(Path.GetFileNameWithoutExtension(path), StringComparer.Ordinal))
                .Select(path => MetadataReference.CreateFromFile(path));

            return CSharpCompilation.Create(
                projectName,
                Trees.Where(tree => Equals(GetProjectName(tree), projectName)),
                references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        }

        private static string FindRootDirectory()
        {
            DirectoryInfo? directory = new(AppContext.BaseDirectory);

            while (directory is not null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "HoneygainGatherersOrchestrator.slnx")))
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }

            throw new DirectoryNotFoundException("Architecture tests require the repository source tree.");
        }

        private static IEnumerable<SyntaxTree> LoadTrees()
        {
            foreach (string projectName in ProjectNames)
            {
                string projectDirectory = Path.Combine(RootDirectory, projectName);
                string[] paths = Directory.GetFiles(projectDirectory, "*.cs", SearchOption.AllDirectories)
                    .Where(IsHandwrittenSource)
                    .OrderBy(path => path, StringComparer.Ordinal)
                    .ToArray();

                if (paths.Length is 0)
                {
                    throw new InvalidOperationException($"No handwritten C# sources found in {projectName}.");
                }

                foreach (string path in paths)
                {
                    yield return CSharpSyntaxTree.ParseText(
                        File.ReadAllText(path),
                        new CSharpParseOptions(LanguageVersion.Preview),
                        path);
                }
            }
        }

        private static bool IsHandwrittenSource(string path)
        {
            IEnumerable<string> segments = Path.GetRelativePath(RootDirectory, path)
                .Split(Path.DirectorySeparatorChar);

            return !segments.Any(segment => segment is "bin" or "obj") &&
                !path.EndsWith(".g.cs", StringComparison.Ordinal) &&
                !path.EndsWith(".generated.cs", StringComparison.Ordinal);
        }
    }
}
