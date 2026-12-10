using Common;

namespace Ast.Expressions;

public abstract class Expression(SourcePosition position)
    : AstNode(position)
{
}