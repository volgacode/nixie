using Common;

namespace Ast.Declarations;

public sealed class ParameterDeclaration(
    string name,
    AstType parameterType,
    SourcePosition position)
{
    public string Name { get; } = name;

    public AstType ParameterType { get; } = parameterType;

    public SourcePosition Position { get; } = position;
}