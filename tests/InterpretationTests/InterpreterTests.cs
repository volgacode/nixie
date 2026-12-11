using Interpretation;

using Xunit;

namespace InterpretationTests;

public class InterpreterTests
{
    private static readonly string[] TooManyArguments = ["first.nix", "second.nix"];
    private static readonly string UsageMessage = "Usage: nixie <program.nix>" + Environment.NewLine;

    public static TheoryData<string[], string> InvalidArgumentsData() => new()
    {
        { Array.Empty<string>(), UsageMessage },
        { TooManyArguments, UsageMessage },
    };

    public static TheoryData<string, bool, string> Utf8EncodingData() => new()
    {
        { "int main() { printInt(1); }", false, "1\n" },
        { "int main() { printInt(1); }", true, "1\n" },
    };

    public static TheoryData<bool> MissingFileData() => new()
    {
        true,
        false,
    };

    public static TheoryData<string, int> MainData() => new()
    {
        { "int main() {}", 0 },
        { "int main() { int = 1; }", 1 },
    };

    [Theory]
    [MemberData(nameof(Utf8EncodingData))]
    public void Run_Utf8Source_IsAccepted(string source, bool withBom, string expectedOutput)
    {
        InterpreterTestRunner.RunResult result = InterpreterTestRunner.RunSource(source, withBom: withBom);

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expectedOutput, result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Theory]
    [MemberData(nameof(MissingFileData))]
    public void Run_MissingFile_ReportsToStderrAndReturnsTwo(bool parentDirectoryExists)
    {
        string tempDirectory = Path.GetTempPath();
        string uniqueName = Guid.NewGuid().ToString();

        string path = parentDirectoryExists
            ? Path.Combine(tempDirectory, uniqueName + ".nix")
            : Path.Combine(tempDirectory, uniqueName, "missing.nix");

        using StringReader stdin = new(string.Empty);

        InterpreterTestRunner.RunResult result = InterpreterTestRunner.Run([path], stdin);

        Assert.Equal(2, result.ExitCode);
        Assert.Equal(string.Empty, result.Output);
        Assert.Equal($"{path}: cannot read file{Environment.NewLine}", result.Error);
    }

    [Theory]
    [MemberData(nameof(InvalidArgumentsData))]
    public void Run_WrongArgumentCount_PrintsUsageAndReturnsTwo(string[] args, string expectedError)
    {
        using StringReader stdin = new(string.Empty);

        InterpreterTestRunner.RunResult result = InterpreterTestRunner.Run(args, stdin);

        Assert.Equal(2, result.ExitCode);
        Assert.Equal(string.Empty, result.Output);
        Assert.Equal(expectedError, result.Error);
    }

    [Theory]
    [MemberData(nameof(MainData))]
    public void Main_Program_ReturnsExpectedExitCode(
    string source, int expectedExitCode)
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            Path.GetRandomFileName() + ".nix");

        try
        {
            File.WriteAllText(path, source);

            int exitCode = Interpreter.Main([path]);

            Assert.Equal(expectedExitCode, exitCode);
        }
        finally
        {
            File.Delete(path);
        }
    }
}