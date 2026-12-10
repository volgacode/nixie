using Common;

namespace Ast.Expressions;

public sealed class BinaryExpression(
    Expression left,
    BinaryOperator @operator,
    Expression right,
    SourcePosition position)
    : Expression(position)
{
    public Expression Left { get; } = left;

    public BinaryOperator Operator { get; } = @operator;

    public Expression Right { get; } = right;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}