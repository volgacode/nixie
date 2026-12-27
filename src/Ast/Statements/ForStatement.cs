using Ast.Declarations;
using Ast.Expressions;

using Common;

namespace Ast.Statements;

public sealed class ForStatement(
    VariableDeclaration initializer,
    Expression condition,
    AssignmentStatement step,
    BlockStatement body,
    SourcePosition position)
    : Statement(position)
{
    public VariableDeclaration Initializer { get; } = initializer;

    public Expression Condition { get; } = condition;

    public AssignmentStatement Step { get; } = step;

    public BlockStatement Body { get; } = body;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}