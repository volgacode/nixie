using Ast;

using Parsing;

using Semantics;

using Xunit;

namespace SemanticsTests;

public class SemanticAnalyzerTests
{
    public static TheoryData<string, int> EntryPointData() => new()
    {
        { "int main() {} int f() { return 1; } void g() {}", 0 },
        { "int f() { return 1; } int main() {} void g() {}", 1 },
        { "void g() {} int f() { return 1; } int main() {}", 2 },
    };

    [Theory]
    [MemberData(nameof(EntryPointData))]
    public void Analyze_MultipleFunctions_SetsEntryPoint(string source, int mainIndex)
    {
        ProgramNode program = new Parser(source).ParseProgram();

        SemanticAnalyzer.Analyze(program);

        Assert.Same(program.Declarations[mainIndex], program.EntryPoint);
    }
}