using Ast.Expressions;

using Lexing;

namespace Ast.Statements;

public sealed class PrintStatement(
    Expression expression,
    SourcePosition position)
    : Statement(position)
{
    public Expression Expression { get; } = expression;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}