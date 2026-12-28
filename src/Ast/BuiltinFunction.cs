namespace Ast;

public sealed record BuiltinFunction(
    BuiltinKind Kind,
    string Name,
    AstType ReturnType,
    int MinArguments,
    int MaxArguments,
    AstType ParameterType = AstType.Int) : IFunctionSymbol
{
    internal static IReadOnlyList<BuiltinFunction> All { get; } =
    [
        new(BuiltinKind.PrintInt, "printInt", AstType.Void, 1, 1),
        new(BuiltinKind.InputInt, "inputInt", AstType.Int, 0, 0),
        new(BuiltinKind.PrintFloat, "printFloat", AstType.Void, 1, 1, AstType.Float),
        new(BuiltinKind.InputFloat, "inputFloat", AstType.Float, 0, 0),
        new(BuiltinKind.ToFloat, "toFloat", AstType.Float, 1, 1),
        new(BuiltinKind.ToInt, "toInt", AstType.Int, 1, 1, AstType.Float),
        new(BuiltinKind.Abs, "abs", AstType.Int, 1, 1),
        new(BuiltinKind.Min, "min", AstType.Int, 1, int.MaxValue),
        new(BuiltinKind.Max, "max", AstType.Int, 1, int.MaxValue),
    ];

    public bool AcceptsArgumentCount(int count)
    {
        return count >= MinArguments && count <= MaxArguments;
    }

    public AstType GetParameterType(int index)
    {
        return ParameterType;
    }
}