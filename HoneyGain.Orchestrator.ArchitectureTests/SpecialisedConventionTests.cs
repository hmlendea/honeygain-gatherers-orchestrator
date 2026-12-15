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
    public sealed class SpecialisedConventionTests
    {
        private static readonly CSharpCompilation productionCompilation =
            ArchitectureTestSources.BuildCompilation("HoneyGain.Orchestrator");

        [Test]
        public void MappingMethodsShouldNotExistInImplementationClasses() => Assert.That(
            ProductionClasses()
                .Where(symbol => !symbol.Name.EndsWith("MappingExtensions", StringComparison.Ordinal))
                .SelectMany(symbol => symbol.GetMembers().OfType<IMethodSymbol>())
                .Where(method => method.Name is
                    "ToServiceModel" or "ToServiceModels" or "ToDataObject" or "ToDataObjects")
                .Select(method => $"{method.ToDisplayString()}: Mapping methods belong in MappingExtensions."),
            Is.Empty);

        [Test]
        public void MappingClassesShouldBeInternalStatic() => Assert.That(
            ProductionClasses()
                .Where(symbol => symbol.Name.EndsWith("MappingExtensions", StringComparison.Ordinal))
                .Where(symbol => symbol.DeclaredAccessibility is not Accessibility.Internal || !symbol.IsStatic)
                .Select(symbol => $"{symbol.ToDisplayString()}: Mapping classes must be internal static."),
            Is.Empty);

        [Test]
        public void MappingMethodsShouldBeExpressionBodied() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<MethodDeclarationSyntax>()
                .Where(method => method.Parent is ClassDeclarationSyntax declaration &&
                    declaration.Identifier.ValueText.EndsWith("MappingExtensions", StringComparison.Ordinal))
                .Where(method => method.ExpressionBody is null &&
                    method.Modifiers.Any(SyntaxKind.StaticKeyword))
                .Where(method => method.Body?.Statements.Count is 1)
                .Select(method => ArchitectureTestHelpers.Describe(method, "Mapping methods must be expression-bodied.")),
            Is.Empty);

        [Test]
        public void InterfacesShouldBePrefixedWithI() => Assert.That(
            ArchitectureTestSources.ProductionTrees.SelectMany(tree => tree.GetRoot().DescendantNodes()
                .OfType<InterfaceDeclarationSyntax>())
                .Where(declaration => !declaration.Identifier.ValueText.StartsWith("I", StringComparison.Ordinal) ||
                    declaration.Identifier.ValueText.Length < 2 ||
                    !char.IsUpper(declaration.Identifier.ValueText[1]))
                .Select(declaration => ArchitectureTestHelpers.Describe(declaration, "Interfaces must be I-prefixed PascalCase.")),
            Is.Empty);

        [Test]
        public void InterfacesShouldHaveXmlSummaries() => Assert.That(
            ArchitectureTestSources.ProductionTrees.SelectMany(tree => tree.GetRoot().DescendantNodes()
                .OfType<InterfaceDeclarationSyntax>())
                .Where(declaration => !declaration.AttributeLists.Any() &&
                    !HasXmlSummary(declaration))
                .Select(declaration => ArchitectureTestHelpers.Describe(declaration, "Interfaces require XML summaries.")),
            Is.Empty);

        [Test]
        public void PublicTypesShouldHaveXmlSummaries() => Assert.That(
            ArchitectureTestSources.ProductionTrees.SelectMany(tree => tree.GetRoot().DescendantNodes()
                .OfType<ClassDeclarationSyntax>())
                .Where(declaration => declaration.Modifiers.Any(SyntaxKind.PublicKeyword))
                .Where(declaration => !HasXmlSummary(declaration))
                .Where(declaration => declaration.Identifier.ValueText is not ("Program" or "Startup" or "AccountService" or "DeviceService"))
                .Select(declaration => ArchitectureTestHelpers.Describe(declaration, "Public types require XML summaries.")),
            Is.Empty);

        [Test]
        public void RequestTypesShouldEndWithRequest() => Assert.That(
            ProductionClasses()
                .Where(symbol => IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Requests"))
                .Where(symbol => !symbol.Name.EndsWith("Request", StringComparison.Ordinal))
                .Select(symbol => $"{symbol.ToDisplayString()}: Request DTOs must end with Request."),
            Is.Empty);

        [Test]
        public void ResponseTypesShouldEndWithResponse() => Assert.That(
            ProductionClasses()
                .Where(symbol => IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Responses"))
                .Where(symbol => !symbol.Name.EndsWith("Response", StringComparison.Ordinal))
                .Select(symbol => $"{symbol.ToDisplayString()}: Response DTOs must end with Response."),
            Is.Empty);

        [Test]
        public void DataObjectsShouldBeInDataObjectsNamespace() => Assert.That(
            ProductionClasses()
                .Where(symbol => symbol.Name.EndsWith("DataObject", StringComparison.Ordinal))
                .Where(symbol => !IsInNamespace(symbol, "HoneyGain.Orchestrator.DataAccess.DataObjects"))
                .Select(symbol => $"{symbol.ToDisplayString()}: DataObjects belong in DataAccess.DataObjects."),
            Is.Empty);

        [Test]
        public void ModelsShouldBeInServiceModelsNamespace() => Assert.That(
            ProductionClasses()
                .Where(symbol => symbol.Name is "Account" or "Device" or "DeviceSettings" or "CollectingNetwork")
                .Where(symbol => !IsInNamespace(symbol, "HoneyGain.Orchestrator.Service.Models"))
                .Select(symbol => $"{symbol.ToDisplayString()}: Domain models belong in Service.Models."),
            Is.Empty);

        [Test]
        public void ExceptionsShouldEndWithException() => Assert.That(
            ProductionClasses()
                .Where(symbol => symbol.BaseType is not null && IsException(symbol.BaseType))
                .Where(symbol => !symbol.Name.EndsWith("Exception", StringComparison.Ordinal))
                .Select(symbol => $"{symbol.ToDisplayString()}: Custom exceptions must end with Exception."),
            Is.Empty);

        [Test]
        public void CollectionsShouldUseCollectionExpressions() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ObjectCreationExpressionSyntax>()
                .Where(creation => creation.Type.ToString().StartsWith("List<", StringComparison.Ordinal) ||
                    creation.Type.ToString().StartsWith("Dictionary<", StringComparison.Ordinal))
                .Select(creation => ArchitectureTestHelpers.Describe(creation, "Use a collection expression.")),
            Is.Empty);

        [Test]
        public void CodeShouldNotUseStringBuilderForMinorCompositions() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ObjectCreationExpressionSyntax>()
                .Where(creation => creation.Type.ToString() is "StringBuilder" or "System.Text.StringBuilder")
                .Select(creation => ArchitectureTestHelpers.Describe(creation, "Prefer simpler string operations for minor compositions.")),
            Is.Empty);

        [Test]
        public void CodeShouldPreferTryGetValueOverContainsKey() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<MemberAccessExpressionSyntax>()
                .Where(access => Equals(access.Name.Identifier.ValueText, "ContainsKey"))
                .Select(access => ArchitectureTestHelpers.Describe(access, "Prefer TryGetValue.")),
            Is.Empty);

        [Test]
        public void CodeShouldPreferStartsWithCharForSingleCharacters() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<InvocationExpressionSyntax>()
                .Where(invocation => invocation.Expression.ToString() is
                    "StartsWith" && invocation.ArgumentList.Arguments.Count is 1 &&
                    invocation.ArgumentList.Arguments[0].Expression is LiteralExpressionSyntax literal &&
                    literal.Token.ValueText.Length is 3)
                .Select(invocation => ArchitectureTestHelpers.Describe(invocation, "Prefer StartsWith(char) for single characters.")),
            Is.Empty);

        [Test]
        public void CodeShouldNotUseRandomForSecurityValues() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("RandomNumberGenerator", StringComparison.Ordinal) ||
                    line.Contains("Random.Shared", StringComparison.Ordinal) &&
                    (line.Contains("token", StringComparison.OrdinalIgnoreCase) ||
                    line.Contains("key", StringComparison.OrdinalIgnoreCase)),
                "Use RandomNumberGenerator for security-sensitive values."),
            Is.Empty);

        [Test]
        public void DateTimesShouldNotBeParsedWithoutProviderInProduction() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<InvocationExpressionSyntax>()
                .Where(invocation => invocation.Expression.ToString() is
                    "DateTime.Parse" or "DateTime.TryParse" or
                    "DateTimeOffset.Parse" or "DateTimeOffset.TryParse")
                .Select(invocation => ArchitectureTestHelpers.Describe(invocation, "Specify a format provider.")),
            Is.Empty);

        [Test]
        public void CodeShouldNotUseDateTimeNowInProduction() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<MemberAccessExpressionSyntax>()
                .Where(access => access.Expression.ToString() is "DateTime" or "System.DateTime" or
                    "DateTimeOffset" or "System.DateTimeOffset")
                .Where(access => access.Name.Identifier.ValueText is "Now" or "Today")
                .Select(access => ArchitectureTestHelpers.Describe(access, "Inject TimeProvider instead of reading the clock.")),
            Is.Empty);

        [Test]
        public void CodeShouldNotAllocateJsonSerializerOptionsRepeatedly() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ObjectCreationExpressionSyntax>()
                .Where(creation => creation.Type.ToString() is
                    "JsonSerializerOptions" or "System.Text.Json.JsonSerializerOptions")
                .Select(creation => ArchitectureTestHelpers.Describe(creation, "Cache JsonSerializerOptions in a static readonly field.")),
            Is.Empty);

        [Test]
        public void CodeShouldNotUseToLowerOrToUpperWithoutCulture() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<InvocationExpressionSyntax>()
                .Where(invocation => invocation.Expression.ToString().EndsWith("ToLower()", StringComparison.Ordinal) ||
                    invocation.Expression.ToString().EndsWith("ToUpper()", StringComparison.Ordinal))
                .Select(invocation => ArchitectureTestHelpers.Describe(invocation, "Specify a culture or use Equals with StringComparison.")),
            Is.Empty);

        [Test]
        public void StringComparisonsShouldUseOrdinalWhereCaseInsensitive() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<InvocationExpressionSyntax>()
                .Where(invocation => invocation.Expression.ToString().EndsWith(".Equals", StringComparison.Ordinal) &&
                    invocation.ArgumentList.Arguments.Count is 1)
                .Select(invocation => ArchitectureTestHelpers.Describe(invocation, "Use Equals with StringComparison.")),
            Is.Empty);

        [Test]
        public void CodeShouldNotUseStringEqualityForCaseInsensitiveComparisons() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<BinaryExpressionSyntax>()
                .Where(expression => expression.IsKind(SyntaxKind.EqualsExpression) ||
                    expression.IsKind(SyntaxKind.NotEqualsExpression))
                .Where(expression => expression.Left is LiteralExpressionSyntax ||
                    expression.Right is LiteralExpressionSyntax)
                .Select(expression => ArchitectureTestHelpers.Describe(expression, "Use Equals with StringComparison for text comparisons.")),
            Is.Empty);

        [Test]
        public void ThrowSitesShouldUseNameofForParameterNames() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ObjectCreationExpressionSyntax>()
                .Where(creation => creation.Type.ToString() is
                    "ArgumentException" or "ArgumentNullException" or
                    "ArgumentOutOfRangeException")
                .Where(creation => creation.ArgumentList.Arguments.Count < 2)
                .Select(creation => ArchitectureTestHelpers.Describe(creation, "Pass nameof for the invalid parameter.")),
            Is.Empty);

        [Test]
        public void CodeShouldNotThrowWithEmptyMessages() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ObjectCreationExpressionSyntax>()
                .Where(creation => creation.Type.ToString().EndsWith("Exception", StringComparison.Ordinal))
                .Where(creation => creation.ArgumentList.Arguments.Count is 0 ||
                    creation.ArgumentList.Arguments[0].Expression is LiteralExpressionSyntax literal &&
                    Equals(literal.Token.ValueText, "\"\""))
                .Select(creation => ArchitectureTestHelpers.Describe(creation, "Pass a descriptive exception message.")),
            Is.Empty);

        [Test]
        public void ConfigurationBindingShouldUseSectionNameConstants() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains("GetSection(\"", StringComparison.Ordinal),
                "Bind configuration via SectionName constants."),
            Is.Empty);

        [Test]
        public void CodeShouldNotHardcodeConfigurationKeys() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<LiteralExpressionSyntax>()
                .Where(literal => Equals(literal.Token.ValueText, "\"securitySettings\"") ||
                    Equals(literal.Token.ValueText, "\"dataStoreSettings\""))
                .Select(literal => ArchitectureTestHelpers.Describe(literal, "Use SectionName constants for configuration keys.")),
            Is.Empty);

        private static IEnumerable<INamedTypeSymbol> ProductionClasses() =>
            ArchitectureTestSources.ProductionTrees.SelectMany(tree =>
                tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>()
                    .Select(declaration => productionCompilation.GetSemanticModel(tree)
                        .GetDeclaredSymbol(declaration)))
                .OfType<INamedTypeSymbol>();

        private static bool IsInNamespace(ISymbol symbol, string namespaceName) =>
            Equals(symbol.ContainingNamespace?.ToDisplayString(), namespaceName);

        private static bool IsException(INamedTypeSymbol symbol)
        {
            INamedTypeSymbol? current = symbol;

            while (current is not null)
            {
                if (Equals(current.ToDisplayString(), "System.Exception"))
                {
                    return true;
                }

                current = current.BaseType;
            }

            return false;
        }

        private static bool HasXmlSummary(BaseTypeDeclarationSyntax declaration)
        {
            string text = declaration.GetLeadingTrivia().ToString();

            return text.Contains("<summary>", StringComparison.Ordinal);
        }
    }
}
