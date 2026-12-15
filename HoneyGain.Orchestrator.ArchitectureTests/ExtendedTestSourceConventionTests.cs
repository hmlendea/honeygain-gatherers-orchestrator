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
    public sealed class ExtendedTestSourceConventionTests
    {
        private static readonly string[] ForbiddenFixtureNames =
        [
            "AdditionalApiTests", "ExtraTests", "MiscellaneousTests", "CommonApiTests"
        ];

        [Test]
        public void TestClassesShouldNotUseCatchAllNames() => Assert.That(
            TestClasses()
                .Where(declaration => ForbiddenFixtureNames.Contains(declaration.Identifier.ValueText))
                .Select(declaration => ArchitectureTestHelpers.Describe(declaration, "Use a subject-based fixture name.")),
            Is.Empty);

        [Test]
        public void TestClassesShouldEndWithTests() => Assert.That(
            TestClasses()
                .Where(declaration => declaration.Members.OfType<MethodDeclarationSyntax>().Any(ArchitectureTestHelpers.IsTestMethod))
                .Where(declaration => !declaration.Identifier.ValueText.EndsWith("Tests", StringComparison.Ordinal))
                .Select(declaration => ArchitectureTestHelpers.Describe(declaration, "Test fixtures must end with Tests.")),
            Is.Empty);

        [Test]
        public void TestFixturesShouldHaveTestFixtureAttribute() => Assert.That(
            TestClasses()
                .Where(declaration => declaration.Members.OfType<MethodDeclarationSyntax>().Any(ArchitectureTestHelpers.IsTestMethod))
                .Where(declaration => !ArchitectureTestHelpers.HasAttribute(declaration.AttributeLists, "TestFixture"))
                .Select(declaration => ArchitectureTestHelpers.Describe(declaration, "Declare TestFixture.")),
            Is.Empty);

        [Test]
        public void TestMethodsShouldNotBeIgnored() => Assert.That(
            TestMethods()
                .Where(method => ArchitectureTestHelpers.HasAttribute(method.AttributeLists, "Ignore"))
                .Select(method => ArchitectureTestHelpers.Describe(method, "Do not ignore tests.")),
            Is.Empty);

        [Test]
        public void TestMethodsShouldNotUseAssertPassOrAssertIgnore() => Assert.That(
            ArchitectureTestHelpers.TestNodesOfType<InvocationExpressionSyntax>()
                .Where(invocation => invocation.Expression.ToString().StartsWith("Assert.Pass", StringComparison.Ordinal) ||
                    invocation.Expression.ToString().StartsWith("Assert.Ignore", StringComparison.Ordinal) ||
                    invocation.Expression.ToString().StartsWith("Assert.Inconclusive", StringComparison.Ordinal))
                .Select(invocation => ArchitectureTestHelpers.Describe(invocation, "Do not use Assert.Pass, Ignore or Inconclusive.")),
            Is.Empty);

        [Test]
        public void UnitTestsShouldUseAssertThatConstraintModel() => Assert.That(
            UnitTestNodes().OfType<InvocationExpressionSyntax>()
                .Where(invocation => invocation.Expression.ToString().StartsWith("ClassicAssert", StringComparison.Ordinal) ||
                    invocation.Expression.ToString().StartsWith("Assert.AreEqual", StringComparison.Ordinal) ||
                    invocation.Expression.ToString().StartsWith("Assert.IsTrue", StringComparison.Ordinal) ||
                    invocation.Expression.ToString().StartsWith("Assert.IsFalse", StringComparison.Ordinal) ||
                    invocation.Expression.ToString().StartsWith("Assert.IsNotNull", StringComparison.Ordinal) ||
                    invocation.Expression.ToString().StartsWith("Assert.IsNull", StringComparison.Ordinal))
                .Select(invocation => ArchitectureTestHelpers.Describe(invocation, "Use Assert.That constraint model.")),
            Is.Empty);

        [Test]
        public void UnitTestsShouldNotUseReflectionToTestNonPublicCode() => Assert.That(
            UnitTestNodes().OfType<MemberAccessExpressionSyntax>()
                .Where(access => Equals(access.Name.Identifier.ValueText, "BindingFlags"))
                .Select(access => ArchitectureTestHelpers.Describe(access, "Do not use reflection for non-public code.")),
            Is.Empty);

        [Test]
        public void UnitTestsShouldNotDependOnMachineState() => Assert.That(
            UnitTestNodes().OfType<MemberAccessExpressionSyntax>()
                .Where(access => access.Name.Identifier.ValueText is
                    "MachineName" or "UserName" or "GetEnvironmentVariable" or "CurrentDirectory")
                .Select(access => ArchitectureTestHelpers.Describe(access, "Unit tests must be machine-agnostic.")),
            Is.Empty);

        [Test]
        public void UnitTestsShouldNotUseConsoleApis() => Assert.That(
            UnitTestNodes().OfType<MemberAccessExpressionSyntax>()
                .Where(access => access.Expression.ToString() is "Console" or "System.Console")
                .Select(access => ArchitectureTestHelpers.Describe(access, "Unit tests must not assume a console host.")),
            Is.Empty);

        [Test]
        public void UnitTestsShouldNotReadClockDirectly() => Assert.That(
            UnitTestNodes().OfType<MemberAccessExpressionSyntax>()
                .Where(access => access.Expression.ToString() is "DateTime" or "System.DateTime" or
                    "DateTimeOffset" or "System.DateTimeOffset")
                .Where(access => access.Name.Identifier.ValueText is "Now" or "Today")
                .Select(access => ArchitectureTestHelpers.Describe(access, "Inject TimeProvider instead of reading the clock.")),
            Is.Empty);

        [Test]
        public void FixtureDataHelpersShouldBeAtClassBottom() => Assert.That(
            UnitAndIntegrationTestClasses().SelectMany(FindMisplacedBuildHelpers),
            Is.Empty);

        [Test]
        public void FixtureDataHelpersShouldBePrivate() => Assert.That(
            UnitAndIntegrationTestClasses()
                .SelectMany(declaration => declaration.Members.OfType<MethodDeclarationSyntax>())
                .Where(method => method.Identifier.ValueText.StartsWith("Build", StringComparison.Ordinal))
                .Where(method => !method.Modifiers.Any(SyntaxKind.PrivateKeyword))
                .Select(method => ArchitectureTestHelpers.Describe(method, "Build helpers must be private.")),
            Is.Empty);

        [Test]
        public void TestFixturesShouldNotContainCommentBanners() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.Trees.Where(tree => !Equals(
                    ArchitectureTestSources.GetProjectName(tree),
                    "HoneyGain.Orchestrator")),
                static line =>
                {
                    string trimmed = line.TrimStart();
                    return trimmed.StartsWith("//", StringComparison.Ordinal) &&
                        trimmed.Contains("===", StringComparison.Ordinal);
                },
                "Do not use comment banners in test fixtures."),
            Is.Empty);

        [Test]
        public void SetupMethodsShouldBeNamedSetUpWhenPresent() => Assert.That(
            TestClasses()
                .SelectMany(declaration => declaration.Members.OfType<MethodDeclarationSyntax>())
                .Where(method => ArchitectureTestHelpers.HasAttribute(method.AttributeLists, "SetUp"))
                .Where(method => !Equals(method.Identifier.ValueText, "SetUp"))
                .Select(method => ArchitectureTestHelpers.Describe(method, "Name setup methods SetUp.")),
            Is.Empty);

        [Test]
        public void IntegrationTestsShouldBeInIntegrationProjectOnly() => Assert.That(
            ArchitectureTestHelpers.TreesForProject("HoneyGain.Orchestrator.UnitTests")
                .SelectMany(FindIntegrationProjectViolations),
            Is.Empty);

        [Test]
        public void IntegrationFixturesShouldAssertStatusCodes() => Assert.That(
            IntegrationTestMethods()
                .Where(method => !HasStatusAssertion(method))
                .Select(method => ArchitectureTestHelpers.Describe(method, "Assert the HTTP status code.")),
            Is.Empty);

        [Test]
        public void IntegrationTestsShouldNotUseXunit() => Assert.That(
            ArchitectureTestHelpers.TreesForProject("HoneyGain.Orchestrator.IntegrationTests")
                .SelectMany(tree => tree.GetRoot().DescendantNodes())
                .OfType<IdentifierNameSyntax>()
                .Where(identifier => Equals(identifier.Identifier.ValueText, "Fact") ||
                    Equals(identifier.Identifier.ValueText, "Theory"))
                .Select(identifier => ArchitectureTestHelpers.Describe(identifier, "Use NUnit, not xunit.")),
            Is.Empty);

        [Test]
        public void DummyImplementationsShouldBeTopLevelInternal() => Assert.That(
            TestClasses()
                .SelectMany(declaration => declaration.DescendantNodes().OfType<ClassDeclarationSyntax>())
                .Select(declaration => ArchitectureTestHelpers.Describe(declaration, "Extract dummy implementations to separate files.")),
            Is.Empty);

        [Test]
        public void TestClassesShouldBeSealedOrPublicFixtures() => Assert.That(
            TestClasses()
                .Where(declaration => declaration.Members.OfType<MethodDeclarationSyntax>().Any(ArchitectureTestHelpers.IsTestMethod))
                .Where(declaration => !declaration.Modifiers.Any(SyntaxKind.PublicKeyword))
                .Select(declaration => ArchitectureTestHelpers.Describe(declaration, "Test fixtures must be public or sealed.")),
            Is.Empty);

        [Test]
        public void TestMethodsShouldNotExceedSevenParameters() => Assert.That(
            TestMethods()
                .Where(method => method.ParameterList.Parameters.Count > 7)
                .Select(method => ArchitectureTestHelpers.Describe(method, "Limit is seven parameters.")),
            Is.Empty);

        private static IEnumerable<ClassDeclarationSyntax> UnitAndIntegrationTestClasses() =>
            ArchitectureTestHelpers.NodesForTrees(
                    ArchitectureTestHelpers.TreesForProject("HoneyGain.Orchestrator.UnitTests")
                        .Concat(ArchitectureTestHelpers.TreesForProject("HoneyGain.Orchestrator.IntegrationTests")))
                .OfType<ClassDeclarationSyntax>();

        private static IEnumerable<ClassDeclarationSyntax> TestClasses() =>
            ArchitectureTestHelpers.TestNodes.OfType<ClassDeclarationSyntax>();

        private static IEnumerable<MethodDeclarationSyntax> TestMethods() =>
            TestClasses().SelectMany(declaration => declaration.Members.OfType<MethodDeclarationSyntax>())
                .Where(ArchitectureTestHelpers.IsTestMethod);

        private static IEnumerable<SyntaxNode> UnitTestNodes() =>
            ArchitectureTestHelpers.NodesForTrees(
                ArchitectureTestHelpers.TreesForProject("HoneyGain.Orchestrator.UnitTests"));

        private static IEnumerable<MethodDeclarationSyntax> IntegrationTestMethods() =>
            ArchitectureTestHelpers.NodesForTrees(
                    ArchitectureTestHelpers.TreesForProject("HoneyGain.Orchestrator.IntegrationTests"))
                .OfType<MethodDeclarationSyntax>()
                .Where(ArchitectureTestHelpers.IsTestMethod);

        private static bool HasStatusAssertion(MethodDeclarationSyntax method)
        {
            string body = string.Empty;

            if (method.Body is not null)
            {
                body = method.Body.ToString();
            }
            else if (method.ExpressionBody is not null)
            {
                body = method.ExpressionBody.ToString();
            }

            return body.Contains("StatusCode", StringComparison.Ordinal) ||
                body.Contains("IsSuccessStatusCode", StringComparison.Ordinal);
        }

        private static IEnumerable<string> FindMisplacedBuildHelpers(ClassDeclarationSyntax declaration)
        {
            MethodDeclarationSyntax[] testMethods = declaration.Members.OfType<MethodDeclarationSyntax>()
                .Where(ArchitectureTestHelpers.IsTestMethod)
                .ToArray();

            if (testMethods.Length is 0)
            {
                yield break;
            }

            int lastTestPosition = testMethods.Max(method => method.SpanStart);

            foreach (MethodDeclarationSyntax helper in declaration.Members.OfType<MethodDeclarationSyntax>())
            {
                if (helper.Identifier.ValueText.StartsWith("Build", StringComparison.Ordinal) &&
                    helper.SpanStart < lastTestPosition)
                {
                    yield return ArchitectureTestHelpers.Describe(helper, "Place Build helpers at the class bottom.");
                }
            }
        }

        private static IEnumerable<string> FindIntegrationProjectViolations(Microsoft.CodeAnalysis.SyntaxTree tree)
        {
            foreach (MethodDeclarationSyntax method in tree.GetRoot().DescendantNodes()
                .OfType<MethodDeclarationSyntax>())
            {
                if (ArchitectureTestHelpers.IsTestMethod(method) &&
                    !method.DescendantNodes().OfType<InvocationExpressionSyntax>().Any())
                {
                    continue;
                }

                string text = method.ToString();

                if (method.Identifier.ValueText.Contains("Integration", StringComparison.Ordinal))
                {
                    yield return ArchitectureTestHelpers.Describe(method, "Integration tests belong in the integration project.");
                }

                _ = text;
            }
        }
    }
}
