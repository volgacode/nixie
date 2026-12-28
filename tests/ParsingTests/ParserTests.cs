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
        { "int main() {} void show(int x) {} int f(int a, int b) {}", new[] { "main", "show", "f" } },
        { "void show(int x) {} int f(int a, int b) {} int main() {}", new[] { "show", "f", "main" } },
        { "int main() {} int main() {}", new[] { "main", "main" } },
    };

    public static TheoryData<string, string, AstType, string[]> FunctionDeclarationData() => new()
    {
        { "int main() {}", "main", AstType.Int, Array.Empty<string>() },
        { "void show(int x) {}", "show", AstType.Void, new[] { "x" } },
        { "int f(int a, int b) {}", "f", AstType.Int, new[] { "a", "b" } },
        { "void reset() {}", "reset", AstType.Void, Array.Empty<string>() },
        { "int sum(int a, int b, int c) {}", "sum", AstType.Int, new[] { "a", "b", "c" } },
        { "int f() {}", "f", AstType.Int, Array.Empty<string>() },
        { "void main() {}", "main", AstType.Void, Array.Empty<string>() },
        { "int main(int x) {}", "main", AstType.Int, new[] { "x" } },
    };

    public static TheoryData<string, string, int, BinaryOperator, int> VariableAndAssignmentData() => new()
    {
        { "int main() { int x = 5; x = x + 2; printInt(x); }", "x", 5, BinaryOperator.Add, 2 },
        { "int main() { int value = 10; value = value - 3; printInt(value); }", "value", 10, BinaryOperator.Subtract, 3 },
    };

    public static TheoryData<string, int> SingleNestedBlockData() => new()
    {
        { "void f() { { return; } } int main() { {} return 0; }", 0 },
    };

    public static TheoryData<string, int> DoubleNestedBlockData() => new()
    {
        { "void f() { { { return; } } } int main() { {} return 42; }", 42 },
    };

    public static TheoryData<string, string, int, string, int> FunctionCallData() => new()
    {
        { "int main() { printInt(max(inputInt(), 2, f(3))); }", "max", 2, "f", 3 },
        { "int main() { printInt(min(inputInt(), 10, abs(5))); }", "min", 10, "abs", 5 },
    };

    public static TheoryData<string> ExpressionStatementData() => new()
    {
        "int main() { x; }",
        "int main() { x + 5; }",
        "int main() { x * 5; }",
        "int main() { (x); }",
        "int main() { 5; }",
        "int main() { -x; }",
        "int main() { 1 < 2; }",
    };

    public static TheoryData<string, BinaryOperator, BinaryOperator> CallExpressionStatementData() => new()
    {
        { "int main() { f() + 2 * 3; }", BinaryOperator.Add, BinaryOperator.Multiply },
        { "int main() { f() - 2 / 3; }", BinaryOperator.Subtract, BinaryOperator.Divide },
        { "int main() { f() == 2 + 3; }", BinaryOperator.Equal, BinaryOperator.Add },
    };

    public static TheoryData<string, BinaryOperator> BinaryOperatorData() => new()
    {
        { "int main() { return 8 + 2; }", BinaryOperator.Add },
        { "int main() { return 8 - 2; }", BinaryOperator.Subtract },
        { "int main() { return 8 * 2; }", BinaryOperator.Multiply },
        { "int main() { return 8 / 2; }", BinaryOperator.Divide },
        { "int main() { return 8 == 2; }", BinaryOperator.Equal },
        { "int main() { return 8 != 2; }", BinaryOperator.NotEqual },
        { "int main() { return 8 < 2; }", BinaryOperator.Less },
        { "int main() { return 8 <= 2; }", BinaryOperator.LessOrEqual },
        { "int main() { return 8 > 2; }", BinaryOperator.Greater },
        { "int main() { return 8 >= 2; }", BinaryOperator.GreaterOrEqual },
        { "int main() { return 8 % 2; }", BinaryOperator.Remainder },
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
        {
            "int main() { return 10 + 3 <= 2 * 4; }",
            BinaryOperator.LessOrEqual,
            BinaryOperator.Add,
            BinaryOperator.Multiply
        },
    };

    public static TheoryData<string, BinaryOperator> LogicalExpressionTreeData() => new()
    {
        { "true && false && true", BinaryOperator.And },
        { "true || false || true", BinaryOperator.Or },
    };

    public static TheoryData<string> IfWithoutElseData() => new()
    {
        "if (ready) { return 1; }",
    };

    public static TheoryData<string> IfWithElseData() => new()
    {
        "if (ready) { return 1; } else { return 2; }",
    };

    public static TheoryData<string, bool> WhileStatementData() => new()
    {
        { "while (!true) { break; }", true },
        { "while (!false) { break; }", false },
    };

    public static TheoryData<string, int, int> ForStatementData() => new()
    {
        { "i", 0, 3 },
        { "index", 2, 7 },
    };

    public static TheoryData<string, double> FloatLiteralData() => new()
    {
        { "0.5", 0.5 },
        { "003.50", 3.5 },
        { "16777217.0", 16777217.0 },
    };

    public static TheoryData<string, int, int, string> InvalidSyntaxData() => new()
    {
        { "int main() { void x = 1; }", 1, 14, "Expected expression but found 'void'" },
        { "int main() { int f() {} }", 1, 19, "Expected '=' but found '('" },
        { "int main() { f(x = 2); }", 1, 18, "Expected ')' but found '='" },
        { "int main() { f(1,); }", 1, 18, "Expected expression but found ')'" },
        { "int main() { return 1 }", 1, 23, "Expected ';' but found '}'" },
        { "int f(int x,) {} int main() {}", 1, 13, "Expected 'int', 'float' or 'bool' but found ')'" },
        { "int f(void x) {} int main() {}", 1, 7, "Expected 'int', 'float' or 'bool' but found 'void'" },
        { "int main() { return 2147483648; }", 1, 21, "Integer literal '2147483648' is out of range" },
        { "int main() { return -2147483648; }", 1, 22, "Integer literal '2147483648' is out of range" },
        { "int main() { int = 1; }", 1, 18, "Expected identifier but found '='" },
        { "int main() { a < b < c; }", 1, 20, "Expected ';' but found '<'" },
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

    public static TheoryData<string, string> CallWithoutArgumentsData() => new()
    {
        { "int main() { unknown(); }", "unknown" },
        { "int main() { min(); }", "min" },
    };

    public static TheoryData<string> CallInAdditionData() => new()
    {
        "int main() { printInt(1) + 2; }",
    };

    public static TheoryData<string> LiteralAssignmentData() => new()
    {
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
        Assert.All(function.Parameters, parameter => Assert.Equal(AstType.Int, parameter.ValueType));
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
        Assert.Equal(AstType.Int, declaration.ValueType);
        Assert.Equal(expectedInitializer, Assert.IsType<IntegerLiteral>(declaration.Initializer).Value);
        AssignmentStatement assignment = Assert.IsType<AssignmentStatement>(main.Body.Statements[1]);
        Assert.Equal(expectedName, assignment.Name);
        BinaryExpression value = Assert.IsType<BinaryExpression>(assignment.Value);
        Assert.Equal(expectedOperator, value.Operator);
        Assert.Equal(expectedName, Assert.IsType<VariableExpression>(value.Left).Name);
        Assert.Equal(expectedOperand, Assert.IsType<IntegerLiteral>(value.Right).Value);
        ExpressionStatement callStatement = Assert.IsType<ExpressionStatement>(main.Body.Statements[2]);
        CallExpression call = Assert.IsType<CallExpression>(callStatement.Expression);
        Assert.Equal("printInt", call.Name);
        Assert.Equal(expectedName, Assert.IsType<VariableExpression>(Assert.Single(call.Arguments)).Name);
    }

    [Theory]
    [MemberData(nameof(SingleNestedBlockData))]
    public void ParseProgram_SingleNestedBlock_PreservesReturn(
        string source, int expectedReturnValue)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        Assert.Equal(2, program.Declarations.Count);
        BlockStatement body = program.Declarations[0].Body;
        BlockStatement block = Assert.IsType<BlockStatement>(Assert.Single(body.Statements));
        ReturnStatement emptyReturn = Assert.IsType<ReturnStatement>(Assert.Single(block.Statements));
        Assert.Null(emptyReturn.Expression);

        AssertEmptyBlockAndReturn(program.Declarations[1], expectedReturnValue);
    }

    [Theory]
    [MemberData(nameof(DoubleNestedBlockData))]
    public void ParseProgram_DoubleNestedBlock_PreservesReturn(
        string source, int expectedReturnValue)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        Assert.Equal(2, program.Declarations.Count);
        BlockStatement body = program.Declarations[0].Body;
        BlockStatement outer = Assert.IsType<BlockStatement>(Assert.Single(body.Statements));
        BlockStatement inner = Assert.IsType<BlockStatement>(Assert.Single(outer.Statements));
        ReturnStatement emptyReturn = Assert.IsType<ReturnStatement>(Assert.Single(inner.Statements));
        Assert.Null(emptyReturn.Expression);

        AssertEmptyBlockAndReturn(program.Declarations[1], expectedReturnValue);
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
    [MemberData(nameof(InvalidSyntaxData))]
    public void ParseProgram_InvalidSyntax_ThrowsSyntaxError(
        string source, int expectedLine, int expectedColumn, string expectedMessage)
    {
        Parser parser = new(source);

        SyntaxError error = Assert.Throws<SyntaxError>(() => parser.ParseProgram());

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(expectedLine, error.Position.Line);
        Assert.Equal(expectedColumn, error.Position.Column);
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
    [MemberData(nameof(ExpressionStatementData))]
    public void ParseProgram_ExpressionFollowedBySemicolon_BuildsExpressionStatement(string source)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        Assert.IsType<ExpressionStatement>(Assert.Single(main.Body.Statements));
    }

    [Theory]
    [MemberData(nameof(CallExpressionStatementData))]
    public void ParseProgram_ExpressionStatement_PreservesCallAndPrecedence(
        string source, BinaryOperator expectedRoot, BinaryOperator expectedRight)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(Assert.Single(main.Body.Statements));
        BinaryExpression root = Assert.IsType<BinaryExpression>(statement.Expression);
        Assert.Equal(expectedRoot, root.Operator);
        CallExpression call = Assert.IsType<CallExpression>(root.Left);
        Assert.Equal("f", call.Name);
        Assert.Empty(call.Arguments);
        BinaryExpression right = Assert.IsType<BinaryExpression>(root.Right);
        Assert.Equal(expectedRight, right.Operator);
        Assert.Equal(2, Assert.IsType<IntegerLiteral>(right.Left).Value);
        Assert.Equal(3, Assert.IsType<IntegerLiteral>(right.Right).Value);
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

    [Theory]
    [MemberData(nameof(LogicalExpressionTreeData))]
    public void ParseProgram_LogicalExpressionTree_IsLeftAssociative(
        string expression, BinaryOperator expectedOperator)
    {
        Parser parser = new($"int main() {{ {expression}; }}");

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        ExpressionStatement statement =
            Assert.IsType<ExpressionStatement>(Assert.Single(main.Body.Statements));

        BinaryExpression root = Assert.IsType<BinaryExpression>(statement.Expression);
        BinaryExpression left = Assert.IsType<BinaryExpression>(root.Left);

        Assert.Equal(expectedOperator, root.Operator);
        Assert.Equal(expectedOperator, left.Operator);

        Assert.True(Assert.IsType<BooleanLiteral>(left.Left).Value);
        Assert.False(Assert.IsType<BooleanLiteral>(left.Right).Value);
        Assert.True(Assert.IsType<BooleanLiteral>(root.Right).Value);
    }

    [Theory]
    [MemberData(nameof(IfWithoutElseData))]
    public void ParseProgram_IfWithoutElse_HasNoElseBlock(string source)
    {
        Parser parser = new($"int main() {{ {source} }}");

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        IfStatement branch = Assert.IsType<IfStatement>(Assert.Single(main.Body.Statements));
        Assert.Equal("ready", Assert.IsType<VariableExpression>(branch.Condition).Name);
        AssertSingleReturnValue(branch.ThenBlock, 1);
        Assert.Null(branch.ElseBlock);
    }

    [Theory]
    [MemberData(nameof(IfWithElseData))]
    public void ParseProgram_IfWithElse_PreservesBothBranches(string source)
    {
        Parser parser = new($"int main() {{ {source} }}");

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        IfStatement branch = Assert.IsType<IfStatement>(Assert.Single(main.Body.Statements));
        Assert.Equal("ready", Assert.IsType<VariableExpression>(branch.Condition).Name);
        AssertSingleReturnValue(branch.ThenBlock, 1);
        Assert.NotNull(branch.ElseBlock);
        AssertSingleReturnValue(branch.ElseBlock, 2);
    }

    [Theory]
    [MemberData(nameof(WhileStatementData))]
    public void ParseProgram_WhileStatement_PreservesNegationAndBreak(
        string source, bool expectedOperand)
    {
        Parser parser = new($"int main() {{ {source} }}");

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        WhileStatement loop = Assert.IsType<WhileStatement>(Assert.Single(main.Body.Statements));

        UnaryExpression condition = Assert.IsType<UnaryExpression>(loop.Condition);
        Assert.Equal(UnaryOperator.Not, condition.Operator);
        Assert.Equal(expectedOperand, Assert.IsType<BooleanLiteral>(condition.Operand).Value);

        Assert.IsType<BreakStatement>(Assert.Single(loop.Body.Statements));
    }

    [Theory]
    [MemberData(nameof(ForStatementData))]
    public void ParseProgram_ForStatement_PreservesHeaderAndBody(
        string name, int start, int limit)
    {
        string source = $$"""
            int main() {
                for (int {{name}} = {{start}}; {{name}} < {{limit}}; {{name}} = {{name}} + 1) {
                    break;
                }
            }
            """;
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        ForStatement loop = Assert.IsType<ForStatement>(Assert.Single(main.Body.Statements));

        Assert.Equal(name, loop.Initializer.Name);
        Assert.Equal(AstType.Int, loop.Initializer.ValueType);
        Assert.Equal(start, Assert.IsType<IntegerLiteral>(loop.Initializer.Initializer).Value);

        BinaryExpression condition = Assert.IsType<BinaryExpression>(loop.Condition);
        Assert.Equal(BinaryOperator.Less, condition.Operator);
        Assert.Equal(name, Assert.IsType<VariableExpression>(condition.Left).Name);
        Assert.Equal(limit, Assert.IsType<IntegerLiteral>(condition.Right).Value);

        Assert.Equal(name, loop.Step.Name);
        BinaryExpression step = Assert.IsType<BinaryExpression>(loop.Step.Value);
        Assert.Equal(BinaryOperator.Add, step.Operator);
        Assert.Equal(name, Assert.IsType<VariableExpression>(step.Left).Name);
        Assert.Equal(1, Assert.IsType<IntegerLiteral>(step.Right).Value);

        Assert.IsType<BreakStatement>(Assert.Single(loop.Body.Statements));
    }

    [Theory]
    [MemberData(nameof(FloatLiteralData))]
    public void ParseProgram_FloatLiteral_PreservesValue(string literal, double expected)
    {
        Parser parser = new($"float f() {{ return {literal}; }}");

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration function = Assert.Single(program.Declarations);
        Assert.Equal(AstType.Float, function.ReturnType);

        ReturnStatement statement =
            Assert.IsType<ReturnStatement>(Assert.Single(function.Body.Statements));

        Assert.Equal(expected, Assert.IsType<FloatLiteral>(statement.Expression).Value);
    }

    [Theory]
    [MemberData(nameof(CallWithoutArgumentsData))]
    public void ParseProgram_InvalidFunctionCall_PreservesCall(string source, string expectedName)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(Assert.Single(main.Body.Statements));

        CallExpression call = Assert.IsType<CallExpression>(statement.Expression);

        Assert.Equal(expectedName, call.Name);
        Assert.Empty(call.Arguments);
    }

    [Theory]
    [MemberData(nameof(CallInAdditionData))]
    public void ParseProgram_VoidCallInExpression_PreservesExpression(string source)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(Assert.Single(main.Body.Statements));

        BinaryExpression binary = Assert.IsType<BinaryExpression>(statement.Expression);

        Assert.Equal(BinaryOperator.Add, binary.Operator);

        CallExpression call = Assert.IsType<CallExpression>(binary.Left);

        Assert.Equal("printInt", call.Name);
        Assert.Equal(1, Assert.IsType<IntegerLiteral>(Assert.Single(call.Arguments)).Value);
        Assert.Equal(2, Assert.IsType<IntegerLiteral>(binary.Right).Value);
    }

    [Theory]
    [MemberData(nameof(LiteralAssignmentData))]
    public void ParseProgram_UndeclaredVariableAssignment_PreservesAssignment(string source)
    {
        Parser parser = new(source);

        ProgramNode program = parser.ParseProgram();

        FunctionDeclaration main = Assert.Single(program.Declarations);
        AssignmentStatement assignment = Assert.IsType<AssignmentStatement>(Assert.Single(main.Body.Statements));

        Assert.Equal("x", assignment.Name);
        Assert.Equal(1, Assert.IsType<IntegerLiteral>(assignment.Value).Value);
    }

    private static void AssertEmptyBlockAndReturn(FunctionDeclaration main, int expectedValue)
    {
        Assert.Equal(2, main.Body.Statements.Count);
        BlockStatement emptyBlock = Assert.IsType<BlockStatement>(main.Body.Statements[0]);
        Assert.Empty(emptyBlock.Statements);
        ReturnStatement statement = Assert.IsType<ReturnStatement>(main.Body.Statements[1]);
        Assert.Equal(expectedValue, Assert.IsType<IntegerLiteral>(statement.Expression).Value);
    }

    private static void AssertSingleReturnValue(BlockStatement block, int expectedValue)
    {
        ReturnStatement statement = Assert.IsType<ReturnStatement>(Assert.Single(block.Statements));
        Assert.Equal(expectedValue, Assert.IsType<IntegerLiteral>(statement.Expression).Value);
    }
}