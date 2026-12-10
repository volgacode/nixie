using Ast.Declarations;

namespace Ast.Statements;

public sealed class DeclarationStatement(Declaration declaration)
    : Statement(declaration.Position)
{
    public Declaration Declaration { get; } = declaration;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}