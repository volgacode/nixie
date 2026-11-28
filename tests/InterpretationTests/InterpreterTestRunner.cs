using Interpretation;

using System.Text;

namespace InterpreterTestRunner;

internal static class InterpreterTestRunner
{
    public static RunResult RunSource(string source, string input = "", bool withBom = false)
    {
        using StringReader stdin = new(input);
        return RunSource(source, stdin, withBom);
    }

    public static RunResult RunSource(string source, TextReader stdin, bool withBom = false)
    {
        string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".nix");

        try
        {
            File.WriteAllText(path, source, new UTF8Encoding(withBom));
            return Run([path], stdin);
        }
        finally
        {
            File.Delete(path);
        }
    }

    public static RunResult Run(string[] args, TextReader stdin)
    {
        using StringWriter stdout = new();
        using StringWriter stderr = new();

        int exitCode = Interpreter.Run(args, stdin, stdout, stderr);

        return new RunResult(exitCode, stdout.ToString(), stderr.ToString(), args.Length == 1 ? args[0] : null);
    }

    internal readonly record struct RunResult(int ExitCode, string Output, string Error, string? SourcePath);
}