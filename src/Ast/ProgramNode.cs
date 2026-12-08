using Ast.Declarations;

using Lexing;

namespace Ast;

public sealed class ProgramNode(
    IReadOnlyList<Declaration> declarations,
    SourcePosition position)
    : AstNode(position)
{
    public IReadOnlyList<Declaration> Declarations { get; } =
        Array.AsReadOnly(declarations.ToArray());

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}