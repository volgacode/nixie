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
        Expect(TokenType.Int, "'int'");
        ExpectIdentifier("main");
        Expect(TokenType.LParen, "'('");
        Expect(TokenType.RParen, "')'");
        ParseBlock();
        Expect(TokenType.Eof, "end of file");
    }

    private void ParseBlock()
    {
        Expect(TokenType.LBrace, "'{'");
        Expect(TokenType.RBrace, "'}'");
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

    private bool Check(TokenType type)
    {
        return Peek().Type == type;
    }

    private bool IsIdentifier(string name)
    {
        Token token = Peek();
        return token.Type == TokenType.Identifier && token.Lexeme == name;
    }

    private void Skip()
    {
        _ = Advance();
    }

    private Token Advance()
    {
        Token token = Peek();
        _current = null;
        return token;
    }

    private void Expect(TokenType type, string description)
    {
        if (!Check(type))
        {
            throw UnexpectedToken(description);
        }

        Skip();
    }

    private void ExpectIdentifier(string name)
    {
        if (!IsIdentifier(name))
        {
            throw UnexpectedToken($"'{name}'");
        }

        Skip();
    }

    private SyntaxError UnexpectedToken(string expected)
    {
        Token token = Peek();

        return new SyntaxError(
            $"Expected {expected} but found {Describe(token)}",
            token.Position);
    }

    private static string Describe(Token token)
    {
        return token.Type == TokenType.Eof ? "end of file" : $"'{token.Lexeme}'";
    }
}