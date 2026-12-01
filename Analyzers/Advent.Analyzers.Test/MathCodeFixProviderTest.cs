using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;

namespace Advent.Analyzers.Tests;

using CSharpTest = CSharpCodeFixTest<MathAnalyzer, MathCodeFixProvider, DefaultVerifier>;

[TestClass]
public class MathCodeFixProviderTest
{
    [TestMethod]
    public async Task Int_TriggersAndFixes() =>
        await RunAsync(
            """
            using System;
            var a = 1;
            var b = 2;
            var c = [|Math|].Max(a, b);
            """,
            """
            using System;
            var a = 1;
            var b = 2;
            var c = int.Max(a, b);
            """
        );

    static async Task RunAsync(string source, string fixedSource)
    {
        var test = new CSharpTest
        {
            TestCode = source,
            FixedCode = fixedSource,
            TestState = { OutputKind = Microsoft.CodeAnalysis.OutputKind.ConsoleApplication },
            CompilerDiagnostics = CompilerDiagnostics.None,
        };

        await test.RunAsync();
    }
}
