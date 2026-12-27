using Ast.Expressions;

using Common;

namespace Ast.Statements;

public sealed class IfStatement(
    Expression condition,
    BlockStatement thenBlock,
    BlockStatement? elseBlock,
    SourcePosition position)
    : Statement(position)
{
    public Expression Condition { get; } = condition;

    public BlockStatement ThenBlock { get; } = thenBlock;

    public BlockStatement? ElseBlock { get; } = elseBlock;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}