using Lexing;

namespace Ast.Statements;

public sealed class BlockStatement(
    IReadOnlyList<Statement> statements,
    SourcePosition position)
    : Statement(position)
{
    public IReadOnlyList<Statement> Statements { get; } = statements;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}