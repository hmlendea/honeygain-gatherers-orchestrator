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
    public sealed class SemanticConventionTests
    {
        private static readonly CSharpCompilation productionCompilation =
            ArchitectureTestSources.BuildCompilation("HoneygainGatherersOrchestrator");

        [Test]
        public void ProductionSourcesShouldResolveWithoutCompilationErrors() => Assert.That(
            productionCompilation.GetDiagnostics()
                .Where(diagnostic => diagnostic.Severity is DiagnosticSeverity.Error)
                .Select(diagnostic => diagnostic.ToString()),
            Is.Empty,
            "Semantic rules require a complete, error-free production compilation.");

        [Test]
        public void ModelsEntitiesAndSettingsShouldBePublicAndSealed() => Assert.That(
            ProductionClasses().Where(IsDataClass)
                .Where(symbol => symbol.DeclaredAccessibility is not Accessibility.Public || !symbol.IsSealed)
                .Select(symbol => $"{symbol.ToDisplayString()}: Models, entities and settings must be public sealed."),
            Is.Empty);

        [Test]
        public void DataObjectsShouldUseTheDataObjectSuffix() => Assert.That(
            ProductionClasses()
                .Where(symbol => Equals(symbol.ContainingNamespace.ToDisplayString(), "HoneygainGatherersOrchestrator.DataAccess.DataObjects"))
                .Where(symbol => !symbol.Name.EndsWith("DataObject", StringComparison.Ordinal))
                .Select(symbol => $"{symbol.ToDisplayString()}: Use the DataObject suffix."),
            Is.Empty);

        [Test]
        public void ServiceInterfacesShouldMirrorPublicMethodsAndParameterNames() => Assert.That(
            ProductionClasses()
                .Where(symbol => Equals(symbol.ContainingNamespace.ToDisplayString(), "HoneygainGatherersOrchestrator.Service"))
                .Where(symbol => !symbol.IsStatic && !IsHostedService(symbol))
                .SelectMany(FindInterfaceViolations),
            Is.Empty);

        [Test]
        public void ControllersShouldReturnNonGenericActionResultAndBindInputs() => Assert.That(
            ProductionClasses()
                .Where(symbol => Equals(symbol.ContainingNamespace.ToDisplayString(), "HoneygainGatherersOrchestrator.Api.Controllers"))
                .SelectMany(symbol => symbol.GetMembers().OfType<IMethodSymbol>())
                .Where(method => method.MethodKind is MethodKind.Ordinary &&
                    method.DeclaredAccessibility is Accessibility.Public)
                .SelectMany(FindControllerViolations),
            Is.Empty);

        [Test]
        public void DateParsingAndFormattingShouldSpecifyAFormatOrProvider() => Assert.That(
            ArchitectureTestSources.ProductionTrees.SelectMany(FindDateViolations),
            Is.Empty);

        [Test]
        public void ProductionAssemblyShouldNotExposeInternalsToTests() => Assert.That(
            productionCompilation.Assembly.GetAttributes()
                .Where(attribute => Equals(attribute.AttributeClass?.ToDisplayString(),
                    "System.Runtime.CompilerServices.InternalsVisibleToAttribute")),
            Is.Empty);

        private static IEnumerable<INamedTypeSymbol> ProductionClasses() =>
            ArchitectureTestSources.ProductionTrees.SelectMany(tree =>
                tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>()
                    .Select(declaration => productionCompilation.GetSemanticModel(tree)
                        .GetDeclaredSymbol(declaration)))
                .OfType<INamedTypeSymbol>();

        private static bool IsDataClass(INamedTypeSymbol symbol) =>
            symbol.ContainingNamespace.ToDisplayString() is
                "HoneygainGatherersOrchestrator.Service.Models" or "HoneygainGatherersOrchestrator.DataAccess.DataObjects" or
                "HoneygainGatherersOrchestrator.Configuration";

        private static bool IsHostedService(INamedTypeSymbol symbol)
        {
            INamedTypeSymbol? baseType = symbol.BaseType;

            while (baseType is not null)
            {
                if (Equals(baseType.ToDisplayString(), "Microsoft.Extensions.Hosting.BackgroundService"))
                {
                    return true;
                }

                baseType = baseType.BaseType;
            }

            return false;
        }

        private static IEnumerable<string> FindInterfaceViolations(INamedTypeSymbol symbol)
        {
            IMethodSymbol[] methods = symbol.GetMembers().OfType<IMethodSymbol>()
                .Where(method => method.MethodKind is MethodKind.Ordinary &&
                    method.DeclaredAccessibility is Accessibility.Public && !method.IsStatic)
                .ToArray();

            if (methods.Length is 0)
            {
                yield break;
            }

            INamedTypeSymbol? contract = symbol.Interfaces.SingleOrDefault(candidate =>
                Equals(candidate.Name, "I" + symbol.Name) &&
                SymbolEqualityComparer.Default.Equals(candidate.ContainingNamespace, symbol.ContainingNamespace));

            if (contract is null)
            {
                yield return $"{symbol.ToDisplayString()}: Provide a colocated I{symbol.Name} contract.";

                yield break;
            }

            foreach (IMethodSymbol method in methods)
            {
                IMethodSymbol? member = contract.GetMembers().OfType<IMethodSymbol>().SingleOrDefault(candidate =>
                    SymbolEqualityComparer.Default.Equals(symbol.FindImplementationForInterfaceMember(candidate), method));

                if (member is null || !member.Parameters.Select(parameter => parameter.Name)
                    .SequenceEqual(method.Parameters.Select(parameter => parameter.Name)))
                {
                    yield return $"{method.ToDisplayString()}: Mirror the interface method and parameter names.";
                }
            }
        }

        private static IEnumerable<string> FindControllerViolations(IMethodSymbol method)
        {
            if (!Equals(method.ReturnType.ToDisplayString(), "Microsoft.AspNetCore.Mvc.ActionResult"))
            {
                yield return $"{method.ToDisplayString()}: Return non-generic ActionResult.";
            }

            foreach (IParameterSymbol parameter in method.Parameters)
            {
                if (!parameter.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() is
                    "Microsoft.AspNetCore.Mvc.FromBodyAttribute" or "Microsoft.AspNetCore.Mvc.FromQueryAttribute" or
                    "Microsoft.AspNetCore.Mvc.FromRouteAttribute" or "Microsoft.AspNetCore.Mvc.FromHeaderAttribute" or
                    "Microsoft.AspNetCore.Mvc.FromFormAttribute" or "Microsoft.AspNetCore.Mvc.FromServicesAttribute"))
                {
                    yield return $"{method.ToDisplayString()}: Bind {parameter.Name} explicitly.";
                }
            }
        }

        private static IEnumerable<string> FindDateViolations(SyntaxTree tree)
        {
            SemanticModel model = productionCompilation.GetSemanticModel(tree);
            INamedTypeSymbol? formatProvider = productionCompilation.GetTypeByMetadataName("System.IFormatProvider");
            Assert.That(formatProvider, Is.Not.Null, "Date checks require the BCL IFormatProvider symbol.");

            foreach (InvocationExpressionSyntax invocation in tree.GetRoot().DescendantNodes()
                .OfType<InvocationExpressionSyntax>())
            {
                IMethodSymbol? method = model.GetSymbolInfo(invocation).Symbol as IMethodSymbol;

                if (method is null || method.ContainingType.ToDisplayString() is not
                    ("System.DateTime" or "System.DateTimeOffset" or "System.DateOnly" or "System.TimeOnly") ||
                    method.Name is not ("Parse" or "TryParse" or "ParseExact" or "TryParseExact" or "ToString"))
                {
                    continue;
                }

                if (!method.Parameters.Any(parameter =>
                    SymbolEqualityComparer.Default.Equals(parameter.Type, formatProvider) ||
                    parameter.Name is "format" or "formats"))
                {
                    yield return ArchitectureTestSources.Describe(invocation, "Specify a date format or format provider.");
                }
            }
        }
    }
}
