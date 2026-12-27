using Common;

namespace Ast.Declarations;

public sealed class ParameterDeclaration(
    string name,
    AstType parameterType,
    SourcePosition position)
    : LocalDeclaration(name, parameterType, position)
{
    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}