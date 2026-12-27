using Ast;
using Ast.Declarations;

using static Diagnostics.ErrorException;

namespace Semantics;

internal sealed class DeclarationPass : AbstractPass
{
    private readonly Dictionary<string, IFunctionSymbol> _functions =
        new(StringComparer.Ordinal);

    public DeclarationPass()
    {
        AddBuiltin(new BuiltinFunction("printInt", AstType.Void, 1, 1));
        AddBuiltin(new BuiltinFunction("inputInt", AstType.Int, 0, 0));
        AddBuiltin(new BuiltinFunction("printFloat", AstType.Void, 1, 1, AstType.Float));
        AddBuiltin(new BuiltinFunction("inputFloat", AstType.Float, 0, 0));
        AddBuiltin(new BuiltinFunction("toFloat", AstType.Float, 1, 1));
        AddBuiltin(new BuiltinFunction("toInt", AstType.Int, 1, 1, AstType.Float));
        AddBuiltin(new BuiltinFunction("abs", AstType.Int, 1, 1));
        AddBuiltin(new BuiltinFunction("min", AstType.Int, 1, int.MaxValue));
        AddBuiltin(new BuiltinFunction("max", AstType.Int, 1, int.MaxValue));
    }

    public IReadOnlyDictionary<string, IFunctionSymbol> Functions => _functions;

    public FunctionDeclaration? EntryPoint { get; private set; }

    public override void Visit(ProgramNode node)
    {
        base.Visit(node);

        if (!_functions.TryGetValue("main", out IFunctionSymbol? entry)
            || entry is not FunctionDeclaration main)
        {
            throw new SemanticError(
                "Entry point 'main' was not found", node.Position);
        }

        if (main.ReturnType != AstType.Int || main.Parameters.Count != 0)
        {
            throw new SemanticError(
                "Entry point must be int main()", main.Position);
        }

        EntryPoint = main;
    }

    public override void Visit(FunctionDeclaration node)
    {
        if (!_functions.TryAdd(node.Name, node))
        {
            throw new SemanticError(
                $"Duplicate function '{node.Name}'", node.Position);
        }
    }

    private void AddBuiltin(BuiltinFunction function)
    {
        _functions.Add(function.Name, function);
    }
}