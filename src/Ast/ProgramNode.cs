using Ast.Declarations;

using Common;

namespace Ast;

public sealed class ProgramNode(
    IReadOnlyList<FunctionDeclaration> declarations,
    SourcePosition position)
    : AstNode(position)
{
    public IReadOnlyList<FunctionDeclaration> Declarations { get; } =
        Array.AsReadOnly(declarations.ToArray());

    public FunctionDeclaration? EntryPoint { get; internal set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}