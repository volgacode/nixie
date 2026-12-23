using Common;

namespace Ast.Expressions;

public abstract class Expression(SourcePosition position)
    : AstNode(position)
{
    public AstType? ResultType { get; internal set; }
}