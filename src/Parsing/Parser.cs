using System.Globalization;

using Lexing;

using static Diagnostics.ErrorException;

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

        while (!Check(TokenType.RBrace) && !Check(TokenType.Eof))
        {
            ParseStatement();
        }

        Expect(TokenType.RBrace, "'}'");
    }

    private void ParseStatement()
    {
        if (IsIdentifier("print"))
        {
            ParsePrintStatement();
        }
        else
        {
            ParseExpressionStatement();
        }
    }

    private void ParsePrintStatement()
    {
        Skip();
        Expect(TokenType.LParen, "'('");
        int value = ParseExpression();
        Expect(TokenType.RParen, "')'");

        if (!Check(TokenType.Semicolon))
        {
            throw UnexpectedToken("';'");
        }

        _output.Write(value.ToString(CultureInfo.InvariantCulture) + "\n");
        Skip();
    }

    private void ParseExpressionStatement()
    {
        _ = ParseExpression();
        Expect(TokenType.Semicolon, "';'");
    }

    private int ParseExpression()
    {
        return ParseAdditiveExpression();
    }

    private int ParseAdditiveExpression()
    {
        int left = ParseMultiplicativeExpression();

        while (Check(TokenType.Plus) || Check(TokenType.Minus))
        {
            Token op = Advance();
            int right = ParseMultiplicativeExpression();
            left = Apply(op, left, right);
        }

        return left;
    }

    private int ParseMultiplicativeExpression()
    {
        int left = ParseUnaryExpression();

        while (Check(TokenType.Star) || Check(TokenType.Slash))
        {
            Token op = Advance();
            int right = ParseUnaryExpression();
            left = Apply(op, left, right);
        }

        return left;
    }

    private int ParseUnaryExpression()
    {
        if (Check(TokenType.Minus))
        {
            Token minus = Advance();

            if (Check(TokenType.Number))
            {
                return ParseIntegerLiteral(true);
            }

            return CheckedResult(-(long)ParseUnaryExpression(), minus);
        }

        return ParsePrimaryExpression();
    }

    private int ParsePrimaryExpression()
    {
        if (Check(TokenType.Number))
        {
            return ParseIntegerLiteral(false);
        }

        if (Check(TokenType.LParen))
        {
            Skip();
            int value = ParseExpression();
            Expect(TokenType.RParen, "')'");
            return value;
        }

        if (Check(TokenType.Identifier))
        {
            return ParseBuiltinCall();
        }

        throw UnexpectedToken("expression");
    }

    private int ParseIntegerLiteral(bool isNegative)
    {
        Token number = Advance();

        if (!long.TryParse(number.Lexeme, NumberStyles.None, CultureInfo.InvariantCulture, out long value)
            || value > MinIntMagnitude)
        {
            throw new SyntaxError(
                $"Integer literal '{number.Lexeme}' is out of range",
                number.Position);
        }

        if (value == MinIntMagnitude && !isNegative)
        {
            throw new SyntaxError(
                $"Integer literal '{number.Lexeme}' is allowed only as an operand of unary '-'",
                number.Position);
        }

        return (int)(isNegative ? -value : value);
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

    private int ParseBuiltinCall()
    {
        return Peek().Lexeme switch
        {
            "read" => ParseReadCall(),
            "abs" => ParseAbsCall(),
            "min" => ParseMinMaxCall(isMinimum: true),
            "max" => ParseMinMaxCall(isMinimum: false),
            _ => throw UnexpectedToken("expression"),
        };
    }

    private int ParseReadCall()
    {
        Token function = Advance();
        Expect(TokenType.LParen, "'('");
        Expect(TokenType.RParen, "')'");

        return ReadInteger(function);
    }

    private int ParseAbsCall()
    {
        Token function = Advance();
        Expect(TokenType.LParen, "'('");
        int value = ParseExpression();
        Expect(TokenType.RParen, "')'");

        return CheckedResult(Math.Abs((long)value), function);
    }

    private int ParseMinMaxCall(bool isMinimum)
    {
        Skip();
        Expect(TokenType.LParen, "'('");
        int first = ParseExpression();
        Expect(TokenType.Comma, "','");
        int second = ParseExpression();
        Expect(TokenType.RParen, "')'");

        return isMinimum ? Math.Min(first, second) : Math.Max(first, second);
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

    private static int Apply(Token op, int left, int right)
    {
        return op.Type switch
        {
            TokenType.Plus => CheckedResult((long)left + right, op),
            TokenType.Minus => CheckedResult((long)left - right, op),
            TokenType.Star => CheckedResult((long)left * right, op),
            TokenType.Slash => Divide(left, right, op),
            _ => throw new InvalidOperationException($"Unexpected operator '{op.Lexeme}'"),
        };
    }

    private static int Divide(int left, int right, Token op)
    {
        if (right == 0)
        {
            throw new RuntimeError("Division by zero", op.Position);
        }

        return CheckedResult((long)left / right, op);
    }

    private static int CheckedResult(long result, Token token)
    {
        if (result < int.MinValue || result > int.MaxValue)
        {
            throw new RuntimeError($"Integer overflow in '{token.Lexeme}'", token.Position);
        }

        return (int)result;
    }

    private int ReadInteger(Token function)
    {
        string? line = _input.ReadLine();

        if (line is null)
        {
            throw new RuntimeError(
                "read(): unexpected end of input",
                function.Position);
        }

        string text = line.Trim(' ', '\t', '\n', '\r', '\f');

        if (!IsIntegerText(text)
            || !int.TryParse(
                text,
                NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out int value))
        {
            throw new RuntimeError(
                "read(): input line is not a valid 32-bit integer",
                function.Position);
        }

        return value;
    }

    private static bool IsIntegerText(string text)
    {
        if (text.Length == 0)
        {
            return false;
        }

        int start = text[0] is '+' or '-' ? 1 : 0;

        if (start == text.Length)
        {
            return false;
        }

        for (int i = start; i < text.Length; i++)
        {
            if (!char.IsAsciiDigit(text[i]))
            {
                return false;
            }
        }

        return true;
    }
}