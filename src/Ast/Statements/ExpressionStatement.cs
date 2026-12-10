using Ast.Expressions;

using Common;

namespace Ast.Statements;

public sealed class ExpressionStatement(
    Expression expression,
    bool isDirectCall,
    SourcePosition position)
    : Statement(position)
{
    public Expression Expression { get; } = expression;

    public bool IsDirectCall { get; } = isDirectCall;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}