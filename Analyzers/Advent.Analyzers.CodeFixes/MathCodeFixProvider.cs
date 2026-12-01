using System.Collections.Immutable;
using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;

namespace Advent.Analyzers;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MathCodeFixProvider)), Shared]
public sealed class MathCodeFixProvider : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds => [MathAnalyzer.DiagnosticId];

    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var diagnostic = context.Diagnostics[0];
        if (!diagnostic.Properties.TryGetValue(MathAnalyzer.TargetTypeProperty, out var targetType) ||
            string.IsNullOrWhiteSpace(targetType))
        {
            return Task.CompletedTask;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                title: $"Replace with '{targetType}'",
                createChangedDocument: ct => ReplaceMathTypeAsync(context.Document, diagnostic, targetType!, ct),
                equivalenceKey: nameof(MathCodeFixProvider)),
            diagnostic);

        return Task.CompletedTask;
    }

    static async Task<Document> ReplaceMathTypeAsync(
        Document document,
        Diagnostic diagnostic,
        string targetType,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null)
            return document;

        var nodeToReplace = root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true);

        var newExpression = SyntaxFactory.ParseExpression(targetType)
            .WithTriviaFrom(nodeToReplace);

        var newRoot = root.ReplaceNode(nodeToReplace, newExpression);

        return document.WithSyntaxRoot(newRoot);
    }
}
