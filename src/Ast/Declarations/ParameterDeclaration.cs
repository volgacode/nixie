using Lexing;

namespace Ast.Declarations;

public sealed class ParameterDeclaration(
    string name,
    AstType parameterType,
    SourcePosition position)
    : Declaration(position)
{
    public string Name { get; } = name;

    public AstType ParameterType { get; } = parameterType;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}