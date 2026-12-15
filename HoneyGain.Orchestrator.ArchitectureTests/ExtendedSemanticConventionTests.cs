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
    public sealed class ExtendedSemanticConventionTests
    {
        private static readonly CSharpCompilation productionCompilation =
            ArchitectureTestSources.BuildCompilation("HoneyGain.Orchestrator");

        [Test]
        public void ApiContractsShouldDeriveFromNuciApiBases() => Assert.That(
            ProductionClasses()
                .Where(symbol => IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Requests") ||
                    IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Responses"))
                .Where(symbol => symbol.BaseType is null ||
                    symbol.BaseType.ToDisplayString() is not
                        ("NuciAPI.Requests.NuciApiRequest" or
                        "NuciAPI.Responses.NuciApiSuccessResponse" or
                        "NuciAPI.Responses.NuciApiErrorResponse"))
                .Select(symbol => $"{symbol.ToDisplayString()}: Derive from the NuciAPI request/response base."),
            Is.Empty);

        [Test]
        public void ApiPropertiesShouldHaveJsonPropertyName() => Assert.That(
            ProductionProperties()
                .Where(symbol => IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Requests") ||
                    IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Responses"))
                .Where(symbol => symbol.ContainingType is not null &&
                    symbol.ContainingType.BaseType is not null &&
                    !Equals(symbol.ContainingType.BaseType!.ToDisplayString(), "NuciAPI.Requests.NuciApiRequest") ||
                    IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Responses"))
                .Where(symbol => !symbol.GetAttributes().Any(attribute =>
                    Equals(attribute.AttributeClass?.ToDisplayString(),
                        "System.Text.Json.Serialization.JsonPropertyNameAttribute")))
                .Select(symbol => $"{symbol.ToDisplayString()}: Declare JsonPropertyName."),
            Is.Empty);

        [Test]
        public void ApiJsonNamesShouldBeCamelCase() => Assert.That(
            ProductionProperties()
                .Where(symbol => IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Requests") ||
                    IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Responses"))
                .SelectMany(FindNonCamelCaseJsonNames),
            Is.Empty);

        [Test]
        public void ApiJsonNamesShouldCoverIdentifierSegments() => Assert.That(
            ProductionProperties()
                .Where(symbol => IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Requests") ||
                    IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Responses"))
                .Where(symbol => symbol.Name.Contains("Identifier", StringComparison.Ordinal))
                .Where(symbol => !FindJsonName(symbol)?.Contains("identifier", StringComparison.Ordinal) is true)
                .Where(symbol => !(FindJsonName(symbol)?.EndsWith("id", StringComparison.Ordinal) is true ||
                    FindJsonName(symbol)?.Contains("Id", StringComparison.Ordinal) is true))
                .Select(symbol => $"{symbol.ToDisplayString()}: Map Identifier segments to id."),
            Is.Empty);

        [Test]
        public void ControllersShouldHaveRouteAndApiControllerAttributes() => Assert.That(
            ProductionClasses()
                .Where(symbol => IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Controllers"))
                .Where(symbol => !HasAttribute(symbol, "Microsoft.AspNetCore.Mvc.RouteAttribute") ||
                    !HasAttribute(symbol, "Microsoft.AspNetCore.Mvc.ApiControllerAttribute"))
                .Select(symbol => $"{symbol.ToDisplayString()}: Declare Route and ApiController."),
            Is.Empty);

        [Test]
        public void ControllerActionsShouldHaveHttpVerbAttributes() => Assert.That(
            ProductionClasses()
                .Where(symbol => IsInNamespace(symbol, "HoneyGain.Orchestrator.Api.Controllers"))
                .SelectMany(symbol => symbol.GetMembers().OfType<IMethodSymbol>())
                .Where(method => method.MethodKind is MethodKind.Ordinary &&
                    method.DeclaredAccessibility is Accessibility.Public)
                .Where(method => !method.GetAttributes().Any(attribute =>
                    attribute.AttributeClass?.ToDisplayString() is
                        "Microsoft.AspNetCore.Mvc.HttpGetAttribute" or
                        "Microsoft.AspNetCore.Mvc.HttpPostAttribute" or
                        "Microsoft.AspNetCore.Mvc.HttpPutAttribute" or
                        "Microsoft.AspNetCore.Mvc.HttpDeleteAttribute" or
                        "Microsoft.AspNetCore.Mvc.HttpPatchAttribute"))
                .Select(method => $"{method.ToDisplayString()}: Declare an HTTP verb attribute."),
            Is.Empty);

        [Test]
        public void ControllerActionsShouldDelegateToProcessRequest() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<MethodDeclarationSyntax>()
                .Where(method => method.Parent is ClassDeclarationSyntax declaration &&
                    Equals(ArchitectureTestSources.GetProjectName(method.SyntaxTree), "HoneyGain.Orchestrator") &&
                    method.Modifiers.Any(SyntaxKind.PublicKeyword))
                .Where(method => method.Ancestors().OfType<NamespaceDeclarationSyntax>()
                    .Any(declaration => Equals(declaration.Name.ToString(), "HoneyGain.Orchestrator.Api.Controllers")))
                .Where(method => !IsProcessRequestDelegate(method))
                .Select(method => ArchitectureTestHelpers.Describe(method, "Delegate to ProcessRequest.")),
            Is.Empty);

        [Test]
        public void SettingsClassesShouldBePublicSealedWithSettingsSuffix() => Assert.That(
            ProductionClasses()
                .Where(symbol => IsInNamespace(symbol, "HoneyGain.Orchestrator.Configuration"))
                .Where(symbol => symbol.DeclaredAccessibility is not Accessibility.Public ||
                    !symbol.IsSealed ||
                    !symbol.Name.EndsWith("Settings", StringComparison.Ordinal))
                .Select(symbol => $"{symbol.ToDisplayString()}: Settings classes must be public sealed *Settings."),
            Is.Empty);

        [Test]
        public void SettingsPropertiesShouldBePublicAutoProperties() => Assert.That(
            ProductionProperties()
                .Where(symbol => IsInNamespace(symbol, "HoneyGain.Orchestrator.Configuration"))
                .Where(symbol => symbol.DeclaredAccessibility is not Accessibility.Public ||
                    symbol.SetMethod is null ||
                    symbol.GetMethod is null)
                .Select(symbol => $"{symbol.ToDisplayString()}: Settings properties must be public get/set."),
            Is.Empty);

        [Test]
        public void DomainModelsShouldNotHaveHardcodedDefaultsUsingNewTypeNames() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ObjectCreationExpressionSyntax>()
                .Where(creation => creation.Type.ToString() is
                    "Account" or "Device" or "DeviceSettings" or "AccountDataObject" or
                    "DeviceDataObject" or "DeviceSettingsDataObject")
                .Select(creation => ArchitectureTestHelpers.Describe(creation, "Use target-typed new().")),
            Is.Empty);

        [Test]
        public void CollectionExpressionsShouldBeUsedForEmptyCollections() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ObjectCreationExpressionSyntax>()
                .Where(creation => creation.Type.ToString() is
                    "List<string>" or "List<System.String>")
                .Select(creation => ArchitectureTestHelpers.Describe(creation, "Use a collection expression.")),
            Is.Empty);

        [Test]
        public void PublicMethodsShouldNotReturnConcreteListTypes() => Assert.That(
            ProductionMethods()
                .Where(method => method.DeclaredAccessibility is Accessibility.Public ||
                    method.DeclaredAccessibility is Accessibility.Protected)
                .Where(method => method.ReturnType.TypeKind is TypeKind.Class &&
                    Equals(method.ReturnType.Name, "List"))
                .Where(method => !IsInNamespace(method.ContainingType, "HoneyGain.Orchestrator.DataAccess.DataObjects"))
                .Select(method => $"{method.ToDisplayString()}: Public collection contracts use IEnumerable."),
            Is.Empty);

        [Test]
        public void LoggingTypesShouldHavePrivateConstructorsAndStaticProperties() => Assert.That(
            ProductionClasses()
                .Where(symbol => symbol.Name is "MyOperation" or "MyLogInfoKey")
                .SelectMany(symbol => symbol.GetMembers().OfType<IMethodSymbol>()
                    .Where(method => method.MethodKind is MethodKind.Constructor &&
                        method.DeclaredAccessibility is not Accessibility.Private)
                    .Select(method => $"{method.ToDisplayString()}: Logging type constructors must be private."))
                .Concat(ProductionProperties()
                    .Where(symbol => symbol.ContainingType?.Name is "MyOperation" or "MyLogInfoKey")
                    .Where(symbol => !symbol.IsStatic)
                    .Select(symbol => $"{symbol.ToDisplayString()}: Logging keys must be static.")),
            Is.Empty);

        [Test]
        public void LoggingCallsShouldIncludeOperationAndStatus() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<InvocationExpressionSyntax>()
                .Where(invocation => IsLoggerCall(invocation))
                .Where(invocation => invocation.ArgumentList.Arguments.Count < 2)
                .Select(invocation => ArchitectureTestHelpers.Describe(invocation, "Include an Operation in every log call.")),
            Is.Empty);

        [Test]
        public void LoggingKeysShouldNotContainSecretValuesDirectly() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees.Where(tree =>
                    tree.FilePath.Contains("Logging", StringComparison.Ordinal)),
                static line => line.Contains("Password", StringComparison.Ordinal) ||
                    line.Contains("ApiKey", StringComparison.Ordinal) ||
                    line.Contains("Secret", StringComparison.Ordinal),
                "Do not log secret values via dedicated keys."),
            Is.Empty);

        [Test]
        public void StartupShouldUseDeveloperPageOnlyInDevelopment() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<InvocationExpressionSyntax>()
                .Where(invocation => invocation.Expression.ToString().Contains("UseDeveloperExceptionPage", StringComparison.Ordinal))
                .Where(invocation => !invocation.Ancestors().OfType<IfStatementSyntax>().Any())
                .Select(invocation => ArchitectureTestHelpers.Describe(invocation, "Guard the developer exception page with IsDevelopment.")),
            Is.Empty);

        [Test]
        public void EnumsShouldHaveUniqueValues() => Assert.That(
            ProductionClasses()
                .Where(symbol => symbol.TypeKind is TypeKind.Enum)
                .SelectMany(symbol => symbol.GetMembers().OfType<IFieldSymbol>()
                    .Where(field => field.HasConstantValue && field.IsStatic)
                    .GroupBy(field => field.ConstantValue)
                    .Where(duplicates => duplicates.Count() > 1)
                    .Select(duplicates => $"{symbol.ToDisplayString()}: Duplicate enum value {duplicates.Key}.")),
            Is.Empty);

        [Test]
        public void EnumMembersShouldBePascalCase() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<EnumMemberDeclarationSyntax>()
                .Where(member => member.Identifier.ValueText.Length is 0 ||
                    !char.IsUpper(member.Identifier.ValueText[0]))
                .Select(member => ArchitectureTestHelpers.Describe(member, "Enum members must be PascalCase.")),
            Is.Empty);

        [Test]
        public void CustomExceptionsShouldHaveInnerExceptionOverloads() => Assert.That(
            ProductionClasses()
                .Where(symbol => symbol.BaseType is not null &&
                    IsExceptionType(symbol.BaseType))
                .SelectMany(FindMissingInnerExceptionOverloads),
            Is.Empty);

        [Test]
        public void TypesShouldNotExceedSevenParameters() => Assert.That(
            ProductionMethods()
                .Where(method => method.Parameters.Length > 7)
                .Select(method => $"{method.ToDisplayString()}: Limit is seven parameters."),
            Is.Empty);

        [Test]
        public void GenericTypesShouldHaveAtMostTwoTypeParameters() => Assert.That(
            ProductionClasses()
                .Where(symbol => symbol.TypeParameters.Length > 2)
                .Select(symbol => $"{symbol.ToDisplayString()}: Limit is two type parameters per type."),
            Is.Empty);

        [Test]
        public void InheritanceDepthShouldNotExceedFive() => Assert.That(
            ProductionClasses()
                .Where(symbol => GetInheritanceDepth(symbol) > 5)
                .Select(symbol => $"{symbol.ToDisplayString()}: Inheritance depth exceeds five."),
            Is.Empty);

        private static IEnumerable<INamedTypeSymbol> ProductionClasses() =>
            ArchitectureTestSources.ProductionTrees.SelectMany(tree =>
                tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>()
                    .Select(declaration => productionCompilation.GetSemanticModel(tree)
                        .GetDeclaredSymbol(declaration)))
                .OfType<INamedTypeSymbol>();

        private static IEnumerable<IPropertySymbol> ProductionProperties() =>
            ProductionClasses().SelectMany(symbol => symbol.GetMembers().OfType<IPropertySymbol>());

        private static IEnumerable<IMethodSymbol> ProductionMethods() =>
            ProductionClasses().SelectMany(symbol => symbol.GetMembers().OfType<IMethodSymbol>());

        private static bool IsInNamespace(ISymbol symbol, string namespaceName) =>
            symbol.ContainingNamespace is not null &&
            (Equals(symbol.ContainingNamespace.ToDisplayString(), namespaceName) ||
            symbol.ContainingNamespace.ToDisplayString()
                .StartsWith(namespaceName + ".", StringComparison.Ordinal));

        private static bool HasAttribute(INamedTypeSymbol symbol, string attributeName) =>
            symbol.GetAttributes().Any(attribute =>
                Equals(attribute.AttributeClass?.ToDisplayString(), attributeName));

        private static string? FindJsonName(IPropertySymbol symbol)
        {
            AttributeData? attribute = symbol.GetAttributes().SingleOrDefault(candidate =>
                Equals(candidate.AttributeClass?.ToDisplayString(),
                    "System.Text.Json.Serialization.JsonPropertyNameAttribute"));

            if (attribute is null || attribute.ConstructorArguments.Length is not 1)
            {
                return null;
            }

            return attribute.ConstructorArguments[0].Value as string;
        }

        private static IEnumerable<string> FindNonCamelCaseJsonNames(IPropertySymbol symbol)
        {
            string? jsonName = FindJsonName(symbol);

            if (jsonName is not null && jsonName.Length > 0 && !char.IsLower(jsonName[0]))
            {
                yield return $"{symbol.ToDisplayString()}: JSON names must be camelCase.";
            }
        }

        private static bool IsProcessRequestDelegate(MethodDeclarationSyntax method)
        {
            string text = string.Empty;

            if (method.Body is not null)
            {
                text = method.Body.ToString();
            }
            else if (method.ExpressionBody is not null)
            {
                text = method.ExpressionBody.ToString();
            }

            return text.Contains("ProcessRequest", StringComparison.Ordinal);
        }

        private static bool IsLoggerCall(InvocationExpressionSyntax invocation)
        {
            string expression = invocation.Expression.ToString();

            return expression.Contains("logger.Info", StringComparison.Ordinal) ||
                expression.Contains("logger.Error", StringComparison.Ordinal) ||
                expression.Contains("logger.Warning", StringComparison.Ordinal) ||
                expression.Contains("logger.Debug", StringComparison.Ordinal);
        }

        private static IEnumerable<string> FindMissingInnerExceptionOverloads(INamedTypeSymbol symbol)
        {
            IMethodSymbol[] constructors = symbol.Constructors.ToArray();

            foreach (IMethodSymbol constructor in constructors)
            {
                bool hasInnerOverload = constructors.Any(candidate =>
                    candidate.Parameters.Length == constructor.Parameters.Length + 1 &&
                    Equals(candidate.Parameters[^1].Type.ToDisplayString(), "System.Exception"));

                if (!hasInnerOverload)
                {
                    yield return $"{constructor.ToDisplayString()}: Provide an inner-exception overload.";
                }
            }
        }

        private static bool IsExceptionType(INamedTypeSymbol symbol)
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

        private static int GetInheritanceDepth(INamedTypeSymbol symbol)
        {
            int depth = 0;
            INamedTypeSymbol? current = symbol.BaseType;

            while (current is not null)
            {
                depth += 1;
                current = current.BaseType;
            }

            return depth;
        }
    }
}
