using Parsing;

namespace Interpretation;

public static class Interpreter
{
    private const int ExitSuccess = 0;
    private const int ExitProgramError = 1;
    private const int ExitUsageError = 2;

    public static int Main(string[] args)
    {
        return Run(args, Console.In, Console.Out, Console.Error);
    }

    public static int Run(string[] args, TextReader stdin, TextWriter stdout, TextWriter stderr)
    {
        if (args.Length != 1)
        {
            stderr.WriteLine("Usage: nixie <program.nix>");
            return ExitUsageError;
        }

        string path = args[0];
        string source;

        try
        {
            source = File.ReadAllText(path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            stderr.WriteLine($"{path}: cannot read file: {e.Message}");
            return ExitUsageError;
        }

        stdout.Flush();
        return ExitSuccess;
    }
}