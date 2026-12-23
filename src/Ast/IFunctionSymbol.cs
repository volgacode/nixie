namespace Ast;

public interface IFunctionSymbol
{
    string Name { get; }

    AstType ReturnType { get; }

    bool AcceptsArgumentCount(int count);

    AstType GetParameterType(int index);
}