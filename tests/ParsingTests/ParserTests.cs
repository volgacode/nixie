using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using Parsing;

using Xunit;

using static Diagnostics.ErrorException;

namespace ParsingTests;

public class ParserTests
{
    public static TheoryData<string, string[]> FunctionOrderData() => new()
    {
        { "void show(int x) {} int main() {} int f(int a, int b) {}", new[] { "show", "main", "f" } },
    };

    public static TheoryData<string, string, AstType, string[]> FunctionDeclarationData() => new()
    {
        { "int main() {}", "main", AstType.Int, Array.Empty<string>() },
        { "void show(int x) {}", "show", AstType.Void, new[] { "x" } },
        { "int f(int a, int b) {}", "f", AstType.Int, new[] { "a", "b" } },
        { "void reset() {}", "reset", AstType.Void, Array.Empty<string>() },
        { "int sum(int a, int b, int c) {}", "sum", AstType.Int, new[] { "a", "b", "c" } },
    };

    public static TheoryData<string, string, int, BinaryOperator, int> VariableAndAssignmentData() => new()
    {
        { "int main() { int x = 5; x = x + 2; printInt(x); }", "x", 5, BinaryOperator.Add, 2 },
        { "int main() { int value = 10; value = value - 3; printInt(value); }", "value", 10, BinaryOperator.Subtract, 3 },
    };

    public static TheoryData<string, int, int> NestedBlocksAndReturnData() => new()
    {
        { "void f() { { return; } } int main() { {} return 0; }", 1, 0 },
        { "void f() { { { return; } } } int main() { {} return 42; }", 2, 42 },
    };

    public static TheoryData<string, string, int, string, int> FunctionCallData() => new()
    {
        { "int main() { printInt(max(inputInt(), 2, f(3))); }", "max", 2, "f", 3 },
        { "int main() { printInt(min(inputInt(), 10, abs(5))); }", "min", 10, "abs", 5 },
    };

    public static TheoryData<string, Type> StatementData() => new()
    {
        { "int main() { x = 5; }", typeof(AssignmentStatement) },
        { "int main() { x; }", typeof(ExpressionStatement) },
        { "int main() { x + 5; }", typeof(ExpressionStatement) },
        { "int main() { x * 5; }", typeof(ExpressionStatement) },
        { "int main() { (x); }", typeof(ExpressionStatement) },
        { "int main() { f(); }", typeof(ExpressionStatement) },
        { "int main() { 5; }", typeof(ExpressionStatement) },
        { "int main() { -x; }", typeof(ExpressionStatement) },
        { "int main() { f() + 2 * 3; }", typeof(ExpressionStatement) },
    };

    public static TheoryData<string, BinaryOperator> BinaryOperatorData() => new()
    {
        { "int main() { return 8 + 2; }", BinaryOperator.Add },
        { "int main() { return 8 - 2; }", BinaryOperator.Subtract },
        { "int main() { return 8 * 2; }", BinaryOperator.Multiply },
        { "int main() { return 8 / 2; }", BinaryOperator.Divide },
    };

    public static TheoryData<string, int> UnaryOperatorData() => new()
    {
        { "int main() { return -5; }", 5 },
        { "int main() { return - 5; }", 5 },
        { "int main() { return -(5); }", 5 },
        { "int main() { return -0; }", 0 },
        { "int main() { return -2147483647; }", int.MaxValue },
        { "int main() { return -0002147483647; }", int.MaxValue },
    };

    public static TheoryData<string, BinaryOperator, BinaryOperator, BinaryOperator> BinaryExpressionTreeData() => new()
    {
        {
            "int main() { return 10 - 3 - 2 * 4; }",
            BinaryOperator.Subtract,
            BinaryOperator.Subtract,
            BinaryOperator.Multiply
        },
        {
            "int main() { return 10 / 3 / (2 * 4); }",
            BinaryOperator.Divide,
            BinaryOperator.Divide,
            BinaryOperator.Multiply
        },
        {
            "int main() { return (10 + 3) * (2 - 4); }",
            BinaryOperator.Multiply,
            BinaryOperator.Add,
            BinaryOperator.Subtract
        },
    };

    public static TheoryData<string> InvalidSyntaxData() => new()
    {
        string.Empty,
        "int main() { int x; }",
        "int main() { void x = 1; }",
        "int main() { int f() {} }",
        "int main() { x = y = 2; }",
        "int main() { f(x = 2); }",
        "int main() { f(1,); }",
        "int main() { return 1 }",
        "int f(int x,) {} int main() {}",
        "int f(void x) {} int main() {}",
        "int main() {} }",
        "int main() { return 2147483648; }",
        "int main() { return -2147483648; }",
    };

    public static TheoryData<string> InvalidLexicalData() => new()
    {
        "@",
        "int main() {} @",
        "int main() { 1 & 2; }",
    };

    public static TheoryData<string, int, int> InvalidAssignmentTargetData() => new()
    {
        { "int main() { int x = 1; 5 = 2; }", 1, 27 },
        { "int main() { int x = 1; (x) = 2; }", 1, 29 },
        { "int main() { int x = 1; x + 1 = 2; }", 1, 31 },
        { "int main() { int x = 1; x * 2 = 2; }", 1, 31 },
        { "int main() { int x = 1; f() = 2; }", 1, 29 },
        { "int main() { int x = 1; -x = 2; }", 1, 28 },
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

    [Theory]
    [MemberData(nameof(FunctionOrderData))]
    public void ParseProgram_MultipleFunctions_PreservesOrder(string source, string[] expectedNames)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        IEnumerable<string> actualNames = program.Declarations
            .Select(declaration => declaration.Name);
        Assert.Equal(expectedNames, actualNames);
    }

    [Theory]
    [MemberData(nameof(FunctionDeclarationData))]
    public void ParseProgram_FunctionDeclaration_BuildsExpectedNode(
        string source, string expectedName, AstType expectedReturnType, string[] expectedParameterNames)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration function = Assert.Single(program.Declarations);
        Assert.Equal(expectedName, function.Name);
        Assert.Equal(expectedReturnType, function.ReturnType);
        Assert.Empty(function.Body.Statements);
        Assert.Equal(expectedParameterNames, function.Parameters.Select(parameter => parameter.Name));
        Assert.All(function.Parameters, parameter => Assert.Equal(AstType.Int, parameter.ParameterType));
    }

    [Theory]
    [MemberData(nameof(VariableAndAssignmentData))]
    public void ParseProgram_VariableAndAssignment_BuildsExpectedNodes(
        string source, string expectedName, int expectedInitializer, BinaryOperator expectedOperator, int expectedOperand)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        Assert.Equal(3, main.Body.Statements.Count);
        DeclarationStatement statement = Assert.IsType<DeclarationStatement>(main.Body.Statements[0]);
        VariableDeclaration declaration = statement.Declaration;
        Assert.Equal(expectedName, declaration.Name);
        Assert.Equal(AstType.Int, declaration.VariableType);
        Assert.Equal(expectedInitializer, Assert.IsType<IntegerLiteral>(declaration.Initializer).Value);
        AssignmentStatement assignment = Assert.IsType<AssignmentStatement>(main.Body.Statements[1]);
        Assert.Equal(expectedName, assignment.Name);
        BinaryExpression value = Assert.IsType<BinaryExpression>(assignment.Value);
        Assert.Equal(expectedOperator, value.Operator);
        Assert.Equal(expectedName, Assert.IsType<VariableExpression>(value.Left).Name);
        Assert.Equal(expectedOperand, Assert.IsType<IntegerLiteral>(value.Right).Value);
        ExpressionStatement print = Assert.IsType<ExpressionStatement>(main.Body.Statements[2]);
        CallExpression call = Assert.IsType<CallExpression>(print.Expression);
        Assert.Equal("printInt", call.Name);
        Assert.Equal(expectedName, Assert.IsType<VariableExpression>(Assert.Single(call.Arguments)).Name);
    }

    [Theory]
    [MemberData(nameof(NestedBlocksAndReturnData))]
    public void ParseProgram_NestedBlocksAndReturn_BuildsExpectedNodes(
        string source, int expectedDepth, int expectedReturnValue)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        Assert.Equal(2, program.Declarations.Count);
        FunctionDeclaration function = program.Declarations[0];
        BlockStatement block = function.Body;

        for (int i = 0; i < expectedDepth; i++)
        {
            block = Assert.IsType<BlockStatement>(Assert.Single(block.Statements));
        }

        ReturnStatement emptyReturn = Assert.IsType<ReturnStatement>(Assert.Single(block.Statements));
        Assert.Null(emptyReturn.Expression);
        FunctionDeclaration main = program.Declarations[1];
        Assert.Equal(2, main.Body.Statements.Count);
        BlockStatement emptyBlock = Assert.IsType<BlockStatement>(main.Body.Statements[0]);
        Assert.Empty(emptyBlock.Statements);
        ReturnStatement returnValue = Assert.IsType<ReturnStatement>(main.Body.Statements[1]);
        Assert.Equal(expectedReturnValue, Assert.IsType<IntegerLiteral>(returnValue.Expression).Value);
    }

    [Theory]
    [MemberData(nameof(FunctionCallData))]
    public void ParseProgram_FunctionCalls_PreservesArguments(
        string source, string expectedOuterName, int expectedLiteral, string expectedInnerName, int expectedInnerArgument)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(Assert.Single(main.Body.Statements));
        CallExpression print = Assert.IsType<CallExpression>(statement.Expression);
        Assert.Equal("printInt", print.Name);
        CallExpression outerCall = Assert.IsType<CallExpression>(Assert.Single(print.Arguments));
        Assert.Equal(expectedOuterName, outerCall.Name);
        Assert.Equal(3, outerCall.Arguments.Count);
        CallExpression input = Assert.IsType<CallExpression>(outerCall.Arguments[0]);
        Assert.Equal("inputInt", input.Name);
        Assert.Empty(input.Arguments);
        Assert.Equal(expectedLiteral, Assert.IsType<IntegerLiteral>(outerCall.Arguments[1]).Value);
        CallExpression innerCall = Assert.IsType<CallExpression>(outerCall.Arguments[2]);
        Assert.Equal(expectedInnerName, innerCall.Name);
        Assert.Equal(expectedInnerArgument, Assert.IsType<IntegerLiteral>(Assert.Single(innerCall.Arguments)).Value);
    }

    [Theory]
    [MemberData(nameof(BinaryOperatorData))]
    public void ParseProgram_BinaryExpression_BuildsExpectedOperator(string source, BinaryOperator expectedOperator)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        ReturnStatement statement = Assert.IsType<ReturnStatement>(Assert.Single(main.Body.Statements));
        BinaryExpression binary = Assert.IsType<BinaryExpression>(statement.Expression);
        Assert.Equal(expectedOperator, binary.Operator);
        Assert.Equal(8, Assert.IsType<IntegerLiteral>(binary.Left).Value);
        Assert.Equal(2, Assert.IsType<IntegerLiteral>(binary.Right).Value);
    }

    [Theory]
    [MemberData(nameof(UnaryOperatorData))]
    public void ParseProgram_UnaryExpression_BuildsNegateOperator(string source, int expectedOperand)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        ReturnStatement statement = Assert.IsType<ReturnStatement>(Assert.Single(main.Body.Statements));
        UnaryExpression unary = Assert.IsType<UnaryExpression>(statement.Expression);
        Assert.Equal(UnaryOperator.Negate, unary.Operator);
        Assert.Equal(expectedOperand, Assert.IsType<IntegerLiteral>(unary.Operand).Value);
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

    [Theory]
    [MemberData(nameof(InvalidLexicalData))]
    public void ParseProgram_InvalidLexicalInput_ThrowsLexicalError(string source)
    {
        Parser parser = new(source);

        LexicalError error = Assert.Throws<LexicalError>(() => parser.ParseProgram());

        Assert.NotEmpty(error.Message);
    }

    [Theory]
    [MemberData(nameof(InvalidAssignmentTargetData))]
    public void ParseProgram_InvalidAssignmentTarget_ThrowsSyntaxError(string source, int expectedLine, int expectedColumn)
    {
        Parser parser = new(source);

        SyntaxError error = Assert.Throws<SyntaxError>(() => parser.ParseProgram());

        Assert.Equal("Expected ';' but found '='", error.Message);
        Assert.Equal(expectedLine, error.Position.Line);
        Assert.Equal(expectedColumn, error.Position.Column);
    }

    [Theory]
    [MemberData(nameof(StatementData))]
    public void ParseProgram_Statement_BuildsExpectedNode(string source, Type expectedType)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        Assert.IsType(expectedType, Assert.Single(main.Body.Statements));
    }

    [Theory]
    [MemberData(nameof(BinaryExpressionTreeData))]
    public void ParseProgram_BinaryExpressionTree_BuildsExpectedStructure(
        string source, BinaryOperator expectedRootOperator, BinaryOperator expectedLeftOperator, BinaryOperator expectedRightOperator)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);

        ReturnStatement statement = Assert.IsType<ReturnStatement>(Assert.Single(main.Body.Statements));

        BinaryExpression root = Assert.IsType<BinaryExpression>(statement.Expression);
        BinaryExpression left = Assert.IsType<BinaryExpression>(root.Left);
        BinaryExpression right = Assert.IsType<BinaryExpression>(root.Right);

        Assert.Equal(expectedRootOperator, root.Operator);
        Assert.Equal(expectedLeftOperator, left.Operator);
        Assert.Equal(expectedRightOperator, right.Operator);

        Assert.Equal(10, Assert.IsType<IntegerLiteral>(left.Left).Value);
        Assert.Equal(3, Assert.IsType<IntegerLiteral>(left.Right).Value);
        Assert.Equal(2, Assert.IsType<IntegerLiteral>(right.Left).Value);
        Assert.Equal(4, Assert.IsType<IntegerLiteral>(right.Right).Value);
    }
}