using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Advent.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MathAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = DiagnosticsIds.MathAnalyzer;
    public const string TargetTypeProperty = "TargetType";

    static readonly DiagnosticDescriptor rule = new(
        id: DiagnosticId,
        title: "Use type-specific static math method",
        messageFormat: "Use '{0}.{1}' instead of '{2}.{1}'",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Prefer calling static generic math methods directly on the numeric type rather than System.Math or System.MathF.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
        => [rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeInvocation, SyntaxKind.InvocationExpression);
    }

    static void AnalyzeInvocation(SyntaxNodeAnalysisContext context)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;

        if (invocation.Expression is not MemberAccessExpressionSyntax memberAccess)
            return;

        if (context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is not IMethodSymbol methodSymbol)
            return;

        var containingType = methodSymbol.ContainingType;
        if (containingType is null ||
            containingType.ContainingNamespace?.ToDisplayString() != "System" ||
            (containingType.Name != "Math" && containingType.Name != "MathF"))
        {
            return;
        }

        var targetType = GetTargetNumericType(methodSymbol);
        if (targetType is null)
            return;

        if (!HasMatchingStaticMethod(targetType, methodSymbol))
            return;

        var targetTypeDisplay = targetType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
        var properties = ImmutableDictionary<string, string?>.Empty.Add(TargetTypeProperty, targetTypeDisplay);

        var diagnostic = Diagnostic.Create(
            rule,
            memberAccess.Expression.GetLocation(),
            properties,
            targetTypeDisplay,
            methodSymbol.Name,
            containingType.Name);

        context.ReportDiagnostic(diagnostic);
    }

    static ITypeSymbol? GetTargetNumericType(IMethodSymbol mathMethod)
        => mathMethod.Parameters.FirstOrDefault()?.Type;

    static bool HasMatchingStaticMethod(ITypeSymbol targetType, IMethodSymbol mathMethod)
    {
        var candidates = targetType
            .GetMembers(mathMethod.Name)
            .OfType<IMethodSymbol>()
            .Where(m => m.IsStatic && m.DeclaredAccessibility == Accessibility.Public);

        foreach (var candidate in candidates)
        {
            if (candidate.Parameters.Length != mathMethod.Parameters.Length)
                continue;

            var parametersMatch = true;
            for (var i = 0; i < candidate.Parameters.Length; ++i)
            {
                if (!SymbolEqualityComparer.Default.Equals(candidate.Parameters[i].Type, mathMethod.Parameters[i].Type))
                {
                    parametersMatch = false;
                    break;
                }
            }

            if (parametersMatch)
                return true;
        }

        return false;
    }
}
