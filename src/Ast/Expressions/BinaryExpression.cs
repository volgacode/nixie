using Lexing;

namespace Ast.Expressions;

public sealed class BinaryExpression(
    Expression left,
    TokenType @operator,
    Expression right,
    SourcePosition position)
    : Expression(position)
{
    public Expression Left { get; } = left;

    public TokenType Operator { get; } = @operator;

    public Expression Right { get; } = right;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}