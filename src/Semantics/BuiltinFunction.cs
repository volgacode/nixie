using Ast;

namespace Semantics;

internal sealed record BuiltinFunction(
    string Name,
    AstType ReturnType,
    int MinArguments,
    int MaxArguments) : IFunctionSymbol
{
    public bool AcceptsArgumentCount(int count)
    {
        return count >= MinArguments && count <= MaxArguments;
    }

    public AstType GetParameterType(int index)
    {
        return AstType.Int;
    }
}