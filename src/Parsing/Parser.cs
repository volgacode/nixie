using System.Globalization;

using Ast;

using Ast.Declarations;

using Ast.Expressions;

using Ast.Statements;

using Lexing;

using static Diagnostics.ErrorException;

namespace Parsing;

public class Parser(string source)
{
    private const long MinIntMagnitude = 2147483648L;
    private readonly Lexer _lexer = new(source ?? throw new ArgumentNullException(nameof(source)));
    private Token? _current;

    public ProgramNode ParseProgram()
    {
        Token start = Peek();

        Expect(TokenType.Int, "'int'");
        ExpectIdentifier("main");
        Expect(TokenType.LParen, "'('");
        Expect(TokenType.RParen, "')'");

        BlockStatement body = ParseBlock();

        Expect(TokenType.Eof, "end of file");

        FunctionDeclaration mainFunction = new(
            "main",
            TokenType.Int,
            [],
            body,
            start.Position);

        return new ProgramNode([mainFunction], start.Position);
    }

    private BlockStatement ParseBlock()
    {
        Token start = Peek();

        Expect(TokenType.LBrace, "'{'");

        List<Statement> statements = [];

        while (!Check(TokenType.RBrace) && !Check(TokenType.Eof))
        {
            statements.Add(ParseStatement());
        }

        Expect(TokenType.RBrace, "'}'");

        return new BlockStatement(statements, start.Position);
    }

    private Statement ParseStatement()
    {
        if (IsIdentifier("print"))
        {
            return ParsePrintStatement();
        }

        return ParseExpressionStatement();
    }

    private PrintStatement ParsePrintStatement()
    {
        Token function = Advance();

        Expect(TokenType.LParen, "'('");

        Expression expression = ParseExpression();

        Expect(TokenType.RParen, "')'");
        Expect(TokenType.Semicolon, "';'");

        return new PrintStatement(expression, function.Position);
    }

    private ExpressionStatement ParseExpressionStatement()
    {
        Token start = Peek();

        Expression expression = ParseExpression();

        Expect(TokenType.Semicolon, "';'");

        return new ExpressionStatement(expression, start.Position);
    }

    private Expression ParseExpression()
    {
        return ParseAdditiveExpression();
    }

    private Expression ParseAdditiveExpression()
    {
        Expression left = ParseMultiplicativeExpression();

        while (Check(TokenType.Plus) || Check(TokenType.Minus))
        {
            Token op = Advance();
            Expression right = ParseMultiplicativeExpression();

            left = new BinaryExpression(
                left, op.Type, right, op.Position);
        }

        return left;
    }

    private Expression ParseMultiplicativeExpression()
    {
        Expression left = ParseUnaryExpression();

        while (Check(TokenType.Star) || Check(TokenType.Slash))
        {
            Token op = Advance();
            Expression right = ParseUnaryExpression();

            left = new BinaryExpression(
                left, op.Type, right, op.Position);
        }

        return left;
    }

    private Expression ParseUnaryExpression()
    {
        if (Check(TokenType.Minus))
        {
            Token minus = Advance();

            if (Check(TokenType.Number))
            {
                return ParseIntegerLiteral(minus);
            }

            return new UnaryExpression(
                minus.Type,
                ParseUnaryExpression(),
                minus.Position);
        }

        return ParsePrimaryExpression();
    }

    private Expression ParsePrimaryExpression()
    {
        if (Check(TokenType.Number))
        {
            return ParseIntegerLiteral();
        }

        if (Check(TokenType.LParen))
        {
            Skip();

            Expression expression = ParseExpression();

            Expect(TokenType.RParen, "')'");

            return expression;
        }

        if (Check(TokenType.Identifier))
        {
            return ParseBuiltinCall();
        }

        throw UnexpectedToken("expression");
    }

    private Expression ParseIntegerLiteral(Token? minus = null)
    {
        Token number = Advance();

        if (!long.TryParse(
                number.Lexeme,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out long value)
            || value > MinIntMagnitude)
        {
            throw new SyntaxError(
                $"Integer literal '{number.Lexeme}' is out of range",
                number.Position);
        }

        if (value == MinIntMagnitude)
        {
            if (minus is not Token sign)
            {
                throw new SyntaxError(
                    $"Integer literal '{number.Lexeme}' is allowed only as an operand of unary '-'",
                    number.Position);
            }

            return new IntegerLiteral(int.MinValue, sign.Position);
        }

        IntegerLiteral literal = new((int)value, number.Position);

        if (minus is Token op)
        {
            return new UnaryExpression(
                op.Type, literal, op.Position);
        }

        return literal;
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

    private CallExpression ParseBuiltinCall()
    {
        return Peek().Lexeme switch
        {
            "read" => ParseReadCall(),
            "abs" => ParseAbsCall(),
            "min" or "max" => ParseMinMaxCall(),
            _ => throw UnexpectedToken("expression"),
        };
    }

    private CallExpression ParseReadCall()
    {
        Token function = Advance();

        Expect(TokenType.LParen, "'('");
        Expect(TokenType.RParen, "')'");

        return new CallExpression(
            function.Lexeme, [], function.Position);
    }

    private CallExpression ParseAbsCall()
    {
        Token function = Advance();

        Expect(TokenType.LParen, "'('");

        Expression argument = ParseExpression();

        Expect(TokenType.RParen, "')'");

        return new CallExpression(
            function.Lexeme, [argument], function.Position);
    }

    private CallExpression ParseMinMaxCall()
    {
        Token function = Advance();

        Expect(TokenType.LParen, "'('");

        Expression first = ParseExpression();

        Expect(TokenType.Comma, "','");

        Expression second = ParseExpression();

        Expect(TokenType.RParen, "')'");

        return new CallExpression(
            function.Lexeme, [first, second], function.Position);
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