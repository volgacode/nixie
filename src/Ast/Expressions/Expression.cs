using Lexing;

namespace Ast.Expressions;

public abstract class Expression(SourcePosition position)
    : AstNode(position)
{
}