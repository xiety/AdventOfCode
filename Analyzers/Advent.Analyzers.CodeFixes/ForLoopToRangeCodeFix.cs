using System.Collections.Immutable;
using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Advent.Analyzers;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(ForLoopToRangeCodeFix)), Shared]
public sealed class ForLoopToRangeCodeFix : CodeFixProvider
{
    const string Title = "Convert to foreach with range";

    public override ImmutableArray<string> FixableDiagnosticIds
        => [ForLoopToRangeAnalyzer.DiagnosticId];

    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null)
            return;

        var diag = context.Diagnostics[0];
        var token = root.FindToken(diag.Location.SourceSpan.Start);
        var forStmt = token.Parent?.AncestorsAndSelf().OfType<ForStatementSyntax>().FirstOrDefault();
        if (forStmt is null)
            return;

        context.RegisterCodeFix(CodeAction.Create(Title, ct => ConvertAsync(context.Document, forStmt, ct), Title), diag);
    }

    static async Task<Document> ConvertAsync(Document doc, ForStatementSyntax f, CancellationToken ct)
    {
        var root = await doc.GetSyntaxRootAsync(ct).ConfigureAwait(false);
        if (root is null || f.Declaration is not { Variables.Count: > 0 } || f.Condition is not BinaryExpressionSyntax bin)
            return doc;

        var decl = f.Declaration.Variables[0];
        if (decl.Initializer?.Value is not { } low)
            return doc;

        var id = decl.Identifier.ValueText;
        var up = bin.Right;

        if (bin.Kind() == SyntaxKind.LessThanOrEqualExpression)
            up = AddOne(up);
        else if (bin.Kind() != SyntaxKind.LessThanExpression)
            return doc;

        var sem = await doc.GetSemanticModelAsync(ct).ConfigureAwait(false);
        var cv = sem?.GetConstantValue(low, ct);
        var isZeroStart = cv is { HasValue: true, Value: 0 or 0L or 0F or 0D };

        if (isZeroStart)
        {
            var fe = SyntaxFactory.ForEachStatement(SyntaxFactory.IdentifierName("var"), id, up, f.Statement)
                .WithLeadingTrivia(f.GetLeadingTrivia());
            return doc.WithSyntaxRoot(root.ReplaceNode(f, fe));
        }

        var range = SyntaxFactory.RangeExpression(ParenthesizeIfNeeded(low), ParenthesizeIfNeeded(up));
        var fe2 = SyntaxFactory.ForEachStatement(SyntaxFactory.IdentifierName("var"), id, range, f.Statement)
            .WithLeadingTrivia(f.GetLeadingTrivia());
        return doc.WithSyntaxRoot(root.ReplaceNode(f, fe2));
    }

    static ExpressionSyntax ParenthesizeIfNeeded(ExpressionSyntax expr)
        => expr is BinaryExpressionSyntax
            ? SyntaxFactory.ParenthesizedExpression(expr)
            : expr;

    static ExpressionSyntax AddOne(ExpressionSyntax e)
    {
        if (e is LiteralExpressionSyntax { Token.Value: int v } && v < int.MaxValue)
            return SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal(v + 1));

        var one = SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal(1));
        return SyntaxFactory.BinaryExpression(SyntaxKind.AddExpression, e, one);
    }
}
