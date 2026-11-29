using System.Globalization;

using Lexing;

using static Parsing.ErrorException;

namespace Parsing;

public class Parser(string source, TextReader input, TextWriter output)
{
    private const long MinIntMagnitude = 2147483648L;
    private readonly Lexer _lexer = new(source ?? throw new ArgumentNullException(nameof(source)));
    private readonly TextReader _input = input ?? throw new ArgumentNullException(nameof(input));
    private readonly TextWriter _output = output ?? throw new ArgumentNullException(nameof(output));
    private Token? _current;

    public void ParseProgram()
    {
    }

    private Token Peek()
    {
        if (_current is Token current)
        {
            return current;
        }

        Token token = _lexer.NextToken();

        if (token.Type == TokenType.Error)
        {
            throw new SyntaxError(
                token.ErrorMessage ?? "Invalid token",
                token.Position);
        }

        _current = token;
        return token;
    }

    private Token Advance()
    {
        Token token = Peek();
        _current = null;
        return token;
    }
}