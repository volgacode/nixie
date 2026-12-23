using Ast;

using Diagnostics;

using Execution;

using Parsing;

using Semantics;

using static Diagnostics.ErrorException;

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
            stderr.WriteLine($"{path}: cannot read file");
            return ExitUsageError;
        }

        try
        {
            Parser parser = new(source);
            ProgramNode program = parser.ParseProgram();

            SemanticAnalyzer.Analyze(program);

            AstEvaluator evaluator = new(stdin, stdout);
            program.Accept(evaluator);
            stdout.Flush();
            return ExitSuccess;
        }
        catch (RuntimeError e)
        {
            return ReportError(stdout, stderr, path, "runtime error", e);
        }
        catch (SemanticError e)
        {
            return ReportError(stdout, stderr, path, "semantic error", e);
        }
        catch (SyntaxError e)
        {
            return ReportError(stdout, stderr, path, "syntax error", e);
        }
        catch (LexicalError e)
        {
            return ReportError(stdout, stderr, path, "lexical error", e);
        }
    }

    private static int ReportError(TextWriter stdout, TextWriter stderr, string path, string kind, ErrorException error)
    {
        stdout.Flush();
        stderr.WriteLine($"{path}:{error.Position.Line}:{error.Position.Column}: {kind}: {error.Message}");
        return ExitProgramError;
    }
}