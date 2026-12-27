using Ast.Expressions;

using Common;

namespace Ast.Statements;

public sealed class WhileStatement(
    Expression condition,
    BlockStatement body,
    SourcePosition position)
    : Statement(position)
{
    public Expression Condition { get; } = condition;

    public BlockStatement Body { get; } = body;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}