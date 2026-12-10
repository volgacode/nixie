using Common;

namespace Ast.Expressions;

public sealed class UnaryExpression(
    UnaryOperator @operator,
    Expression operand,
    SourcePosition position)
    : Expression(position)
{
    public UnaryOperator Operator { get; } = @operator;

    public Expression Operand { get; } = operand;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}