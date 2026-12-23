using Common;

namespace Ast.Declarations;

public abstract class LocalDeclaration(
    string name,
    AstType valueType,
    SourcePosition position)
    : Declaration(position)
{
    public string Name { get; } = name;

    public AstType ValueType { get; } = valueType;
}