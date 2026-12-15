using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

using NUnit.Framework;

namespace HoneyGain.Orchestrator.ArchitectureTests
{
    [TestFixture]
    public sealed class ExtendedProjectConventionTests
    {
        private static readonly string[] AllProjectNames =
        [
            "HoneyGain.Orchestrator",
            "HoneyGain.Orchestrator.ArchitectureTests",
            "HoneyGain.Orchestrator.IntegrationTests",
            "HoneyGain.Orchestrator.UnitTests"
        ];

        private static readonly string[] TestProjectNames =
        [
            "HoneyGain.Orchestrator.ArchitectureTests",
            "HoneyGain.Orchestrator.IntegrationTests",
            "HoneyGain.Orchestrator.UnitTests"
        ];

        [Test]
        public void AllProjectsShouldUseNet10OrNewer() => Assert.That(
            AllProjectNames.SelectMany(FindUnsupportedTargetFrameworkViolations),
            Is.Empty);

        [Test]
        public void AllProjectsShouldDisableImplicitUsingsAndEnableNullable() => Assert.That(
            AllProjectNames.SelectMany(FindRequiredPropertyViolations),
            Is.Empty);

        [Test]
        public void TestProjectsShouldDeclareTestFlags() => Assert.That(
            TestProjectNames.SelectMany(FindTestFlagViolations),
            Is.Empty);

        [Test]
        public void ProductionProjectShouldNotBeATestProject() => Assert.That(
            LoadProject("HoneyGain.Orchestrator").Descendants("IsTestProject")
                .Any(element => Equals(element.Value, "true")),
            Is.False);

        [Test]
        public void PackageReferencesShouldBeAlphabetical() => Assert.That(
            AllProjectNames.Where(HasUnsortedPackages),
            Is.Empty);

        [Test]
        public void PackageReferencesShouldNotDuplicate() => Assert.That(
            AllProjectNames.SelectMany(FindDuplicatePackageViolations),
            Is.Empty);

        [Test]
        public void ProjectReferencesShouldUseRelativePaths() => Assert.That(
            AllProjectNames.SelectMany(FindAbsoluteProjectReferenceViolations),
            Is.Empty);

        [Test]
        public void ProductionProjectShouldNotReferenceTestProjects() => Assert.That(
            LoadProject("HoneyGain.Orchestrator").Descendants("ProjectReference")
                .Select(element => (string)element.Attribute("Include")!)
                .Where(path => TestProjectNames.Any(name => path.Contains(name, StringComparison.Ordinal))),
            Is.Empty);

        [Test]
        public void TestProjectsShouldReferenceProductionProject() => Assert.That(
            TestProjectNames.Where(name => !LoadProject(name).Descendants("ProjectReference")
                .Any(element => ((string)element.Attribute("Include")!)
                    .Contains("HoneyGain.Orchestrator.csproj", StringComparison.Ordinal))),
            Is.Empty);

        [Test]
        public void UnitTestsShouldReferenceMoqOrNotUseXunit() => Assert.That(
            LoadProject("HoneyGain.Orchestrator.UnitTests").Descendants("PackageReference")
                .Select(element => (string)element.Attribute("Include")!)
                .Where(name => string.Equals(name, "xunit", StringComparison.OrdinalIgnoreCase)),
            Is.Empty);

        [Test]
        public void ProjectsShouldNotUseXunit() => Assert.That(
            AllProjectNames.SelectMany(name => LoadProject(name).Descendants("PackageReference")
                .Select(element => (string)element.Attribute("Include")!)
                .Where(package => package.Contains("xunit", StringComparison.OrdinalIgnoreCase))
                .Select(package => $"{name}: {package}")),
            Is.Empty);

        [Test]
        public void ProjectsShouldUseNUnit() => Assert.That(
            TestProjectNames.Where(name => !LoadProject(name).Descendants("PackageReference")
                .Any(element => Equals((string)element.Attribute("Include")!, "NUnit"))),
            Is.Empty);

        [Test]
        public void ProjectFilesShouldExistForEveryDeclaredProject() => Assert.That(
            AllProjectNames.Where(name => !File.Exists(Path.Combine(
                ArchitectureTestSources.RootDirectory, name, $"{name}.csproj"))),
            Is.Empty);

        [Test]
        public void SolutionShouldPreferSlnxOverSln() => Assert.That(
            Directory.GetFiles(ArchitectureTestSources.RootDirectory, "*.sln"),
            Is.Empty);

        [Test]
        public void SolutionProjectsShouldExistOnDisk() => Assert.That(
            LoadSolution().Elements()
                .Select(element => (string)element.Attribute("Path")!)
                .Where(path => !File.Exists(Path.Combine(ArchitectureTestSources.RootDirectory, path))),
            Is.Empty);

        [Test]
        public void SolutionShouldListMainProjectFirst() => Assert.That(
            LoadSolution().Elements().First().Attribute("Path")?.Value,
            Is.EqualTo("HoneyGain.Orchestrator/HoneyGain.Orchestrator.csproj"));

        [Test]
        public void SolutionTestProjectsShouldBeAlphabetical() => Assert.That(
            LoadSolution().Elements()
                .Select(element => (string)element.Attribute("Path")!)
                .Where(path => path.Contains("Tests", StringComparison.Ordinal))
                .ToArray(),
            Is.EqualTo(LoadSolution().Elements()
                .Select(element => (string)element.Attribute("Path")!)
                .Where(path => path.Contains("Tests", StringComparison.Ordinal))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToArray()));

        [Test]
        public void AppSettingsShouldUseCamelCaseKeys() => Assert.That(
            FindNonCamelCaseAppSettingsKeys(
                Path.Combine(
                    ArchitectureTestSources.RootDirectory,
                    "HoneyGain.Orchestrator",
                    "appsettings.json")),
            Is.Empty);

        [Test]
        public void AppSettingsShouldNotContainHardcodedSecrets() => Assert.That(
            FindHardcodedSecretViolations(
                Path.Combine(
                    ArchitectureTestSources.RootDirectory,
                    "HoneyGain.Orchestrator",
                    "appsettings.json")),
            Is.Empty);

        [Test]
        public void AppSettingsShouldContainSecurityAndDataStoreSections() => Assert.That(
            new[] { "securitySettings", "dataStoreSettings" }
                .Where(section => !File.ReadAllText(Path.Combine(
                    ArchitectureTestSources.RootDirectory,
                    "HoneyGain.Orchestrator",
                    "appsettings.json")).Contains(section, StringComparison.Ordinal)),
            Is.Empty);

        [Test]
        public void ProjectsShouldNotExposeInternals() => Assert.That(
            AllProjectNames.SelectMany(FindInternalsVisibleToViolations),
            Is.Empty);

        private static XDocument LoadProject(string projectName) => XDocument.Load(
            Path.Combine(
                ArchitectureTestSources.RootDirectory,
                projectName,
                $"{projectName}.csproj"));

        private static XElement LoadSolution() =>
            XDocument.Load(Path.Combine(
                ArchitectureTestSources.RootDirectory,
                "HoneyGain.Orchestrator.slnx")).Root!;

        private static IEnumerable<string> FindUnsupportedTargetFrameworkViolations(string projectName)
        {
            XElement[] frameworks = LoadProject(projectName).Descendants()
                .Where(element => element.Name.LocalName is "TargetFramework" or "TargetFrameworks")
                .ToArray();

            if (frameworks.Length is 0 ||
                frameworks.SelectMany(element => element.Value.Split(';'))
                    .Any(framework => !IsSupportedFramework(framework)))
            {
                yield return $"{projectName}: Target .NET 10.0 or newer.";
            }
        }

        private static IEnumerable<string> FindRequiredPropertyViolations(string projectName)
        {
            XDocument project = LoadProject(projectName);
            string[] names = ["ImplicitUsings", "LangVersion", "Nullable"];
            string[] expectedValues = ["disable", "latest", "enable"];

            for (int index = 0; index < names.Length; index += 1)
            {
                string name = names[index];
                string expected = expectedValues[index];

                if (!project.Descendants(name).Any(element => Equals(element.Value, expected)))
                {
                    yield return $"{projectName}: Declare {name}={expected}.";
                }
            }
        }

        private static IEnumerable<string> FindTestFlagViolations(string projectName)
        {
            XDocument project = LoadProject(projectName);

            foreach (string name in new[] { "IsTestProject", "ExcludeFromCodeCoverage" })
            {
                if (!project.Descendants(name).Any(element => Equals(element.Value, "true")))
                {
                    yield return $"{projectName}: Declare {name}=true.";
                }
            }
        }

        private static bool HasUnsortedPackages(string projectName)
        {
            string[] packages = LoadProject(projectName).Descendants("PackageReference")
                .Select(element => (string)element.Attribute("Include")!)
                .ToArray();

            return !packages.SequenceEqual(packages.OrderBy(name => name, StringComparer.OrdinalIgnoreCase));
        }

        private static IEnumerable<string> FindDuplicatePackageViolations(string projectName)
        {
            string[] packages = LoadProject(projectName).Descendants("PackageReference")
                .Select(element => (string)element.Attribute("Include")!)
                .ToArray();

            foreach (string duplicate in packages
                .GroupBy(name => name, StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key))
            {
                yield return $"{projectName}: Duplicate package {duplicate}.";
            }
        }

        private static IEnumerable<string> FindAbsoluteProjectReferenceViolations(string projectName)
        {
            foreach (XElement reference in LoadProject(projectName).Descendants("ProjectReference"))
            {
                string path = (string)reference.Attribute("Include")!;

                if (Path.IsPathRooted(path))
                {
                    yield return $"{projectName}: Use a relative project reference.";
                }
            }
        }

        private static IEnumerable<string> FindInternalsVisibleToViolations(string projectName)
        {
            XDocument project = LoadProject(projectName);

            if (project.Descendants("InternalsVisibleTo").Any())
            {
                yield return $"{projectName}: Do not expose internals.";
            }
        }

        private static IEnumerable<string> FindNonCamelCaseAppSettingsKeys(string path)
        {
            using System.Text.Json.JsonDocument document =
                System.Text.Json.JsonDocument.Parse(File.ReadAllText(path));

            foreach (System.Text.Json.JsonProperty section in document.RootElement.EnumerateObject())
            {
                if (section.Name is not ("securitySettings" or "dataStoreSettings") ||
                    section.Value.ValueKind is not System.Text.Json.JsonValueKind.Object)
                {
                    continue;
                }

                foreach (System.Text.Json.JsonProperty key in section.Value.EnumerateObject())
                {
                    if (key.Name.Length is 0 || !char.IsLower(key.Name[0]))
                    {
                        yield return $"{path}: Key {key.Name} must be camelCase.";
                    }
                }
            }
        }

        private static IEnumerable<string> FindHardcodedSecretViolations(string path)
        {
            string text = File.ReadAllText(path);

            foreach (string secretKey in new[] { "administratorApiKey", "userApiKey" })
            {
                int position = text.IndexOf(secretKey, StringComparison.Ordinal);

                if (position < 0)
                {
                    continue;
                }

                string snippet = text.Substring(position, Math.Min(120, text.Length - position));

                if (!snippet.Contains("[[", StringComparison.Ordinal) &&
                    !snippet.Contains("change", StringComparison.OrdinalIgnoreCase))
                {
                    yield return $"{path}: {secretKey} must use a placeholder, not a hardcoded secret.";
                }
            }
        }

        private static bool IsSupportedFramework(string framework)
        {
            if (!framework.StartsWith("net", StringComparison.Ordinal))
            {
                return false;
            }

            string version = framework.Substring(3).Split('-')[0];

            return Version.TryParse(version, out Version? parsed) && parsed.Major >= 10;
        }
    }
}
