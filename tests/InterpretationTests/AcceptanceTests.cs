using Xunit;

namespace InterpretationTests;

public class AcceptanceTests
{
    public static TheoryData<string, string> ProgramOutputData() => new()
    {
        { "int main() { }", string.Empty },
        { "int main() { print(0); }", "0\n" },
        { "int main() { print(0007); }", "7\n" },
        { "int main() { print(2147483647); }", "2147483647\n" },
        { "int main() { print(1); print(2); }", "1\n2\n" },
        { "int main() { print(0002147483647); }", "2147483647\n" },
        { "int main() { // comment\rprint(7); }", "7\n" },
        { "int main() { print(2 + 3); }", "5\n" },
        { "int main() { print(7 - 4); }", "3\n" },
        { "int main() { print(3 * 4); }", "12\n" },
        { "int main() { 1 + 2; }", string.Empty },
        { "int main() { print(1 + 2 * 3); }", "7\n" },
        { "int main() { print((1 + 2) * 3); }", "9\n" },
        { "int main() { print(2 * 3 + 4 * 5); }", "26\n" },
        { "int main() { print(10 - 3 - 2); }", "5\n" },
        { "int main() { print(100 / 10 / 5); }", "2\n" },
        { "int main() { print(8 / 2 * 3); }", "12\n" },
        { "int main() { print(7 / 2); }", "3\n" },
        { "int main() { print((((5)))); }", "5\n" },
        { "int main() { 1 + 2; print(3); }", "3\n" },
        { "int main() { print((((((((((5)))))))))); }", "5\n" },
        { "// program\nint main() {\n    print(8 / 2); // @ ignored\n}\n// end", "4\n" },
        { "int main() { print(1 + // comment\r\n2); }", "3\n" },
        { "int main() { print(-5); }", "-5\n" },
        { "int main() { print(10 + 7 * (2 * 3 + 4) + 5 + -5); }", "80\n" },
        { "int main() { print(-7 / 2); }", "-3\n" },
        { "int main() { print(7 / -2); }", "-3\n" },
        { "int main() { print(-7 / -2); }", "3\n" },
        { "int main() { print(--5); }", "5\n" },
        { "int main() { print(-(-5)); }", "5\n" },
        { "int main() { print(-2 * -3); }", "6\n" },
        { "int main() { print(1 - -1); }", "2\n" },
        { "int main() { print(-2147483648); }", "-2147483648\n" },
        { "int main() { print(- 2147483648); }", "-2147483648\n" },
        { "int main() { print(-2147483647 - 1); }", "-2147483648\n" },
        { "int main() { print(-2147483648 * 1); }", "-2147483648\n" },
        { "int main() { print(2147483647 + -2147483648); }", "-1\n" },
        { "int main() { print(-1234567); }", "-1234567\n" },
        { "int main() { print(-0002147483648); }", "-2147483648\n" },
        { "int main() { print(- - - 5); }", "-5\n" },
        { "int main() { print(- - - - 5); }", "5\n" },
        { "int main() { print(----------5); }", "5\n" },
        { "int main() { print(-----------5); }", "-5\n" },
        { "int main() { print(-(-(-(-5)))); }", "5\n" },
        { "int main() { print(-2147483648 / 1); }", "-2147483648\n" },
        { "int main() { print(-// comment\n5); }", "-5\n" },
        { "int main() { print(abs(-5)); }", "5\n" },
        { "int main() { print(abs(5)); }", "5\n" },
        { "int main() { print(abs(0)); }", "0\n" },
        { "int main() { print(min(7, 7)); }", "7\n" },
        { "int main() { print(max(7, 7)); }", "7\n" },
        { "int main() { print(min(3, 4)); }", "3\n" },
        { "int main() { print(max(3, 4)); }", "4\n" },
        { "int main() { print(max(4, 3)); }", "4\n" },
        { "int main() { print(min(-1, -2)); }", "-2\n" },
        { "int main() { print(max(1 + 2, 2 * 3)); }", "6\n" },
        { "int main() { print(abs(min(-3, 2))); }", "3\n" },
    };

    public static TheoryData<string, string, string> ReadData() => new()
    {
        { "int main() { print(read() * 2); }", "5\n", "10\n" },
        { "int main() { print(read() - read()); }", "10\n3\n", "7\n" },
        { "int main() { print(read() / read()); }", "12\n3\n", "4\n" },
        { "int main() { print(read()); }", "  42 \n", "42\n" },
        { "int main() { print(read()); }", "+7", "7\n" },
        { "int main() { print(read()); }", "-8\r\n", "-8\n" },
        { "int main() { print(read()); }", "2147483647\n", "2147483647\n" },
        { "int main() { print(read()); }", "-2147483648\n", "-2147483648\n" },
        { "int main() { read(); print(read()); }", "1\n2\n", "2\n" },
        { "int main() { print(read() + read()); }", "20\n22\n", "42\n" },
        { "int main() { print(min(read() - read(), read())); }", "10\n3\n8\n", "7\n" },
        { "int main() {\n    print(read() * read());\n    print(read() * read());\n}", "5\n8\n3\n7\n", "40\n21\n" },
        { "int main() { print(-read()); }", "5\n", "-5\n" },
    };

    public static TheoryData<string, int, int, string, string> SyntaxErrorData() => new()
    {
        { string.Empty, 1, 1, "Expected 'int' but found end of file", string.Empty },
        { "main() { }", 1, 1, "Expected 'int' but found 'main'", string.Empty },
        { "int foo() { }", 1, 5, "Expected 'main' but found 'foo'", string.Empty },
        { "void main() {}", 1, 1, "Expected 'int' but found 'void'", string.Empty },
        { "int Main() {}", 1, 5, "Expected 'main' but found 'Main'", string.Empty },
        { "int main {}", 1, 10, "Expected '(' but found '{'", string.Empty },
        { "int main()", 1, 11, "Expected '{' but found end of file", string.Empty },
        { "int main(int a) { }", 1, 10, "Expected ')' but found 'int'", string.Empty },
        { "int main() { } x", 1, 16, "Expected end of file but found 'x'", string.Empty },
        { "int main() {} int main() {}", 1, 15, "Expected end of file but found 'int'", string.Empty },
        { "@", 1, 1, "Unexpected character '@'", string.Empty },
        { "int main() {} @", 1, 15, "Unexpected character '@'", string.Empty },
        { "int main() { print(1) }", 1, 23, "Expected ';' but found '}'", string.Empty },
        { "int main() { print(1; }", 1, 21, "Expected ')' but found ';'", string.Empty },
        { "int main() { print(1);", 1, 23, "Expected '}' but found end of file", "1\n" },
        { "int main() { print(1); } }", 1, 26, "Expected end of file but found '}'", "1\n" },
        { "int main() { print(2147483648); }", 1, 20, "allowed only as an operand of unary '-'", string.Empty },
        { "int main() { print(2147483649); }", 1, 20, "out of range", string.Empty },
        { "int main() { print(99999999999999999999); }", 1, 20, "out of range", string.Empty },
        { "int main() { print(); }", 1, 20, "Expected expression but found ')'", string.Empty },
        { "int main() { print(1, 2); }", 1, 21, "Expected ')' but found ','", string.Empty },
        { "int main() { print(1 2); }", 1, 22, "Expected ')' but found '2'", string.Empty },
        { "int main() { print(1);; }", 1, 23, "Expected expression but found ';'", "1\n" },
        { "int main() { print(1); print(2) }", 1, 33, "Expected ';' but found '}'", "1\n" },
        { "int main() { print(1 @); }", 1, 22, "Unexpected character '@'", string.Empty },
        { "int main() { 1 + ; }", 1, 18, "Expected expression but found ';'", string.Empty },
        { "int main() { 1 + 2 }", 1, 20, "Expected ';' but found '}'", string.Empty },
        { "int main() { print(1 - 2147483648); }", 1, 24, "allowed only as an operand of unary '-'", string.Empty },
        { "int main() { print((1 + 2); }", 1, 27, "Expected ')' but found ';'", string.Empty },
        { "int main() { print(1) + 2; }", 1, 23, "Expected ';' but found '+'", string.Empty },
        { "int main() { print(*2); }", 1, 20, "Expected expression but found '*'", string.Empty },
        { "int main() { print(2 * * 3); }", 1, 24, "Expected expression but found '*'", string.Empty },
        { "int main() { 1 + print(2); }", 1, 18, "Expected expression but found 'print'", string.Empty },
        { "int main() { print(1); print(1 + ); print(2); }", 1, 34, "Expected expression but found ')'", "1\n" },
        { "int main() { print(1 + @); }", 1, 24, "Unexpected character '@'", string.Empty },
        { "int main() { print(-(2147483648)); }", 1, 22, "allowed only as an operand of unary '-'", string.Empty },
        { "int main() { print(+1); }", 1, 20, "Expected expression but found '+'", string.Empty },
        { "int main() { print(-2147483649); }", 1, 21, "out of range", string.Empty },
        { "int main() { print(0002147483648); }", 1, 20, "allowed only as an operand of unary '-'", string.Empty },
        { "int main() { min(1); }", 1, 19, "Expected ',' but found ')'", string.Empty },
        { "int main() { abs(); }", 1, 18, "Expected expression but found ')'", string.Empty },
        { "int main() { foo(1); }", 1, 14, "Expected expression but found 'foo'", string.Empty },
        { "int main() { main(); }", 1, 14, "Expected expression but found 'main'", string.Empty },
        { "int main() { abs(1, 2); }", 1, 19, "Expected ')' but found ','", string.Empty },
        { "int main() { max(1, 2, 3); }", 1, 22, "Expected ')' but found ','", string.Empty },
        { "int main() { read(1); }", 1, 19, "Expected ')' but found '1'", string.Empty },
        { "int main() { print(read(@)); }", 1, 25, "Unexpected character '@'", string.Empty },
        { "int main() { x = 1; }", 1, 14, "Expected expression but found 'x'", string.Empty },
        { "int main() { int x; }", 1, 14, "Expected expression but found 'int'", string.Empty },
        { "int main() { return 0; }", 1, 14, "Expected expression but found 'return'", string.Empty },
        { "int main() { true; }", 1, 14, "Expected expression but found 'true'", string.Empty },
        { "int main() { if (1) { } }", 1, 14, "Expected expression but found 'if'", string.Empty },
        { "int main() { {} }", 1, 14, "Expected expression but found '{'", string.Empty },
        { "int main() {\n    print(1);\n    print(2)\n}", 4, 1, "Expected ';' but found '}'", "1\n" },
        { "int main() { @ }", 1, 14, "Unexpected character '@'", string.Empty },
        { "int main() { print(1 & 2); }", 1, 22, "expected '&&'", string.Empty },
        { "int main() { print(1); $ }", 1, 24, "Unexpected character '$'", "1\n" },
        { "int main() { print(1 == 1); }", 1, 22, "Expected ')' but found '=='", string.Empty },
    };

    public static TheoryData<string, string, int, int, string, string> RuntimeErrorData() => new()
    {
        { "int main() { print(1 / 0); }", string.Empty, 1, 22, "Division by zero", string.Empty },
        { "int main() { print(5 / (3 - 3)); }", string.Empty, 1, 22, "Division by zero", string.Empty },
        { "int main() { print(2147483647 + 1); }", string.Empty, 1, 31, "Integer overflow in '+'", string.Empty },
        { "int main() { print(65536 * 65536); }", string.Empty, 1, 26, "Integer overflow in '*'", string.Empty },
        { "int main() { print(1); print(1 / 0); print(2); }", string.Empty, 1, 32, "Division by zero", "1\n" },
        { "int main() { 1 / 0; print(2); }", string.Empty, 1, 16, "Division by zero", string.Empty },
        { "int main() { print(-2147483648 + -1); }", string.Empty, 1, 32, "Integer overflow in '+'", string.Empty },
        { "int main() { print(-2147483648 - 1); }", string.Empty, 1, 32, "Integer overflow in '-'", string.Empty },
        { "int main() { print(0 - -2147483648); }", string.Empty, 1, 22, "Integer overflow in '-'", string.Empty },
        { "int main() { print(-2147483648 * 2); }", string.Empty, 1, 32, "Integer overflow in '*'", string.Empty },
        { "int main() { print(-2147483648 / -1); }", string.Empty, 1, 32, "Integer overflow in '/'", string.Empty },
        { "int main() { print(-(-2147483648)); }", string.Empty, 1, 20, "Integer overflow in '-'", string.Empty },
        { "int main() { print(--2147483648); }", string.Empty, 1, 20, "Integer overflow in '-'", string.Empty },
        { "int main() { print(2147483647 - -1); }", string.Empty, 1, 31, "Integer overflow in '-'", string.Empty },
        { "int main() { print(abs(-2147483648)); }", string.Empty, 1, 20, "Integer overflow in 'abs'", string.Empty },
        { "int main() { print(read()); }", string.Empty, 1, 20, "unexpected end of input", string.Empty },
        { "int main() { print(read()); }", "\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "abc\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "1 2\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "3000000000\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "-2147483649\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "   \n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "42\0\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "\v42\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "42\v\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "\u00A042\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "42\u00A0\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "\u200342\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "42\u2003\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "+\n", 1, 20, "not a valid 32-bit integer", string.Empty },
        { "int main() { print(read()); }", "-\n", 1, 20, "not a valid 32-bit integer", string.Empty },
    };

    public static TheoryData<string, string> MultiLineSourceData() => new()
    {
        { "int main()\n{\n    print(1);\n\tprint(2);\n}\n", "1\n2\n" },
        { "int main()\r\n{\r\n    print(1);\r\n\tprint(2);\r\n}\r\n", "1\n2\n" },
    };

    public static TheoryData<string, string, string, string> ReadConsumptionData() => new()
    {
        { "int main() { print(read()); }", "1\n2\n3\n", "1\n", "2" },
        { "int main() { print(read()); }", "-5\r\n7\r\n", "-5\n", "7" },
    };

    public static TheoryData<string, string, string, string, string> StopsOnErrorData() => new()
    {
        { "int main() { print(1); print(1 / 0); print(read()); }", "7\n", "runtime error", "1\n", "7" },
        { "int main() { @ print(read()); }", "7\n", "syntax error", string.Empty, "7" },
        { "int main() { print(1); print(2 + ); print(read()); }", "7\n", "syntax error", "1\n", "7" },
        { "int main() { print(read(@)); }", "7\n8\n", "syntax error: Unexpected character '@'", string.Empty, "7" },
        { "int main() { print(read()); print(2 + ); print(read()); }", "7\n8\n", "syntax error", "7\n", "8" },
        { "int main() { print(1); @ print(read()); }", "7\n", "syntax error: Unexpected character '@'", "1\n", "7" },
    };

    [Theory]
    [MemberData(nameof(ProgramOutputData))]
    public void Run_ValidProgram_WritesExpectedOutput(string source, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Theory]
    [MemberData(nameof(ReadData))]
    public void Run_Read_UsesInputLines(string source, string input, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, input);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Theory]
    [MemberData(nameof(MultiLineSourceData))]
    public void Run_MultiLineSource_IsAccepted(string source, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Theory]
    [MemberData(nameof(SyntaxErrorData))]
    public void Run_SyntaxError_ReportsPositionAndMessage(
    string source, int line, int column, string messagePart, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.StartsWith($"{result.SourcePath}:{line}:{column}: syntax error: ", result.Error, StringComparison.Ordinal);
        Assert.Contains(messagePart, result.Error);
    }

    [Theory]
    [MemberData(nameof(RuntimeErrorData))]
    public void Run_RuntimeError_ReportsPositionAndMessage(
        string source, string input, int line, int column, string messagePart, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, input);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.StartsWith($"{result.SourcePath}:{line}:{column}: runtime error: ", result.Error, StringComparison.Ordinal);
        Assert.Contains(messagePart, result.Error);
    }

    [Theory]
    [MemberData(nameof(ReadConsumptionData))]
    public void Run_Read_ConsumesOneLinePerCall(string source, string input, string expectedOutput, string nextLine)
    {
        using StringReader stdin = new(input);

        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, stdin);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
        Assert.Equal(nextLine, stdin.ReadLine());
    }

    [Theory]
    [MemberData(nameof(StopsOnErrorData))]
    public void Run_Error_StopsBeforeNextInstruction(
    string source, string input, string errorKind, string expectedOutput, string nextLine)
    {
        using StringReader stdin = new(input);

        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, stdin);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Contains(errorKind, result.Error);
        Assert.Equal(nextLine, stdin.ReadLine());
    }
}