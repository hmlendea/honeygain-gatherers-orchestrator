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
    public sealed class CodingConventionTests
    {
        private static readonly string[] ForbiddenAbbreviations =
        [
            "tex", "msg", "btn", "img", "val", "obj", "mgr", "cfg", "pos", "dir",
            "ray", "sp", "sut", "ttl", "acc", "auth", "config", "def", "dmg",
            "ex", "len", "svc"
        ];

        private static readonly string[] ForbiddenBuiltInNames =
        [
            "String", "Int32", "Boolean", "Object", "Single", "Decimal", "Int64",
            "UInt32", "UInt64", "SByte", "Int16", "UInt16"
        ];

        [Test]
        public void ProductionCommentsShouldNotContainTodoOrFixme() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes
                .SelectMany(node => node.SyntaxTree.GetRoot().DescendantTrivia())
                .Select(trivia => trivia.ToString())
                .Where(text => text.Contains("TODO", StringComparison.Ordinal) ||
                    text.Contains("FIXME", StringComparison.Ordinal)),
            Is.Empty);

        [Test]
        public void ProductionSourcesShouldNotSuppressDiagnostics() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.TrimStart().StartsWith("#pragma", StringComparison.Ordinal) ||
                    line.Contains("SuppressMessage", StringComparison.Ordinal),
                "Do not suppress diagnostics."),
            Is.Empty);

        [Test]
        public void ProductionUsingsShouldBePlainDirectives() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<UsingDirectiveSyntax>()
                .Where(directive => directive.GlobalKeyword.IsKind(SyntaxKind.GlobalKeyword) ||
                    directive.StaticKeyword.IsKind(SyntaxKind.StaticKeyword) ||
                    directive.Alias is not null)
                .Select(directive => ArchitectureTestHelpers.Describe(directive, "Use plain using directives only.")),
            Is.Empty);

        [Test]
        public void ProductionTypesShouldUseBuiltInAliases() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<IdentifierNameSyntax>()
                .Where(identifier => ForbiddenBuiltInNames.Contains(identifier.Identifier.ValueText))
                .Select(identifier => ArchitectureTestHelpers.Describe(identifier, "Use the lowercase built-in alias.")),
            Is.Empty);

        [Test]
        public void ProductionIdentifiersShouldNotUseForbiddenAbbreviations() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes
                .Where(node => node is VariableDeclaratorSyntax or ParameterSyntax or
                    PropertyDeclarationSyntax or MethodDeclarationSyntax)
                .SelectMany(GetDeclaredIdentifiers)
                .Where(IsForbiddenAbbreviation)
                .Select(identifier => ArchitectureTestHelpers.DescribeToken(identifier, "Use a full descriptive name.")),
            Is.Empty);

        [Test]
        public void ProductionIdentifiersShouldNotUseMinOrMaxAbbreviations() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes
                .Where(node => node is VariableDeclaratorSyntax or ParameterSyntax or
                    PropertyDeclarationSyntax or MethodDeclarationSyntax)
                .SelectMany(GetDeclaredIdentifiers)
                .Where(identifier =>
                    identifier.ValueText.StartsWith("Min", StringComparison.Ordinal) ||
                    identifier.ValueText.StartsWith("Max", StringComparison.Ordinal) ||
                    identifier.ValueText.EndsWith("Min", StringComparison.Ordinal) ||
                    identifier.ValueText.EndsWith("Max", StringComparison.Ordinal))
                .Where(identifier => !Equals(identifier.ValueText, "MinimumBatteryLevelLimit") &&
                    !Equals(identifier.ValueText, "MaximumBatteryLevelLimit"))
                .Select(identifier => ArchitectureTestHelpers.DescribeToken(identifier, "Use Minimum or Maximum.")),
            Is.Empty);

        [Test]
        public void SourcesShouldNotUseParamsParameters() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ParameterSyntax>()
                .Where(parameter => parameter.Modifiers.Any(SyntaxKind.ParamsKeyword))
                .Select(parameter => ArchitectureTestHelpers.Describe(parameter, "Do not use params parameters.")),
            Is.Empty);

        [Test]
        public void SourcesShouldNotUseOutVar() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<DeclarationExpressionSyntax>()
                .Where(expression => expression.Type.IsVar)
                .Select(expression => ArchitectureTestHelpers.Describe(expression, "Declare out variables explicitly.")),
            Is.Empty);

        [Test]
        public void ProductionSourcesShouldNotUseEmptyCatchBlocks() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<CatchClauseSyntax>()
                .Where(clause => clause.Block.Statements.Count is 0)
                .Select(clause => ArchitectureTestHelpers.Describe(clause, "Do not use empty catch blocks.")),
            Is.Empty);

        [Test]
        public void ProductionSourcesShouldNotUseAsyncVoid() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<MethodDeclarationSyntax>()
                .Where(method => method.Modifiers.Any(SyntaxKind.AsyncKeyword) &&
                    method.ReturnType is PredefinedTypeSyntax predefined &&
                    predefined.Keyword.IsKind(SyntaxKind.VoidKeyword))
                .Select(method => ArchitectureTestHelpers.Describe(method, "Do not use async void.")),
            Is.Empty);

        [Test]
        public void ProductionSourcesShouldNotBlockOnTasks() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Contains(".Result", StringComparison.Ordinal) ||
                    line.Contains(".Wait()", StringComparison.Ordinal),
                "Do not block on tasks."),
            Is.Empty);

        [Test]
        public void ProductionSourcesShouldNotUseConsole() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<MemberAccessExpressionSyntax>()
                .Where(access => access.Expression.ToString() is "Console" or "System.Console")
                .Select(access => ArchitectureTestHelpers.Describe(access, "Do not use Console in production code.")),
            Is.Empty);

        [Test]
        public void ProductionSourcesShouldNotUseUnsafeBlocks() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes
                .Where(node => node.IsKind(SyntaxKind.UnsafeStatement))
                .Select(node => ArchitectureTestHelpers.Describe(node, "Do not use unsafe code.")),
            Is.Empty);

        [Test]
        public void ProductionSourcesShouldNotStartProcesses() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<InvocationExpressionSyntax>()
                .Where(invocation => invocation.Expression.ToString() is
                    "Process.Start" or "System.Diagnostics.Process.Start")
                .Select(invocation => ArchitectureTestHelpers.Describe(invocation, "Do not start OS processes.")),
            Is.Empty);

        [Test]
        public void ProductionCommentLinesShouldHaveASpaceAfterTheMarker() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line =>
                {
                    string trimmed = line.TrimStart();
                    return trimmed.StartsWith("//", StringComparison.Ordinal) &&
                        !trimmed.StartsWith("///", StringComparison.Ordinal) &&
                        trimmed.Length > 2 &&
                        !char.IsWhiteSpace(trimmed[2]);
                },
                "Place a space after the comment marker."),
            Is.Empty);

        [Test]
        public void ProductionFilesShouldNotUseConsecutiveBlankLines() => Assert.That(
            ArchitectureTestSources.ProductionTrees.SelectMany(FindConsecutiveBlankLineViolations),
            Is.Empty);

        [Test]
        public void ProductionFilesShouldEndWithANewline() => Assert.That(
            ArchitectureTestSources.ProductionTrees
                .Where(tree => !tree.GetText().ToString().EndsWith("\n", StringComparison.Ordinal))
                .Select(tree => $"{tree.FilePath}: End the file with a newline."),
            Is.Empty);

        [Test]
        public void ProductionConditionalOperatorsShouldNotStartLines() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line =>
                {
                    string trimmed = line.TrimStart();

                    return trimmed.StartsWith("&&", StringComparison.Ordinal) ||
                        trimmed.StartsWith("||", StringComparison.Ordinal);
                },
                "Place conditional operators at the end of the preceding line."),
            Is.Empty);

        [Test]
        public void ProductionIndentationShouldUseFourSpaceMultiples() => Assert.That(
            ArchitectureTestHelpers.FindLineViolations(
                ArchitectureTestSources.ProductionTrees,
                static line => line.Trim().Length > 0 &&
                    (line.Length - line.TrimStart().Length) % 4 != 0,
                "Indent with four-space multiples."),
            Is.Empty);

        [Test]
        public void ProductionSourcesShouldNotUseForLoopsOrCompoundAssignment() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes
                .Where(node => node is ForStatementSyntax ||
                    node is AssignmentExpressionSyntax assignment &&
                    (assignment.IsKind(SyntaxKind.AddAssignmentExpression) ||
                    assignment.IsKind(SyntaxKind.SubtractAssignmentExpression) ||
                    assignment.IsKind(SyntaxKind.MultiplyAssignmentExpression) ||
                    assignment.IsKind(SyntaxKind.DivideAssignmentExpression) ||
                    assignment.IsKind(SyntaxKind.ModuloAssignmentExpression)))
                .Select(node => ArchitectureTestHelpers.Describe(node, "Avoid for loops and compound assignment.")),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotUseRegexWithoutTimeout() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<ObjectCreationExpressionSyntax>()
                .Where(creation => creation.Type.ToString() is
                    "Regex" or "System.Text.RegularExpressions.Regex")
                .Select(creation => ArchitectureTestHelpers.Describe(creation, "Regex requires a timeout or GeneratedRegex.")),
            Is.Empty);

        [Test]
        public void ProductionCodeShouldNotUseContainsKeyWithIndexer() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<MemberAccessExpressionSyntax>()
                .Where(access => Equals(access.Name.Identifier.ValueText, "ContainsKey"))
                .Select(access => ArchitectureTestHelpers.Describe(access, "Prefer TryGetValue over ContainsKey plus indexer.")),
            Is.Empty);

        [Test]
        public void ProductionFieldsShouldNotUseConstKeyword() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<FieldDeclarationSyntax>()
                .Where(field => field.Modifiers.Any(SyntaxKind.ConstKeyword))
                .Select(field => ArchitectureTestHelpers.Describe(field, "Use named static properties for public constants.")),
            Is.Empty);

        [Test]
        public void CatchClausesShouldLogAndRethrowBare() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<CatchClauseSyntax>()
                .Where(clause => clause.Declaration is not null)
                .Where(clause => !clause.Block.DescendantNodes().OfType<ThrowStatementSyntax>()
                    .Any(statement => statement.Expression is null))
                .Select(clause => ArchitectureTestHelpers.Describe(clause, "Log and rethrow with a bare throw.")),
            Is.Empty);

        [Test]
        public void ProductionBooleanExpressionsShouldNotMixOperators() => Assert.That(
            ArchitectureTestHelpers.ProductionNodes.OfType<BinaryExpressionSyntax>()
                .SelectMany(FindMixedBooleanExpressions),
            Is.Empty);

        private static bool IsForbiddenAbbreviation(SyntaxToken identifier)
        {
            string name = identifier.ValueText;

            if (ForbiddenAbbreviations.Contains(name.ToLowerInvariant(), StringComparer.Ordinal))
            {
                return true;
            }

            foreach (string abbreviation in ForbiddenAbbreviations)
            {
                if (name.Length > abbreviation.Length &&
                    name.StartsWith(abbreviation, StringComparison.OrdinalIgnoreCase) &&
                    char.IsUpper(name[abbreviation.Length]))
                {
                    return true;
                }
            }

            return false;
        }

        private static IEnumerable<SyntaxToken> GetDeclaredIdentifiers(SyntaxNode node) => node switch
        {
            VariableDeclaratorSyntax declarator => [declarator.Identifier],
            ParameterSyntax parameter => [parameter.Identifier],
            PropertyDeclarationSyntax property => [property.Identifier],
            MethodDeclarationSyntax method => [method.Identifier],
            _ => []
        };

        private static IEnumerable<string> FindConsecutiveBlankLineViolations(SyntaxTree tree)
        {
            string[] lines = ArchitectureTestHelpers.GetLines(tree);

            for (int position = 1; position < lines.Length; position += 1)
            {
                if (lines[position].Trim().Length is 0 && lines[position - 1].Trim().Length is 0)
                {
                    yield return $"{tree.FilePath}:{position + 1}: Do not use consecutive blank lines.";
                }
            }
        }

        private static IEnumerable<string> FindMixedBooleanExpressions(BinaryExpressionSyntax expression)
        {
            bool hasAnd = expression.DescendantNodesAndSelf().OfType<BinaryExpressionSyntax>()
                .Any(candidate => candidate.IsKind(SyntaxKind.LogicalAndExpression));
            bool hasOr = expression.DescendantNodesAndSelf().OfType<BinaryExpressionSyntax>()
                .Any(candidate => candidate.IsKind(SyntaxKind.LogicalOrExpression));

            if (hasAnd && hasOr)
            {
                yield return ArchitectureTestHelpers.Describe(expression, "Do not mix && and || in one boolean expression.");
            }
        }
    }
}
