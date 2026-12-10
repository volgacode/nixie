using Common;

namespace Ast.Expressions;

public sealed class IntegerLiteral(int value, SourcePosition position)
    : Expression(position)
{
    public int Value { get; } = value;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}