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
        foreach (BuiltinFunction function in BuiltinFunction.All)
        {
            _functions.Add(function.Name, function);
        }
    }

    public IReadOnlyDictionary<string, IFunctionSymbol> Functions => _functions;

    public FunctionDeclaration? EntryPoint { get; private set; }

    public override void Visit(ProgramNode node)
    {
        base.Visit(node);

        if (!_functions.TryGetValue(ProgramNode.EntryPointName, out IFunctionSymbol? entry)
            || entry is not FunctionDeclaration main)
        {
            throw new SemanticError(
                $"Entry point '{ProgramNode.EntryPointName}' was not found",
                node.Position);
        }

        if (main.ReturnType != AstType.Int || main.Parameters.Count != 0)
        {
            throw new SemanticError(
                $"Entry point must be int {ProgramNode.EntryPointName}()",
                main.Position);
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
}