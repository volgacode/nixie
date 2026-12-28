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

    public static TheoryData<string, AstType> ExpressionTypeData() => new()
    {
        { "1", AstType.Int },
        { "x", AstType.Int },
        { "-x", AstType.Int },
        { "2 * x + 4", AstType.Int },
        { "min(x, 3)", AstType.Int },
        { "f(x)", AstType.Int },
        { "printInt(x)", AstType.Void },
        { "x == 2", AstType.Bool },
        { "x != 2", AstType.Bool },
        { "x < 2", AstType.Bool },
        { "x <= 2", AstType.Bool },
        { "x > 2", AstType.Bool },
        { "x >= 2", AstType.Bool },
        { "1.5", AstType.Float },
        { "-1.5", AstType.Float },
        { "1.5 + 2.0", AstType.Float },
        { "1.5 < 2.0", AstType.Bool },
        { "true", AstType.Bool },
        { "!false", AstType.Bool },
        { "true && false", AstType.Bool },
        { "true || false", AstType.Bool },
        { "7 % 3", AstType.Int },
        { "toFloat(1)", AstType.Float },
        { "toInt(1.5)", AstType.Int },
        { "inputFloat()", AstType.Float },
        { "printFloat(1.5)", AstType.Void },
    };

    public static TheoryData<string, bool> AlwaysReturnsData() => new()
    {
        { "", false },
        { "{ printInt(1); }", false },
        { "return 0;", true },
        { "printInt(1); return 0;", true },
        { "{ { return 1; } } printInt(2);", true },
    };

    public static TheoryData<string, bool> LoopBodyReturnsData() => new()
    {
        { "return 1;", true },
        { "break;", false },
        { "break; return 1;", false },
        { "return 1; break;", true },
        { "if (b) { break; } return 1;", false },
        { "if (b) { return 1; } else { return 2; }", true },
        { "while (b) { break; } return 1;", true },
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

    [Theory]
    [MemberData(nameof(ExpressionTypeData))]
    public void Analyze_ExpressionStatement_SetsResultType(string expression, AstType expected)
    {
        string source = $"int main() {{ int x = 2; {expression}; }} int f(int n) {{ return n; }}";
        ProgramNode program = new Parser(source).ParseProgram();

        SemanticAnalyzer.Analyze(program);

        BlockStatement body = program.Declarations[0].Body;
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(body.Statements[1]);
        Assert.Equal(expected, statement.Expression.ResultType);
    }

    [Theory]
    [MemberData(nameof(AlwaysReturnsData))]
    public void Analyze_FunctionBody_SetsAlwaysReturns(string body, bool expected)
    {
        ProgramNode program = new Parser($"int main() {{ {body} }}").ParseProgram();

        SemanticAnalyzer.Analyze(program);

        FunctionDeclaration main = Assert.Single(program.Declarations);
        Assert.Equal(expected, main.Body.AlwaysReturns);
    }

    [Theory]
    [MemberData(nameof(LoopBodyReturnsData))]
    public void Analyze_WhileBody_SetsAlwaysReturns(
        string body, bool expected)
    {
        string source = $$"""
            int f(bool b) {
                while (b) {
                    {{body}}
                }

                return 0;
            }

            int main() {}
            """;

        ProgramNode program = new Parser(source).ParseProgram();

        SemanticAnalyzer.Analyze(program);

        FunctionDeclaration function = program.Declarations[0];
        WhileStatement loop = Assert.IsType<WhileStatement>(function.Body.Statements[0]);

        Assert.Equal(expected, loop.Body.AlwaysReturns);
        Assert.False(loop.AlwaysReturns);
        Assert.True(function.Body.AlwaysReturns);
    }
}