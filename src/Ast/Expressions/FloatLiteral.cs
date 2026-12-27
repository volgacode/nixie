using Common;

namespace Ast.Expressions;

public sealed class FloatLiteral(double value, SourcePosition position)
    : Expression(position)
{
    public double Value { get; } = value;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}