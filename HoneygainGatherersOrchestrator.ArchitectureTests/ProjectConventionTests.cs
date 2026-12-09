using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

using NUnit.Framework;

namespace HoneygainGatherersOrchestrator.ArchitectureTests
{
    [TestFixture]
    public sealed class ProjectConventionTests
    {
        [Test]
        public void ProjectsShouldDeclareRequiredBuildProperties() => Assert.That(
            ArchitectureTestSources.ProjectNames.SelectMany(FindPropertyViolations),
            Is.Empty);

        [Test]
        public void PackagesShouldBeAlphabeticallyOrdered() => Assert.That(
            ArchitectureTestSources.ProjectNames.Where(HasUnsortedPackages),
            Is.Empty);

        [Test]
        public void ProductionProjectsShouldNotReferenceTestsOrExposeInternals() => Assert.That(
            ArchitectureTestSources.ProductionAssemblyNames.SelectMany(FindProductionReferenceViolations),
            Is.Empty);

        [Test]
        public void SolutionShouldContainTheExplicitProjectInventoryInOrder()
        {
            string path = Path.Combine(ArchitectureTestSources.RootDirectory, "HoneygainGatherersOrchestrator.slnx");
            XDocument solution = XDocument.Load(path);
            XElement root = solution.Root!;
            string[] expected = ArchitectureTestSources.ProjectNames
                .Select(name => $"{name}/{name}.csproj").ToArray();

            Assert.Multiple(() =>
            {
                Assert.That(solution.Declaration, Is.Null, "The solution must not have an XML declaration.");
                Assert.That(root.Name.LocalName, Is.EqualTo("Solution"));
                Assert.That(root.Attributes(), Is.Empty);
                Assert.That(root.Elements().All(element => Equals(element.Name.LocalName, "Project")));
                Assert.That(
                    root.Elements().Select(element => (string?)element.Attribute("Path")),
                    Is.EqualTo(expected));
                Assert.That(
                    root.Elements().All(element => element.Attributes().Count() is 1 &&
                        element.Attribute("Path") is not null && !element.HasElements),
                    "Project elements must contain only a Path attribute.");
            });
        }

        private static XDocument LoadProject(string projectName) => XDocument.Load(
            Path.Combine(ArchitectureTestSources.RootDirectory, projectName, $"{projectName}.csproj"));

        private static IEnumerable<string> FindPropertyViolations(string projectName)
        {
            XDocument project = LoadProject(projectName);
            string[] names = ["ImplicitUsings", "LangVersion", "IsPackable", "Nullable"];
            string[] values = ["disable", "latest", "false", "enable"];

            foreach (string name in names)
            {
                string expected = values[Array.IndexOf(names, name)];
                XElement[] declarations = project.Descendants(name).ToArray();

                if (declarations.Length is 0 || declarations.Any(element => !Equals(element.Value, expected)))
                {
                    yield return $"{projectName}: Declare {name}={expected} in every configuration.";
                }
            }

            XElement[] frameworks = project.Descendants()
                .Where(element => element.Name.LocalName is "TargetFramework" or "TargetFrameworks").ToArray();

            if (frameworks.Length is 0 || frameworks.SelectMany(element => element.Value.Split(';'))
                .Any(framework => !IsSupportedFramework(framework)))
            {
                yield return $"{projectName}: Target .NET 10.0 or newer.";
            }

            if (!Equals(projectName, "HoneygainGatherersOrchestrator"))
            {
                string[] testProperties = ["IsTestProject", "ExcludeFromCodeCoverage"];

                foreach (string name in testProperties)
                {
                    if (!project.Descendants(name).Any(element => Equals(element.Value, "true")))
                    {
                        yield return $"{projectName}: Declare {name}=true.";
                    }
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

        private static bool HasUnsortedPackages(string projectName)
        {
            string[] packages = LoadProject(projectName).Descendants("PackageReference")
                .Select(element => (string)element.Attribute("Include")!).ToArray();

            return !packages.SequenceEqual(packages.OrderBy(name => name, StringComparer.OrdinalIgnoreCase));
        }

        private static IEnumerable<string> FindProductionReferenceViolations(string projectName)
        {
            XDocument project = LoadProject(projectName);

            foreach (XElement reference in project.Descendants("ProjectReference"))
            {
                string target = Path.GetFileNameWithoutExtension((string)reference.Attribute("Include")!);

                if (!ArchitectureTestSources.ProductionAssemblyNames.Contains(target, StringComparer.Ordinal))
                {
                    yield return $"{projectName}: Unexpected production project dependency {target}.";
                }
            }

            if (project.Descendants("InternalsVisibleTo").Any() ||
                project.Descendants("AssemblyAttribute").Any(element =>
                    ((string?)element.Attribute("Include"))?.Contains("InternalsVisibleTo", StringComparison.Ordinal) is true))
            {
                yield return $"{projectName}: Do not expose internals for tests.";
            }
        }
    }
}
