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
    private readonly Lexer _lexer = new(source);
    private Token? _current;

    public ProgramNode ParseProgram()
    {
        Token start = Peek();
        List<FunctionDeclaration> declarations = [ParseFunctionDeclaration()];

        while (CheckDataType() || Check(TokenType.Void))
        {
            declarations.Add(ParseFunctionDeclaration());
        }

        Expect(TokenType.Eof, "end of file");

        return new ProgramNode(declarations, start.Position);
    }

    private AstType ParseDataType()
    {
        AstType type = Peek().Type switch
        {
            TokenType.Int => AstType.Int,
            TokenType.Float => AstType.Float,
            TokenType.Bool => AstType.Bool,
            _ => throw UnexpectedToken("'int', 'float' or 'bool'"),
        };

        Skip();

        return type;
    }

    private AstType ParseReturnType()
    {
        if (Check(TokenType.Void))
        {
            Skip();
            return AstType.Void;
        }

        if (!CheckDataType())
        {
            throw UnexpectedToken("'int', 'float', 'bool' or 'void'");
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
            TokenType.Int or TokenType.Float or TokenType.Bool
                => new DeclarationStatement(ParseVariableDeclaration()),
            TokenType.If => ParseIfStatement(),
            TokenType.While => ParseWhileStatement(),
            TokenType.For => ParseForStatement(),
            TokenType.Break => ParseBreakStatement(),
            TokenType.Return => ParseReturnStatement(),
            TokenType.Identifier => ParseIdentifierStatement(),
            _ => ParseNonIdentifierExpressionStatement(),
        };
    }

    private IfStatement ParseIfStatement()
    {
        Token start = Advance();
        Expression condition = ParseCondition();
        BlockStatement thenBlock = ParseBlock();
        BlockStatement? elseBlock = null;

        if (Check(TokenType.Else))
        {
            Skip();
            elseBlock = ParseBlock();
        }

        return new IfStatement(condition, thenBlock, elseBlock, start.Position);
    }

    private WhileStatement ParseWhileStatement()
    {
        Token start = Advance();
        Expression condition = ParseCondition();
        return new WhileStatement(condition, ParseBlock(), start.Position);
    }

    private Expression ParseCondition()
    {
        Expect(TokenType.LParen, "'('");
        Expression condition = ParseExpression();
        Expect(TokenType.RParen, "')'");
        return condition;
    }

    private ForStatement ParseForStatement()
    {
        Token start = Advance();
        Expect(TokenType.LParen, "'('");

        VariableDeclaration initializer = ParseVariableDeclaration();
        Expression condition = ParseExpression();

        Expect(TokenType.Semicolon, "';'");

        AssignmentStatement step = ParseAssignmentSuffix(ExpectIdentifier());

        Expect(TokenType.RParen, "')'");

        return new ForStatement(
            initializer, condition, step, ParseBlock(), start.Position);
    }

    private BreakStatement ParseBreakStatement()
    {
        Token start = Advance();
        Expect(TokenType.Semicolon, "';'");
        return new BreakStatement(start.Position);
    }

    private Statement ParseIdentifierStatement()
    {
        Token identifier = ExpectIdentifier();

        if (Check(TokenType.Assign))
        {
            AssignmentStatement assignment = ParseAssignmentSuffix(identifier);
            Expect(TokenType.Semicolon, "';'");
            return assignment;
        }

        Expression expression = ParseIdentifierSuffix(identifier);

        return ParseExpressionStatementTail(
            expression, identifier.Position);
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

        return new AssignmentStatement(
            identifier.Lexeme, value, identifier.Position);
    }

    private Statement ParseNonIdentifierExpressionStatement()
    {
        SourcePosition position = Peek().Position;

        Expression expression = ParseNonIdentifierUnaryExpression();

        return ParseExpressionStatementTail(expression, position);
    }

    private Statement ParseExpressionStatementTail(
        Expression left,
        SourcePosition position)
    {
        Expression expression = ParseMultiplicativeTail(left);
        expression = ParseAdditiveTail(expression);
        expression = ParseComparisonTail(expression);
        expression = ParseLogicalAndTail(expression);
        expression = ParseLogicalOrTail(expression);

        Expect(TokenType.Semicolon, "';'");

        return new ExpressionStatement(expression, position);
    }

    private Expression ParseExpression()
    {
        return ParseLogicalOrTail(ParseLogicalAndExpression());
    }

    private Expression ParseLogicalOrTail(Expression left)
    {
        while (Check(TokenType.Or))
        {
            Token op = Advance();
            Expression right = ParseLogicalAndExpression();

            left = new BinaryExpression(
                left, BinaryOperator.Or, right, op.Position);
        }

        return left;
    }

    private Expression ParseLogicalAndExpression()
    {
        return ParseLogicalAndTail(ParseComparisonExpression());
    }

    private Expression ParseLogicalAndTail(Expression left)
    {
        while (Check(TokenType.And))
        {
            Token op = Advance();
            Expression right = ParseComparisonExpression();

            left = new BinaryExpression(
                left, BinaryOperator.And, right, op.Position);
        }

        return left;
    }

    private Expression ParseComparisonExpression()
    {
        return ParseComparisonTail(ParseAdditiveExpression());
    }

    private Expression ParseComparisonTail(Expression left)
    {
        Token op = Peek();

        BinaryOperator? operation = op.Type switch
        {
            TokenType.Equal => BinaryOperator.Equal,
            TokenType.NotEqual => BinaryOperator.NotEqual,
            TokenType.Less => BinaryOperator.Less,
            TokenType.LessOrEqual => BinaryOperator.LessOrEqual,
            TokenType.Greater => BinaryOperator.Greater,
            TokenType.GreaterOrEqual => BinaryOperator.GreaterOrEqual,
            _ => null,
        };

        if (operation is null)
        {
            return left;
        }

        Skip();

        Expression right = ParseAdditiveExpression();

        return new BinaryExpression(left, operation.Value, right, op.Position);
    }

    private Expression ParseAdditiveExpression()
    {
        return ParseAdditiveTail(ParseMultiplicativeExpression());
    }

    private Expression ParseMultiplicativeTail(Expression left)
    {
        while (true)
        {
            Token op = Peek();

            BinaryOperator? operation = op.Type switch
            {
                TokenType.Star => BinaryOperator.Multiply,
                TokenType.Slash => BinaryOperator.Divide,
                TokenType.Percent => BinaryOperator.Remainder,
                _ => null,
            };

            if (operation is null)
            {
                return left;
            }

            Skip();

            Expression right = ParseUnaryExpression();

            left = new BinaryExpression(
                left, operation.Value, right, op.Position);
        }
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
        if (Peek().Type is TokenType.Minus or TokenType.Not)
        {
            Token op = Advance();

            UnaryOperator operation = op.Type == TokenType.Minus
                ? UnaryOperator.Negate
                : UnaryOperator.Not;

            return new UnaryExpression(
                operation, ParseUnaryExpression(), op.Position);
        }

        if (Peek().Type is TokenType.True or TokenType.False)
        {
            Token literal = Advance();

            return new BooleanLiteral(
                literal.Type == TokenType.True, literal.Position);
        }

        if (Check(TokenType.FloatLiteral))
        {
            return ParseFloatLiteral();
        }

        if (Check(TokenType.IntegerLiteral))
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

        throw UnexpectedToken("expression");
    }

    private FloatLiteral ParseFloatLiteral()
    {
        Token number = Advance();

        if (!double.TryParse(
                number.Lexeme,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out double value)
            || !double.IsFinite(value))
        {
            throw new SyntaxError(
                $"Float literal '{number.Lexeme}' is out of range",
                number.Position);
        }

        return new FloatLiteral(value, number.Position);
    }

    private IntegerLiteral ParseIntegerLiteral()
    {
        Token number = Advance();

        if (!int.TryParse(
                number.Lexeme,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out int value))
        {
            throw new SyntaxError(
                $"Integer literal '{number.Lexeme}' is out of range",
                number.Position);
        }

        return new IntegerLiteral(value, number.Position);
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
            throw new LexicalError(
                token.ErrorMessage!,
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

    private bool CheckDataType()
    {
        return Peek().Type is TokenType.Int or TokenType.Float or TokenType.Bool;
    }
}