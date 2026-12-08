using Lexing;

namespace Ast.Declarations;

public abstract class Declaration(SourcePosition position)
    : AstNode(position)
{
}