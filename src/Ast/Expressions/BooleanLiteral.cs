using Common;

namespace Ast.Expressions;

public sealed class BooleanLiteral(bool value, SourcePosition position)
    : Expression(position)
{
    public bool Value { get; } = value;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}