using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace HoneygainGatherersOrchestrator.ArchitectureTests
{
    [TestFixture]
    public sealed class TestSourceConventionTests
    {
        [Test]
        public void FixturesShouldBeNamedAndAttributed() => Assert.That(
            TestClasses().Where(declaration => HasTestMethods(declaration))
                .Where(declaration => !declaration.Identifier.ValueText.EndsWith("Tests", StringComparison.Ordinal) ||
                    !HasAttribute(declaration.AttributeLists, "TestFixture"))
                .Select(declaration => ArchitectureTestSources.Describe(declaration, "Use a Tests fixture with TestFixture.")),
            Is.Empty);

        [Test]
        public void UnitTestsShouldUseGivenWhenThenNames() => Assert.That(
            TestClasses().Where(declaration =>
                Equals(ArchitectureTestSources.GetProjectName(declaration.SyntaxTree), "HoneygainGatherersOrchestrator.UnitTests"))
                .SelectMany(declaration => declaration.Members.OfType<MethodDeclarationSyntax>())
                .Where(IsTest)
                .Where(method => !HasGivenWhenThenName(method.Identifier.ValueText))
                .Select(method => ArchitectureTestSources.Describe(method, "Use Given..._When..._Then... naming.")),
            Is.Empty);

        [Test]
        public void ParameterisedNUnitTestsShouldHaveAtLeastTwoCases() => Assert.That(
            TestClasses().SelectMany(declaration => declaration.Members.OfType<MethodDeclarationSyntax>())
                .Where(method => method.AttributeLists.SelectMany(list => list.Attributes)
                    .Count(attribute => IsAttribute(attribute, "TestCase")) is 1)
                .Select(method => ArchitectureTestSources.Describe(method, "A parameterised test needs at least two cases.")),
            Is.Empty);

        [Test]
        public void DummyImplementationsShouldNotBeNestedInFixtures() => Assert.That(
            TestClasses().Where(declaration => declaration.Parent is TypeDeclarationSyntax)
                .Select(declaration => ArchitectureTestSources.Describe(declaration, "Extract dummy implementations to separate files.")),
            Is.Empty);

        [Test]
        public void SerializerOptionsShouldBeCachedInStaticReadonlyFields() => Assert.That(
            TestClasses().SelectMany(declaration => declaration.DescendantNodes()
                .OfType<ObjectCreationExpressionSyntax>())
                .Where(creation => creation.Type.ToString() is "JsonSerializerOptions")
                .Where(creation => !creation.Ancestors().OfType<FieldDeclarationSyntax>()
                    .Any(field => field.Modifiers.Any(SyntaxKind.StaticKeyword) &&
                        field.Modifiers.Any(SyntaxKind.ReadOnlyKeyword)))
                .Select(creation => ArchitectureTestSources.Describe(creation, "Cache JsonSerializerOptions.")),
            Is.Empty);

        private static IEnumerable<ClassDeclarationSyntax> TestClasses() =>
            ArchitectureTestSources.Trees
                .Where(tree => !Equals(ArchitectureTestSources.GetProjectName(tree), "HoneygainGatherersOrchestrator"))
                .SelectMany(tree => tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>());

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
