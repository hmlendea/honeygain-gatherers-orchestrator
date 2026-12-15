using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace HoneyGain.Orchestrator.ArchitectureTests
{
    [TestFixture]
    public sealed class TestSourceConventionTests
    {
        [Test]
        public void FixturesShouldBeNamedAndAttributed() => Assert.That(
            TestClasses().Where(static declaration => HasTestMethods(declaration))
                .Where(static declaration => !declaration.Identifier.ValueText.EndsWith("Tests", StringComparison.Ordinal) ||
                    !HasAttribute(declaration.AttributeLists, "TestFixture"))
                .Select(static declaration => ArchitectureTestSources.Describe(declaration, "Use a Tests fixture with TestFixture.")),
            Is.Empty);

        [Test]
        public void UnitTestsShouldUseGivenWhenThenNames() => Assert.That(
            TestClasses().Where(static declaration =>
                Equals(ArchitectureTestSources.GetProjectName(declaration.SyntaxTree), "HoneyGain.Orchestrator.UnitTests"))
                .SelectMany(static declaration => declaration.Members.OfType<MethodDeclarationSyntax>())
                .Where(IsTest)
                .Where(static method => !HasGivenWhenThenName(method.Identifier.ValueText))
                .Select(static method => ArchitectureTestSources.Describe(method, "Use Given..._When..._Then... naming.")),
            Is.Empty);

        [Test]
        public void ParameterisedNUnitTestsShouldHaveAtLeastTwoCases() => Assert.That(
            TestClasses().SelectMany(static declaration => declaration.Members.OfType<MethodDeclarationSyntax>())
                .Where(static method => method.AttributeLists.SelectMany(static list => list.Attributes)
                    .Count(static attribute => IsAttribute(attribute, "TestCase")) is 1)
                .Select(static method => ArchitectureTestSources.Describe(method, "A parameterised test needs at least two cases.")),
            Is.Empty);

        [Test]
        public void DummyImplementationsShouldNotBeNestedInFixtures() => Assert.That(
            TestClasses().Where(static declaration => declaration.Parent is TypeDeclarationSyntax)
                .Select(static declaration => ArchitectureTestSources.Describe(declaration, "Extract dummy implementations to separate files.")),
            Is.Empty);

        [Test]
        public void SerializerOptionsShouldBeCachedInStaticReadonlyFields() => Assert.That(
            TestClasses().SelectMany(static declaration => declaration.DescendantNodes()
                .OfType<ObjectCreationExpressionSyntax>())
                .Where(static creation => creation.Type.ToString() is "JsonSerializerOptions")
                .Where(static creation => !creation.Ancestors().OfType<FieldDeclarationSyntax>()
                    .Any(static field => field.Modifiers.Any(SyntaxKind.StaticKeyword) &&
                        field.Modifiers.Any(SyntaxKind.ReadOnlyKeyword)))
                .Select(static creation => ArchitectureTestSources.Describe(creation, "Cache JsonSerializerOptions.")),
            Is.Empty);

        private static IEnumerable<ClassDeclarationSyntax> TestClasses() =>
            ArchitectureTestSources.Trees
                .Where(static tree => !Equals(ArchitectureTestSources.GetProjectName(tree), "HoneyGain.Orchestrator"))
                .SelectMany(static tree => tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>());

        private static bool HasTestMethods(ClassDeclarationSyntax declaration) =>
            declaration.Members.OfType<MethodDeclarationSyntax>().Any(IsTest);

        private static bool IsTest(MethodDeclarationSyntax method) =>
            HasAttribute(method.AttributeLists, "Test") || HasAttribute(method.AttributeLists, "TestCase") ||
            HasAttribute(method.AttributeLists, "TestCaseSource");

        private static bool HasAttribute(SyntaxList<AttributeListSyntax> lists, string name) =>
            lists.SelectMany(list => list.Attributes).Any(attribute => IsAttribute(attribute, name));

        private static bool IsAttribute(AttributeSyntax attribute, string name) =>
            Equals(attribute.Name.ToString(), name) || Equals(attribute.Name.ToString(), name + "Attribute");

        private static bool HasGivenWhenThenName(string name)
        {
            int whenPosition = name.IndexOf("_When", StringComparison.Ordinal);
            int thenPosition = name.IndexOf("_Then", StringComparison.Ordinal);

            return name.StartsWith("Given", StringComparison.Ordinal) && whenPosition > 5 &&
                thenPosition > whenPosition + 5 && thenPosition + 5 < name.Length;
        }
    }
}
