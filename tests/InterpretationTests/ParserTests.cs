using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;
using Lexing;
using Parsing;
using Xunit;

using static Diagnostics.ErrorException;

namespace InterpretationTests;

public class ParserTests
{
    public static TheoryData<string> InvalidSyntaxData() => new()
    {
        string.Empty,
        "int main() { int x; }",
        "int main() { void x = 1; }",
        "int main() { int f() {} }",
        "int main() { int x = 1; (x) = 2; }",
        "int main() { int x = 1; x + 1 = 2; }",
        "int main() { f() = 2; }",
        "int main() { -x = 2; }",
        "int main() { x = y = 2; }",
        "int main() { f(x = 2); }",
        "int main() { f(1,); }",
        "int main() { return 1 }",
        "int f(int x,) {} int main() {}",
        "int f(void x) {} int main() {}",
        "int main() {} @",
        "int main() {} }",
    };

    public static TheoryData<string> SemanticErrorData() => new()
    {
        "int f() {}",
        "void main() {}",
        "int main(int x) {}",
        "int main() {} int main() {}",
        "int main() { unknown(); }",
        "int main() { min(); }",
        "int main() { printInt(1) + 2; }",
        "int main() { x = 1; }",
    };

    [Fact]
    public void ParseProgram_MultipleFunctions_PreservesOrderAndParameters()
    {
        Parser parser = new("void show(int x) {} int main() {} int f(int a, int b) {}");

        ProgramNode program = parser.ParseProgram();

        Assert.Collection(
            program.Declarations,
            declaration => Assert.IsType<FunctionDeclaration>(declaration),
            declaration => Assert.IsType<FunctionDeclaration>(declaration),
            declaration => Assert.IsType<FunctionDeclaration>(declaration));
        FunctionDeclaration show = Assert.IsType<FunctionDeclaration>(program.Declarations[0]);
        FunctionDeclaration main = Assert.IsType<FunctionDeclaration>(program.Declarations[1]);
        FunctionDeclaration function = Assert.IsType<FunctionDeclaration>(program.Declarations[2]);
        Assert.Equal("show", show.Name);
        Assert.Equal(TokenType.Void, show.ReturnType);
        ParameterDeclaration parameter = Assert.Single(show.Parameters);
        Assert.Equal("x", parameter.Name);
        Assert.Equal(TokenType.Int, parameter.ParameterType);
        Assert.Equal("main", main.Name);
        Assert.Empty(main.Parameters);
        Assert.Equal(TokenType.Int, main.ReturnType);
        Assert.Equal("f", function.Name);
        Assert.Collection(
            function.Parameters,
            item => Assert.Equal("a", item.Name),
            item => Assert.Equal("b", item.Name));
    }

    [Fact]
    public void ParseProgram_VariableAndAssignment_BuildsExpectedNodes()
    {
        Parser parser = new("int main() { int x = 5; x = x + 2; printInt(x); }");

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.IsType<FunctionDeclaration>(Assert.Single(program.Declarations));
        Assert.Collection(
            main.Body.Statements,
            item => Assert.IsType<DeclarationStatement>(item),
            item => Assert.IsType<AssignmentStatement>(item),
            item => Assert.IsType<ExpressionStatement>(item));
        DeclarationStatement statement = Assert.IsType<DeclarationStatement>(main.Body.Statements[0]);
        VariableDeclaration declaration = Assert.IsType<VariableDeclaration>(statement.Declaration);
        Assert.Equal("x", declaration.Name);
        Assert.Equal(TokenType.Int, declaration.VariableType);
        Assert.Equal(5, Assert.IsType<IntegerLiteral>(declaration.Initializer).Value);
        AssignmentStatement assignment = Assert.IsType<AssignmentStatement>(main.Body.Statements[1]);
        Assert.Equal("x", assignment.Name);
        BinaryExpression value = Assert.IsType<BinaryExpression>(assignment.Value);
        Assert.Equal(TokenType.Plus, value.Operator);
        Assert.Equal("x", Assert.IsType<VariableExpression>(value.Left).Name);
        Assert.Equal(2, Assert.IsType<IntegerLiteral>(value.Right).Value);
        ExpressionStatement print = Assert.IsType<ExpressionStatement>(main.Body.Statements[2]);
        CallExpression call = Assert.IsType<CallExpression>(print.Expression);
        Assert.Equal("printInt", call.Name);
        Assert.Equal("x", Assert.IsType<VariableExpression>(Assert.Single(call.Arguments)).Name);
    }

    [Fact]
    public void ParseProgram_NestedBlocksAndReturn_BuildsExpectedNodes()
    {
        Parser parser = new("void f() { { return; } } int main() { {} return 0; }");

        ProgramNode program = parser.ParseProgram();

        Assert.Collection(
            program.Declarations,
            declaration => Assert.IsType<FunctionDeclaration>(declaration),
            declaration => Assert.IsType<FunctionDeclaration>(declaration));
        FunctionDeclaration function = Assert.IsType<FunctionDeclaration>(program.Declarations[0]);
        BlockStatement block = Assert.IsType<BlockStatement>(Assert.Single(function.Body.Statements));
        ReturnStatement emptyReturn = Assert.IsType<ReturnStatement>(Assert.Single(block.Statements));
        Assert.Null(emptyReturn.Expression);
        FunctionDeclaration main = Assert.IsType<FunctionDeclaration>(program.Declarations[1]);
        Assert.Collection(
            main.Body.Statements,
            item => Assert.IsType<BlockStatement>(item),
            item => Assert.IsType<ReturnStatement>(item));
        Assert.Empty(Assert.IsType<BlockStatement>(main.Body.Statements[0]).Statements);
        ReturnStatement returnValue = Assert.IsType<ReturnStatement>(main.Body.Statements[1]);
        Assert.Equal(0, Assert.IsType<IntegerLiteral>(returnValue.Expression).Value);
    }

    [Fact]
    public void ParseProgram_FunctionCalls_PreservesArguments()
    {
        Parser parser = new("int main() { printInt(max(inputInt(), 2, f(3))); }");

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.IsType<FunctionDeclaration>(Assert.Single(program.Declarations));
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(Assert.Single(main.Body.Statements));
        CallExpression print = Assert.IsType<CallExpression>(statement.Expression);
        Assert.Equal("printInt", print.Name);
        CallExpression max = Assert.IsType<CallExpression>(Assert.Single(print.Arguments));
        Assert.Equal("max", max.Name);
        Assert.Collection(
            max.Arguments,
            argument => Assert.IsType<CallExpression>(argument),
            argument => Assert.IsType<IntegerLiteral>(argument),
            argument => Assert.IsType<CallExpression>(argument));
        CallExpression input = Assert.IsType<CallExpression>(max.Arguments[0]);
        Assert.Equal("inputInt", input.Name);
        Assert.Empty(input.Arguments);
        Assert.Equal(2, Assert.IsType<IntegerLiteral>(max.Arguments[1]).Value);
        CallExpression function = Assert.IsType<CallExpression>(max.Arguments[2]);
        Assert.Equal("f", function.Name);
        Assert.Equal(3, Assert.IsType<IntegerLiteral>(Assert.Single(function.Arguments)).Value);
    }

    [Theory]
    [MemberData(nameof(SemanticErrorData))]
    public void ParseProgram_SemanticRestrictions_AreNotCheckedByParser(string source)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        Assert.NotEmpty(program.Declarations);
    }

    [Theory]
    [MemberData(nameof(InvalidSyntaxData))]
    public void ParseProgram_InvalidSyntax_ThrowsSyntaxError(string source)
    {
        Parser parser = new(source);

        SyntaxError error = Assert.Throws<SyntaxError>(() => parser.ParseProgram());

        Assert.NotEmpty(error.Message);
    }
}