using Xunit;

namespace InterpretationTests;

public class AcceptanceTests
{
    public static TheoryData<string, string> ProgramOutputData() => new()
    {
        { "int main() { }", string.Empty },
        { "int main() { print(0); }", "0\n" },
    };

    public static TheoryData<string, string, string> ReadData() => new()
    {
        { "int main() { print(read() * 2); }", "5\n", "10\n" },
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
    };

    public static TheoryData<string, string, int, int, string, string> RuntimeErrorData() => new()
    {
        { "int main() { print(1 / 0); }", string.Empty, 1, 22, "Division by zero", string.Empty },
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