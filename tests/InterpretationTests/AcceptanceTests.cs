using Xunit;

namespace InterpretationTests;

public partial class AcceptanceTests
{
    [Theory]
    [MemberData(nameof(BasicProgramData))]
    [MemberData(nameof(ArithmeticData))]
    [MemberData(nameof(FloatArithmeticData))]
    [MemberData(nameof(FloatComparisonData))]
    [MemberData(nameof(NumericConversionData))]
    [MemberData(nameof(RemainderData))]
    [MemberData(nameof(BuiltinFunctionData))]
    [MemberData(nameof(VariableAndScopeData))]
    [MemberData(nameof(UserFunctionData))]
    [MemberData(nameof(ReturnData))]
    [MemberData(nameof(ExitCodeData))]
    [MemberData(nameof(MultiLineSourceData))]
    [MemberData(nameof(BooleanData))]
    [MemberData(nameof(IfStatementData))]
    [MemberData(nameof(WhileStatementData))]
    [MemberData(nameof(ForStatementData))]
    [MemberData(nameof(BreakStatementData))]
    public void Run_ValidProgram_WritesExpectedOutput(string source, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

        AssertSuccessfulRun(result, expectedOutput);
    }

    [Theory]
    [MemberData(nameof(IntegerInputData))]
    [MemberData(nameof(InputEvaluationData))]
    [MemberData(nameof(CompleteProgramData))]
    public void Run_ProgramWithInput_WritesExpectedOutput(string source, string input, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, input);

        AssertSuccessfulRun(result, expectedOutput);
    }

    [Theory]
    [MemberData(nameof(ProgramSyntaxErrorData))]
    [MemberData(nameof(ExpressionSyntaxErrorData))]
    [MemberData(nameof(IntegerLiteralErrorData))]
    public void Run_SyntaxError_ReportsPositionAndMessage(
        string source, int line, int column, string messagePart)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(string.Empty, result.Output);
        AssertDiagnostic(result, line, column, "syntax error", messagePart);
    }

    [Theory]
    [MemberData(nameof(LexicalErrorData))]
    public void Run_LexicalError_ReportsPositionAndMessage(
        string source, int line, int column, string messagePart)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(string.Empty, result.Output);
        AssertDiagnostic(result, line, column, "lexical error", messagePart);
    }

    [Theory]
    [MemberData(nameof(ArithmeticErrorData))]
    [MemberData(nameof(InputErrorData))]
    public void Run_RuntimeError_ReportsPositionAndMessage(
        string source, string input, int line, int column, string messagePart, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result =
            InterpreterTestRunner.RunSource(source, input);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        AssertDiagnostic(result, line, column, "runtime error", messagePart);
    }

    [Theory]
    [MemberData(nameof(SemanticErrorData))]
    [MemberData(nameof(BooleanTypeErrorData))]
    [MemberData(nameof(BooleanOperatorErrorData))]
    [MemberData(nameof(NumericTypeErrorData))]
    [MemberData(nameof(NumericFunctionErrorData))]
    [MemberData(nameof(FunctionCallErrorData))]
    [MemberData(nameof(NameResolutionErrorData))]
    [MemberData(nameof(ReturnAndVoidErrorData))]
    [MemberData(nameof(WholeProgramSemanticErrorData))]
    public void Run_SemanticError_ReportsPositionAndMessage(
        string source, int line, int column, string messagePart)
    {
        const string input = "7\n8\n";
        using StringReader stdin = new(input);

        InterpreterTestRunner.RunResult result =
            InterpreterTestRunner.RunSource(source, stdin);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(string.Empty, result.Output);
        AssertDiagnostic(result, line, column, "semantic error", messagePart);
        Assert.Equal(input, stdin.ReadToEnd());
    }

    [Theory]
    [MemberData(nameof(ReadConsumptionData))]
    public void Run_Read_ConsumesOneLinePerCall(
        string source, string input, string expectedOutput, string expectedRemainingInput)
    {
        using StringReader stdin = new(input);

        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, stdin);

        AssertSuccessfulRun(result, expectedOutput);
        Assert.Equal(expectedRemainingInput, stdin.ReadToEnd());
    }

    [Theory]
    [MemberData(nameof(ShortCircuitData))]
    public void Run_LogicalOperators_EvaluateRightOperandOnlyWhenNeeded(
        string source, string input, string expectedOutput, string expectedRemainingInput)
    {
        using StringReader stdin = new(input);

        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, stdin);

        AssertSuccessfulRun(result, expectedOutput);
        Assert.Equal(expectedRemainingInput, stdin.ReadToEnd());
    }

    [Theory]
    [MemberData(nameof(FrontEndStopsBeforeExecutionData))]
    [MemberData(nameof(RuntimeStopsOnErrorData))]
    public void Run_Error_PreservesExpectedInputAndOutput(
        string source,
        string input,
        int line,
        int column,
        string expectedErrorKind,
        string messagePart,
        string expectedOutput,
        string expectedRemainingInput)
    {
        using StringReader stdin = new(input);

        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, stdin);

        Assert.Equal(1, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        AssertDiagnostic(result, line, column, expectedErrorKind, messagePart);
        Assert.Equal(expectedRemainingInput, stdin.ReadToEnd());
    }

    private static string BranchOn(string condition)
    {
        return $"int main() {{ if ({condition}) {{ printInt(1); }} else {{ printInt(0); }} }}";
    }

    private static void AssertSuccessfulRun(
        InterpreterTestRunner.RunResult result, string expectedOutput)
    {
        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    private static void AssertDiagnostic(
        InterpreterTestRunner.RunResult result, int line, int column, string kind, string messagePart)
    {
        string prefix = $"{result.SourcePath}:{line}:{column}: {kind}: ";
        using StringReader stderr = new(result.Error);
        string diagnostic = stderr.ReadLine() ?? string.Empty;

        Assert.StartsWith(prefix, diagnostic, StringComparison.Ordinal);
        Assert.Contains(messagePart, diagnostic[prefix.Length..], StringComparison.Ordinal);
        Assert.Null(stderr.ReadLine());
    }
}