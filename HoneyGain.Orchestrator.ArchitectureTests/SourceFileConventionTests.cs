using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using NUnit.Framework;

namespace HoneyGain.Orchestrator.ArchitectureTests
{
    [TestFixture]
    public sealed class SourceFileConventionTests
    {
        [Test]
        public void FilesShouldDeclareExactlyOneMatchingType() => Assert.That(
            ArchitectureTestSources.Trees.SelectMany(FindFileViolations),
            Is.Empty);

        [Test]
        public void NamespacesShouldUseBlocksAndMatchFolders() => Assert.That(
            ArchitectureTestSources.Trees.SelectMany(FindNamespaceViolations),
            Is.Empty);

        [Test]
        public void DeclarationsShouldHaveExplicitAccessibility() => Assert.That(
            Nodes().OfType<MemberDeclarationSyntax>()
                .Where(RequiresAccessibility)
                .Where(static member => !HasAccessibility(member.Modifiers))
                .Select(static member => ArchitectureTestSources.Describe(member, "Declare explicit accessibility.")),
            Is.Empty);

        [Test]
        public void VariablesShouldUseExplicitTypes() => Assert.That(
            Nodes().OfType<VariableDeclarationSyntax>()
                .Where(static declaration => declaration.Type.IsVar)
                .Select(static declaration => ArchitectureTestSources.Describe(declaration, "Use an explicit type.")),
            Is.Empty);

        [Test]
        public void ControlFlowShouldUseBracedBodies() => Assert.That(
            Nodes().OfType<StatementSyntax>()
                .SelectMany(GetControlFlowBodies)
                .Where(static body => body is not BlockSyntax && body is not IfStatementSyntax)
                .Select(static body => ArchitectureTestSources.Describe(body, "Use a braced control-flow body.")),
            Is.Empty);

        [Test]
        public void CodeShouldAvoidForbiddenSyntax() => Assert.That(
            Nodes().Where(IsForbiddenSyntax)
                .Select(static node => ArchitectureTestSources.Describe(node, "Forbidden C# syntax.")),
            Is.Empty);

        [Test]
        public void ParametersShouldNotHaveDefaultsOrRefModifiers() => Assert.That(
            Nodes().OfType<ParameterSyntax>()
                .Where(static parameter => parameter.Default is not null ||
                    parameter.Modifiers.Any(SyntaxKind.RefKeyword))
                .Select(static parameter => ArchitectureTestSources.Describe(parameter, "Use overloads; do not use ref.")),
            Is.Empty);

        [Test]
        public void ParameterListsShouldHaveAtMostSevenParameters() => Assert.That(
            Nodes().OfType<ParameterListSyntax>()
                .Where(static parameters => parameters.Parameters.Count > 7)
                .Select(static parameters => ArchitectureTestSources.Describe(parameters, "Group cohesive inputs; limit is 7.")),
            Is.Empty);

        [Test]
        public void SingleStatementMethodsShouldUseExpressionBodies() => Assert.That(
            Nodes().OfType<MethodDeclarationSyntax>()
                .Where(static method => method.Body?.Statements.Count is 1)
                .Where(static method => method.Body!.Statements[0] is ReturnStatementSyntax or
                    ExpressionStatementSyntax or ThrowStatementSyntax)
                .Select(static method => ArchitectureTestSources.Describe(method, "Use an expression-bodied method.")),
            Is.Empty);

        [Test]
        public void NullChecksShouldUsePatterns() => Assert.That(
            Nodes().OfType<BinaryExpressionSyntax>()
                .Where(static expression => expression.IsKind(SyntaxKind.EqualsExpression) ||
                    expression.IsKind(SyntaxKind.NotEqualsExpression))
                .Where(static expression => expression.Left.IsKind(SyntaxKind.NullLiteralExpression) ||
                    expression.Right.IsKind(SyntaxKind.NullLiteralExpression))
                .Select(static expression => ArchitectureTestSources.Describe(expression, "Use is null or is not null.")),
            Is.Empty);

        [Test]
        public void CaughtExceptionsShouldUseBareRethrows() => Assert.That(
            Nodes().OfType<CatchClauseSyntax>()
                .Where(clause => clause.Declaration is not null)
                .SelectMany(clause => clause.Block.DescendantNodes().OfType<ThrowStatementSyntax>()
                    .Where(statement => statement.Expression is IdentifierNameSyntax identifier &&
                        Equals(identifier.Identifier.ValueText, clause.Declaration!.Identifier.ValueText)))
                .Select(statement => ArchitectureTestSources.Describe(statement, "Use throw; to preserve the stack.")),
            Is.Empty);

        [Test]
        public void FieldsShouldNotUseConstantsOrUnderscorePrefixes() => Assert.That(
            Nodes().OfType<FieldDeclarationSyntax>()
                .Where(static field => field.Modifiers.Any(SyntaxKind.ConstKeyword) ||
                    field.Declaration.Variables.Any(static variable =>
                        variable.Identifier.ValueText.StartsWith('_')))
                .Select(static field => ArchitectureTestSources.Describe(field, "Use named static properties and camelCase fields.")),
            Is.Empty);

        [Test]
        public void SourcesShouldNotUseRegionsNullableDirectivesOrTabs() => Assert.That(
            ArchitectureTestSources.Trees.SelectMany(FindTextViolations),
            Is.Empty);

        [Test]
        public void PrimaryConstructorsShouldBeUsedForServicesControllersAndStartup() => Assert.That(
            Nodes().OfType<ClassDeclarationSyntax>()
                .Where(IsPrimaryConstructorCandidate)
                .Where(static declaration => declaration.ParameterList is null)
                .Select(static declaration => ArchitectureTestSources.Describe(declaration, "Use a primary constructor.")),
            Is.Empty);

        [Test]
        public void MappingDeclarationsShouldBeInternalStaticExtensions() => Assert.That(
            Nodes().OfType<ClassDeclarationSyntax>()
                .Where(static declaration => declaration.Identifier.ValueText.EndsWith("MappingExtensions", StringComparison.Ordinal))
                .SelectMany(FindMappingViolations),
            Is.Empty);

        [Test]
        public void ApiIdentifierPropertiesShouldDeclareJsonNames() => Assert.That(
            ArchitectureTestSources.ProductionTrees.SelectMany(static tree => tree.GetRoot().DescendantNodes())
                .OfType<PropertyDeclarationSyntax>()
                .Where(static property => property.Ancestors().OfType<NamespaceDeclarationSyntax>()
                    .Any(static declaration => declaration.Name.ToString() is
                        "HoneyGain.Orchestrator.Api.Requests" or "HoneyGain.Orchestrator.Api.Responses"))
                .Where(static property => property.Identifier.ValueText.Contains("Identifier", StringComparison.Ordinal))
                .Where(static property => !HasExpectedJsonName(property))
                .Select(static property => ArchitectureTestSources.Describe(property, "Map Identifier segments to id in JSON.")),
            Is.Empty);

        [Test]
        public void UsingDirectivesShouldBeGroupedAndSorted() => Assert.That(
            ArchitectureTestSources.Trees.SelectMany(FindUsingViolations),
            Is.Empty);

        [Test]
        public void BracesAndBlankLinesShouldFollowSourceConventions() => Assert.That(
            ArchitectureTestSources.Trees.SelectMany(FindLayoutViolations),
            Is.Empty);

        [Test]
        public void ProgramShouldDeclareStaticVoidMain() => Assert.That(
            ArchitectureTestSources.ProductionTrees
                .Where(static tree => Equals(Path.GetFileName(tree.FilePath), "Program.cs"))
                .SelectMany(static tree => tree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>())
                .Any(static method => Equals(method.Identifier.ValueText, "Main") &&
                    method.Modifiers.Any(SyntaxKind.StaticKeyword) &&
                    method.ReturnType is PredefinedTypeSyntax predefined &&
                    predefined.Keyword.IsKind(SyntaxKind.VoidKeyword)),
            "Program requires an explicit static void Main entry point.");

        [Test]
        public void ModelsAndContractsShouldNotUseInitAccessors() => Assert.That(
            Nodes().OfType<AccessorDeclarationSyntax>()
                .Where(static accessor => accessor.IsKind(SyntaxKind.InitAccessorDeclaration))
                .Select(static accessor => ArchitectureTestSources.Describe(accessor, "Use get/set auto-properties, not init.")),
            Is.Empty);

        private static IEnumerable<SyntaxNode> Nodes() =>
            ArchitectureTestSources.Trees.SelectMany(static tree => tree.GetRoot().DescendantNodes());

        private static IEnumerable<string> FindFileViolations(SyntaxTree tree)
        {
            SyntaxNode[] declarations = tree.GetRoot().DescendantNodes()
                .Where(static node => node is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax)
                .ToArray();

            if (declarations.Length is not 1)
            {
                yield return ArchitectureTestSources.Describe(tree.GetRoot(), "Declare exactly one type per file.");

                yield break;
            }

            string typeName = GetTypeName(declarations[0]);

            if (!Equals(typeName, Path.GetFileNameWithoutExtension(tree.FilePath)))
            {
                yield return ArchitectureTestSources.Describe(declarations[0], "Filename must match the type exactly.");
            }
        }

        private static string GetTypeName(SyntaxNode declaration) => declaration switch
        {
            BaseTypeDeclarationSyntax type => type.Identifier.ValueText,
            DelegateDeclarationSyntax delegateType => delegateType.Identifier.ValueText,
            _ => throw new ArgumentException("Expected a type declaration.", nameof(declaration))
        };

        private static IEnumerable<string> FindNamespaceViolations(SyntaxTree tree)
        {
            BaseNamespaceDeclarationSyntax[] namespaces = tree.GetRoot().DescendantNodes()
                .OfType<BaseNamespaceDeclarationSyntax>().ToArray();
            string relativePath = Path.GetRelativePath(ArchitectureTestSources.RootDirectory, tree.FilePath);
            string expectedNamespace = Path.GetDirectoryName(relativePath)!
                .Replace(Path.DirectorySeparatorChar, '.');

            if (namespaces.Length is not 1 || namespaces[0] is not NamespaceDeclarationSyntax ||
                !Equals(namespaces[0].Name.ToString(), expectedNamespace))
            {
                yield return ArchitectureTestSources.Describe(tree.GetRoot(), $"Use block namespace {expectedNamespace}.");
            }

            foreach (UsingDirectiveSyntax directive in tree.GetRoot().DescendantNodes()
                .OfType<UsingDirectiveSyntax>().Where(static directive => directive.Parent is not CompilationUnitSyntax))
            {
                yield return ArchitectureTestSources.Describe(directive, "Place using directives outside namespaces.");
            }
        }

        private static bool RequiresAccessibility(MemberDeclarationSyntax member) =>
            member is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax ||
            member.Parent is TypeDeclarationSyntax and not InterfaceDeclarationSyntax &&
            member is BaseFieldDeclarationSyntax or BaseMethodDeclarationSyntax or BasePropertyDeclarationSyntax &&
            member is not DestructorDeclarationSyntax &&
            (member is not ConstructorDeclarationSyntax instanceConstructor ||
                !instanceConstructor.Modifiers.Any(SyntaxKind.StaticKeyword));

        private static bool HasAccessibility(SyntaxTokenList modifiers) =>
            modifiers.Any(SyntaxKind.PublicKeyword) || modifiers.Any(SyntaxKind.InternalKeyword) ||
            modifiers.Any(SyntaxKind.ProtectedKeyword) || modifiers.Any(SyntaxKind.PrivateKeyword);

        private static IEnumerable<StatementSyntax> GetControlFlowBodies(StatementSyntax statement) => statement switch
        {
            IfStatementSyntax conditional => GetConditionalBodies(conditional),
            ForStatementSyntax loop => [loop.Statement],
            CommonForEachStatementSyntax loop => [loop.Statement],
            WhileStatementSyntax loop => [loop.Statement],
            DoStatementSyntax loop => [loop.Statement],
            UsingStatementSyntax resource => [resource.Statement],
            LockStatementSyntax synchronization => [synchronization.Statement],
            _ => []
        };

        private static IEnumerable<StatementSyntax> GetConditionalBodies(IfStatementSyntax conditional)
        {
            yield return conditional.Statement;

            if (conditional.Else is not null && conditional.Else.Statement is not IfStatementSyntax)
            {
                yield return conditional.Else.Statement;
            }
        }

        private static bool IsForbiddenSyntax(SyntaxNode node) =>
            node is ConditionalExpressionSyntax or TupleExpressionSyntax or TupleTypeSyntax or GlobalStatementSyntax ||
            node.IsKind(SyntaxKind.CoalesceExpression) || node.IsKind(SyntaxKind.InitAccessorDeclaration);

        private static IEnumerable<string> FindTextViolations(SyntaxTree tree)
        {
            foreach (SyntaxTrivia trivia in tree.GetRoot().DescendantTrivia(descendIntoTrivia: true))
            {
                if (trivia.IsKind(SyntaxKind.RegionDirectiveTrivia) ||
                    trivia.IsKind(SyntaxKind.EndRegionDirectiveTrivia) ||
                    trivia.GetStructure() is NullableDirectiveTriviaSyntax nullableDirective &&
                    nullableDirective.SettingToken.IsKind(SyntaxKind.EnableKeyword))
                {
                    yield return $"{tree.FilePath}: Do not use regions or #nullable enable.";
                }

                if (trivia.IsKind(SyntaxKind.DisabledTextTrivia))
                {
                    yield return $"{tree.FilePath}: Inactive source requires explicit convention review.";
                }
            }

            if (tree.GetText().ToString().Contains('\t'))
            {
                yield return $"{tree.FilePath}: Use spaces instead of tabs.";
            }

            if (!tree.GetText().ToString().EndsWith('\n'))
            {
                yield return $"{tree.FilePath}: End the file with a newline.";
            }
        }

        private static bool IsPrimaryConstructorCandidate(ClassDeclarationSyntax declaration)
        {
            if (!Equals(ArchitectureTestSources.GetProjectName(declaration.SyntaxTree), "HoneyGain.Orchestrator"))
            {
                return false;
            }

            string name = declaration.Identifier.ValueText;

            return (name.EndsWith("Service", StringComparison.Ordinal) ||
                name.EndsWith("Controller", StringComparison.Ordinal) || Equals(name, "Startup")) &&
                declaration.Members.OfType<ConstructorDeclarationSyntax>().Any();
        }

        private static IEnumerable<string> FindMappingViolations(ClassDeclarationSyntax declaration)
        {
            if (!declaration.Modifiers.Any(SyntaxKind.InternalKeyword) ||
                !declaration.Modifiers.Any(SyntaxKind.StaticKeyword))
            {
                yield return ArchitectureTestSources.Describe(declaration, "Mapping classes must be internal static.");
            }

            foreach (MethodDeclarationSyntax method in declaration.Members.OfType<MethodDeclarationSyntax>())
            {
                if (method.Modifiers.Any(SyntaxKind.PrivateKeyword) &&
                    method.Modifiers.Any(SyntaxKind.StaticKeyword) &&
                    !method.Identifier.ValueText.StartsWith("To", StringComparison.Ordinal) &&
                    !method.ParameterList.Parameters.Any(static parameter => parameter.Modifiers.Any(SyntaxKind.ThisKeyword)))
                {
                    continue;
                }

                if (!method.Modifiers.Any(SyntaxKind.InternalKeyword) ||
                    !method.Modifiers.Any(SyntaxKind.StaticKeyword) ||
                    method.ParameterList.Parameters.Count is 0 ||
                    !method.ParameterList.Parameters[0].Modifiers.Any(SyntaxKind.ThisKeyword) ||
                    method.Identifier.ValueText is not
                        ("ToServiceModel" or "ToServiceModels" or "ToDataObject" or "ToDataObjects"))
                {
                    yield return ArchitectureTestSources.Describe(method, "Use an internal static mapping extension.");
                }
            }
        }

        private static bool HasExpectedJsonName(PropertyDeclarationSyntax property)
        {
            string name = property.Identifier.ValueText.Replace("Identifier", "Id", StringComparison.Ordinal);
            string expectedName = char.ToLowerInvariant(name[0]) + name.Substring(1);

            return property.AttributeLists.SelectMany(list => list.Attributes)
                .Any(attribute => attribute.Name.ToString() is "JsonPropertyName" or "JsonPropertyNameAttribute" &&
                    attribute.ArgumentList?.Arguments.Count is 1 &&
                    attribute.ArgumentList.Arguments[0].Expression is LiteralExpressionSyntax literal &&
                    Equals(literal.Token.ValueText, expectedName));
        }

        private static IEnumerable<string> FindUsingViolations(SyntaxTree tree)
        {
            CompilationUnitSyntax root = (CompilationUnitSyntax)tree.GetRoot();
            UsingDirectiveSyntax[] directives = root.Usings.ToArray();
            string[] keys = directives.Select(GetUsingKey).ToArray();

            if (!keys.SequenceEqual(keys.OrderBy(static key => key, StringComparer.Ordinal)))
            {
                yield return ArchitectureTestSources.Describe(root, "Group and alphabetise using directives.");
            }

            for (int position = 1; position < directives.Length; position += 1)
            {
                string previousGroup = GetUsingGroup(directives[position - 1]);
                string currentGroup = GetUsingGroup(directives[position]);
                int previousLine = directives[position - 1].GetLocation().GetLineSpan().EndLinePosition.Line;
                int currentLine = directives[position].GetLocation().GetLineSpan().StartLinePosition.Line;
                int expectedGap = 1;

                if (!Equals(previousGroup, currentGroup))
                {
                    expectedGap = 2;
                }

                if (currentLine - previousLine != expectedGap)
                {
                    yield return ArchitectureTestSources.Describe(directives[position], "Separate using groups by one blank line.");
                }
            }
        }

        private static string GetUsingKey(UsingDirectiveSyntax directive) =>
            GetUsingGroup(directive) + ":" + directive.Name;

        private static string GetUsingGroup(UsingDirectiveSyntax directive)
        {
            string root = directive.Name!.ToString().Split('.')[0];

            return root switch
            {
                "System" => "0",
                "Microsoft" => "1",
                "HoneyGain" => "3",
                _ => "2:" + root
            };
        }

        private static IEnumerable<string> FindLayoutViolations(SyntaxTree tree)
        {
            string[] lines = tree.GetText().ToString().Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');

            for (int position = 1; position < lines.Length; position += 1)
            {
                string previous = lines[position - 1].Trim();
                string current = lines[position].Trim();

                if (previous.Length is 0 && current.Length is 0 && position < lines.Length - 1)
                {
                    yield return $"{tree.FilePath}:{position + 1}: Do not use consecutive blank lines.";
                }

                if (previous.Length is 0 && current is "}" or "};" or "]" or ")" or ");")
                {
                    yield return $"{tree.FilePath}:{position + 1}: Do not place blank lines before closing delimiters.";
                }
            }

            foreach (SyntaxToken token in tree.GetRoot().DescendantTokens()
                .Where(static token => token.IsKind(SyntaxKind.OpenBraceToken)))
            {
                SyntaxNode? owner = token.Parent;

                if (owner is not (BlockSyntax or BaseTypeDeclarationSyntax or NamespaceDeclarationSyntax or
                    SwitchStatementSyntax or AccessorListSyntax))
                {
                    continue;
                }

                if (owner is AccessorListSyntax accessors && accessors.Accessors.All(static accessor => accessor.Body is null))
                {
                    continue;
                }

                int line = token.GetLocation().GetLineSpan().StartLinePosition.Line;

                if (!Equals(lines[line].Trim(), "{"))
                {
                    yield return $"{tree.FilePath}:{line + 1}: Place opening braces on their own lines.";
                }
            }
        }
    }
}
