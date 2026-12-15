using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace HoneyGain.Orchestrator.ArchitectureTests
{
    internal static class ArchitectureTestHelpers
    {
        internal static IEnumerable<SyntaxTree> TreesForProject(string projectName) =>
            ArchitectureTestSources.Trees
                .Where(tree => Equals(ArchitectureTestSources.GetProjectName(tree), projectName));

        internal static IEnumerable<SyntaxNode> ProductionNodes =>
            ArchitectureTestSources.ProductionTrees.SelectMany(tree => tree.GetRoot().DescendantNodes());

        internal static IEnumerable<SyntaxNode> TestNodes =>
            ArchitectureTestSources.Trees
                .Where(tree => !Equals(
                    ArchitectureTestSources.GetProjectName(tree),
                    "HoneyGain.Orchestrator"))
                .SelectMany(tree => tree.GetRoot().DescendantNodes());

        internal static IEnumerable<T> TestNodesOfType<T>() where T : SyntaxNode =>
            TestNodes.OfType<T>();

        internal static IEnumerable<SyntaxNode> NodesForTrees(IEnumerable<SyntaxTree> trees) =>
            trees.SelectMany(tree => tree.GetRoot().DescendantNodes());

        internal static string Describe(SyntaxNode node, string reason) =>
            ArchitectureTestSources.Describe(node, reason);

        internal static string DescribeToken(SyntaxToken token, string reason)
        {
            FileLinePositionSpan location = token.GetLocation().GetLineSpan();

            return $"{location.Path}:{location.StartLinePosition.Line + 1}: {reason}";
        }

        internal static string GetProjectName(SyntaxNode node) =>
            ArchitectureTestSources.GetProjectName(node.SyntaxTree);

        internal static bool HasAttribute(SyntaxList<AttributeListSyntax> lists, string name) =>
            lists.SelectMany(list => list.Attributes).Any(attribute => IsAttribute(attribute, name));

        internal static bool IsAttribute(AttributeSyntax attribute, string name) =>
            Equals(attribute.Name.ToString(), name) ||
            Equals(attribute.Name.ToString(), name + "Attribute");

        internal static string GetAttributeName(AttributeSyntax attribute)
        {
            string fullName = attribute.Name.ToString();
            int lastDot = fullName.LastIndexOf('.');
            string simpleName = fullName;

            if (lastDot >= 0)
            {
                simpleName = fullName.Substring(lastDot + 1);
            }

            if (simpleName.EndsWith("Attribute", StringComparison.Ordinal))
            {
                return simpleName.Substring(0, simpleName.Length - "Attribute".Length);
            }

            return simpleName;
        }

        internal static bool HasNamedAttribute(
            SyntaxList<AttributeListSyntax> lists,
            string name) =>
            lists.SelectMany(list => list.Attributes).Any(attribute =>
                Equals(GetAttributeName(attribute), name));

        internal static bool IsTestMethod(MethodDeclarationSyntax method) =>
            HasAttribute(method.AttributeLists, "Test") ||
            HasAttribute(method.AttributeLists, "TestCase") ||
            HasAttribute(method.AttributeLists, "TestCaseSource");

        internal static string[] GetLines(SyntaxTree tree) =>
            tree.GetText().ToString().Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');

        internal static IEnumerable<string> FindLineViolations(
            IEnumerable<SyntaxTree> trees,
            Func<string, bool> predicate,
            string reason)
        {
            foreach (SyntaxTree tree in trees)
            {
                string[] lines = GetLines(tree);

                for (int index = 0; index < lines.Length; index += 1)
                {
                    if (predicate(lines[index]))
                    {
                        yield return $"{tree.FilePath}:{index + 1}: {reason}";
                    }
                }
            }
        }
    }
}
