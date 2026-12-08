using Lexing;

namespace Ast.Statements;

public abstract class Statement(SourcePosition position)
    : AstNode(position)
{
}