using System.Globalization;

using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using Common;

using Lexing;

using static Diagnostics.ErrorException;

namespace Parsing;

public class Parser(string source)
{
    private const long MinIntMagnitude = 2147483648L;
    private readonly Lexer _lexer = new(source);
    private Token? _current;

    public ProgramNode ParseProgram()
    {
        Token start = Peek();
        List<Declaration> declarations = [ParseFunctionDeclaration()];

        while (Check(TokenType.Int) || Check(TokenType.Void))
        {
            declarations.Add(ParseFunctionDeclaration());
        }

        Expect(TokenType.Eof, "end of file");

        return new ProgramNode(declarations, start.Position);
    }

    private AstType ParseDataType()
    {
        Expect(TokenType.Int, "'int'");

        return AstType.Int;
    }

    private AstType ParseReturnType()
    {
        if (Check(TokenType.Void))
        {
            Skip();
            return AstType.Void;
        }

        if (!Check(TokenType.Int))
        {
            throw UnexpectedToken("'int' or 'void'");
        }

        return ParseDataType();
    }

    private FunctionDeclaration ParseFunctionDeclaration()
    {
        AstType returnType = ParseReturnType();
        Token name = ExpectIdentifier();

        Expect(TokenType.LParen, "'('");

        List<ParameterDeclaration> parameters = Check(TokenType.RParen)
            ? []
            : ParseParameterList();

        Expect(TokenType.RParen, "')'");

        BlockStatement body = ParseBlock();

        return new FunctionDeclaration(
            name.Lexeme, returnType, parameters, body, name.Position);
    }

    private List<ParameterDeclaration> ParseParameterList()
    {
        List<ParameterDeclaration> parameters = [ParseParameter()];

        while (Check(TokenType.Comma))
        {
            Skip();
            parameters.Add(ParseParameter());
        }

        return parameters;
    }

    private ParameterDeclaration ParseParameter()
    {
        AstType type = ParseDataType();
        Token name = ExpectIdentifier();

        return new ParameterDeclaration(
            name.Lexeme, type, name.Position);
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
        return Peek().Type switch
        {
            TokenType.LBrace => ParseBlock(),
            TokenType.Int => new DeclarationStatement(ParseVariableDeclaration()),
            TokenType.Return => ParseReturnStatement(),
            TokenType.Identifier => ParseIdentifierStatement(),
            _ => ParseExpressionStatement(),
        };
    }

    private Statement ParseIdentifierStatement()
    {
        Token identifier = ExpectIdentifier();

        if (Check(TokenType.Assign))
        {
            return ParseAssignmentSuffix(identifier);
        }

        Expression expression = ParseIdentifierSuffix(identifier);

        return ParseExpressionStatementTail(
            expression, identifier.Position, startsWithIdentifier: true);
    }

    private VariableDeclaration ParseVariableDeclaration()
    {
        AstType type = ParseDataType();
        Token name = ExpectIdentifier();

        Expect(TokenType.Assign, "'='");

        Expression initializer = ParseExpression();

        Expect(TokenType.Semicolon, "';'");

        return new VariableDeclaration(name.Lexeme, type, initializer, name.Position);
    }

    private ReturnStatement ParseReturnStatement()
    {
        Token start = Advance();
        Expression? expression = Check(TokenType.Semicolon) ? null : ParseExpression();

        Expect(TokenType.Semicolon, "';'");

        return new ReturnStatement(expression, start.Position);
    }

    private AssignmentStatement ParseAssignmentSuffix(Token identifier)
    {
        Expect(TokenType.Assign, "'='");

        Expression value = ParseExpression();

        Expect(TokenType.Semicolon, "';'");

        return new AssignmentStatement(
            identifier.Lexeme, value, identifier.Position);
    }

    private ExpressionStatement ParseExpressionStatement()
    {
        SourcePosition position = Peek().Position;

        Expression expression = ParseNonIdentifierUnaryExpression();

        return ParseExpressionStatementTail(
            expression, position, startsWithIdentifier: false);
    }

    private ExpressionStatement ParseExpressionStatementTail(
        Expression left,
        SourcePosition position,
        bool startsWithIdentifier)
    {
        Expression expression = ParseMultiplicativeTail(left);
        expression = ParseAdditiveTail(expression);

        Expect(TokenType.Semicolon, "';'");

        bool isDirectCall = startsWithIdentifier && expression is CallExpression;

        return new ExpressionStatement(expression, isDirectCall, position);
    }

    private Expression ParseExpression()
    {
        return ParseAdditiveExpression();
    }

    private Expression ParseAdditiveExpression()
    {
        return ParseAdditiveTail(ParseMultiplicativeExpression());
    }

    private Expression ParseMultiplicativeTail(Expression left)
    {
        while (Check(TokenType.Star) || Check(TokenType.Slash))
        {
            Token op = Advance();

            BinaryOperator operation = op.Type == TokenType.Star
                ? BinaryOperator.Multiply
                : BinaryOperator.Divide;

            Expression right = ParseUnaryExpression();

            left = new BinaryExpression(
                left, operation, right, op.Position);
        }

        return left;
    }

    private Expression ParseAdditiveTail(Expression left)
    {
        while (Check(TokenType.Plus) || Check(TokenType.Minus))
        {
            Token op = Advance();

            BinaryOperator operation = op.Type == TokenType.Plus
                ? BinaryOperator.Add
                : BinaryOperator.Subtract;

            Expression right = ParseMultiplicativeExpression();

            left = new BinaryExpression(
                left, operation, right, op.Position);
        }

        return left;
    }

    private Expression ParseMultiplicativeExpression()
    {
        return ParseMultiplicativeTail(ParseUnaryExpression());
    }

    private Expression ParseUnaryExpression()
    {
        return Check(TokenType.Identifier)
            ? ParseIdentifierExpression()
            : ParseNonIdentifierUnaryExpression();
    }

    private Expression ParseNonIdentifierUnaryExpression()
    {
        if (Check(TokenType.Minus))
        {
            Token minus = Advance();

            if (Check(TokenType.Number))
            {
                return ParseLiteral(minus);
            }

            return new UnaryExpression(
                UnaryOperator.Negate,
                ParseUnaryExpression(),
                minus.Position);
        }

        if (Check(TokenType.Number))
        {
            return ParseLiteral();
        }

        if (Check(TokenType.LParen))
        {
            Skip();

            Expression expression = ParseExpression();

            Expect(TokenType.RParen, "')'");

            return expression;
        }

        throw UnexpectedToken("expression");
    }

    private Expression ParseLiteral(Token? minus = null)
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
                UnaryOperator.Negate, literal, op.Position);
        }

        return literal;
    }

    private Expression ParseIdentifierExpression()
    {
        return ParseIdentifierSuffix(ExpectIdentifier());
    }

    private Expression ParseIdentifierSuffix(Token identifier)
    {
        if (Check(TokenType.LParen))
        {
            return new CallExpression(
                identifier.Lexeme, ParseCallSuffix(), identifier.Position);
        }

        return new VariableExpression(identifier.Lexeme, identifier.Position);
    }

    private List<Expression> ParseCallSuffix()
    {
        Expect(TokenType.LParen, "'('");

        List<Expression> arguments = Check(TokenType.RParen)
            ? []
            : ParseArgumentList();

        Expect(TokenType.RParen, "')'");

        return arguments;
    }

    private List<Expression> ParseArgumentList()
    {
        List<Expression> arguments = [ParseExpression()];

        while (Check(TokenType.Comma))
        {
            Skip();
            arguments.Add(ParseExpression());
        }

        return arguments;
    }

    private Token Peek()
    {
        _current ??= ReadToken();

        return _current.Value;
    }

    private Token ReadToken()
    {
        Token token = _lexer.NextToken();

        if (token.Type == TokenType.Error)
        {
            throw new SyntaxError(
                token.ErrorMessage ?? "Invalid token",
                token.Position);
        }

        return token;
    }

    private bool Check(TokenType type)
    {
        return Peek().Type == type;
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

    private Token ExpectIdentifier()
    {
        if (!Check(TokenType.Identifier))
        {
            throw UnexpectedToken("identifier");
        }

        return Advance();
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