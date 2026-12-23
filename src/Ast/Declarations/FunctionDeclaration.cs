using Ast.Statements;

using Common;

namespace Ast.Declarations;

public sealed class FunctionDeclaration(
    string name,
    AstType returnType,
    IReadOnlyList<ParameterDeclaration> parameters,
    BlockStatement body,
    SourcePosition position)
    : Declaration(position), IFunctionSymbol
{
    public string Name { get; } = name;

    public AstType ReturnType { get; } = returnType;

    public IReadOnlyList<ParameterDeclaration> Parameters { get; } =
        Array.AsReadOnly(parameters.ToArray());

    public BlockStatement Body { get; } = body;

    public bool AcceptsArgumentCount(int count)
    {
        return count == Parameters.Count;
    }

    public AstType GetParameterType(int index)
    {
        return Parameters[index].ParameterType;
    }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}