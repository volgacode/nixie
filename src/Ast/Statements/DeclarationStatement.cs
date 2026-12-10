using Ast.Declarations;

namespace Ast.Statements;

public sealed class DeclarationStatement(VariableDeclaration declaration)
    : Statement(declaration.Position)
{
    public VariableDeclaration Declaration { get; } = declaration;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}