using Common;

namespace Ast.Statements;

public abstract class Statement(SourcePosition position)
    : AstNode(position)
{
    public bool AlwaysReturns { get; internal set; }
}