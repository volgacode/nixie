using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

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

    public static TheoryData<string> NameResolutionData() => new()
    {
        "int main() { int x = 2; x = f(x); } int f(int x) { return x; }",
        "int f(int x) { return x; } int main() { int x = 2; x = f(x); }",
    };

    [Theory]
    [MemberData(nameof(EntryPointData))]
    public void Analyze_MultipleFunctions_SetsEntryPoint(string source, int mainIndex)
    {
        ProgramNode program = new Parser(source).ParseProgram();

        SemanticAnalyzer.Analyze(program);

        Assert.Same(program.Declarations[mainIndex], program.EntryPoint);
    }

    [Theory]
    [MemberData(nameof(NameResolutionData))]
    public void Analyze_SameNameInDifferentFunctions_BindsEachUseToItsDeclaration(string source)
    {
        ProgramNode program = new Parser(source).ParseProgram();

        SemanticAnalyzer.Analyze(program);

        FunctionDeclaration main = Assert.Single(program.Declarations, d => d.Name == "main");
        FunctionDeclaration function = Assert.Single(program.Declarations, d => d.Name == "f");

        DeclarationStatement local = Assert.IsType<DeclarationStatement>(main.Body.Statements[0]);
        AssignmentStatement assignment = Assert.IsType<AssignmentStatement>(main.Body.Statements[1]);
        CallExpression call = Assert.IsType<CallExpression>(assignment.Value);
        VariableExpression argument = Assert.IsType<VariableExpression>(Assert.Single(call.Arguments));

        ReturnStatement result = Assert.IsType<ReturnStatement>(Assert.Single(function.Body.Statements));
        VariableExpression read = Assert.IsType<VariableExpression>(result.Expression);

        Assert.Same(local.Declaration, assignment.Target);
        Assert.Same(local.Declaration, argument.Target);
        Assert.Same(function, call.Target);
        Assert.Same(Assert.Single(function.Parameters), read.Target);
    }
}