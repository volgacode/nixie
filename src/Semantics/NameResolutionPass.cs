using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using Common;

using static Diagnostics.ErrorException;

namespace Semantics;

internal sealed class NameResolutionPass(
    IReadOnlyDictionary<string, IFunctionSymbol> functions)
    : AbstractPass
{
    private readonly Stack<Dictionary<string, LocalDeclaration>> _scopes = new();

    public override void Visit(FunctionDeclaration node)
    {
        _scopes.Push(new Dictionary<string, LocalDeclaration>(StringComparer.Ordinal));

        foreach (ParameterDeclaration parameter in node.Parameters)
        {
            parameter.Accept(this);
        }

        base.Visit(node.Body);

        _ = _scopes.Pop();
    }

    public override void Visit(BlockStatement node)
    {
        _scopes.Push(new Dictionary<string, LocalDeclaration>(StringComparer.Ordinal));

        base.Visit(node);

        _ = _scopes.Pop();
    }

    public override void Visit(ParameterDeclaration node)
    {
        Declare(node);
    }

    public override void Visit(VariableDeclaration node)
    {
        base.Visit(node);
        Declare(node);
    }

    public override void Visit(VariableExpression node)
    {
        node.Target = ResolveVariable(node.Name, node.Position);
    }

    public override void Visit(AssignmentStatement node)
    {
        node.Target = ResolveVariable(node.Name, node.Position);
        base.Visit(node);
    }

    public override void Visit(CallExpression node)
    {
        if (node.Name == ProgramNode.EntryPointName)
        {
            throw new SemanticError(
                $"Calling '{ProgramNode.EntryPointName}' is not allowed",
                node.Position);
        }

        if (!functions.TryGetValue(node.Name, out IFunctionSymbol? function))
        {
            string message = FindLocal(node.Name) is null
                ? $"Unknown function '{node.Name}'"
                : $"Name '{node.Name}' is not a function";

            throw new SemanticError(message, node.Position);
        }

        node.Target = function;
        base.Visit(node);
    }

    public override void Visit(ForStatement node)
    {
        _scopes.Push(new Dictionary<string, LocalDeclaration>(StringComparer.Ordinal));

        base.Visit(node);

        _ = _scopes.Pop();
    }

    private void Declare(LocalDeclaration node)
    {
        if (functions.ContainsKey(node.Name) || FindLocal(node.Name) is not null)
        {
            throw new SemanticError(
                $"Name '{node.Name}' is already declared", node.Position);
        }

        _scopes.Peek().Add(node.Name, node);
    }

    private LocalDeclaration ResolveVariable(string name, SourcePosition position)
    {
        if (functions.ContainsKey(name))
        {
            throw new SemanticError(
                $"Name '{name}' is not a variable", position);
        }

        return FindLocal(name)
            ?? throw new SemanticError($"Unknown variable '{name}'", position);
    }

    private LocalDeclaration? FindLocal(string name)
    {
        foreach (Dictionary<string, LocalDeclaration> scope in _scopes)
        {
            if (scope.TryGetValue(name, out LocalDeclaration? declaration))
            {
                return declaration;
            }
        }

        return null;
    }
}