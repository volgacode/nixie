using Ast;
using Ast.Declarations;
using Ast.Statements;

using static Diagnostics.ErrorException;

namespace Semantics;

internal sealed class ControlFlowPass : AbstractPass
{
    public override void Visit(FunctionDeclaration node)
    {
        node.Body.Accept(this);

        if (node.ReturnType != AstType.Void
            && node.Name != "main"
            && !node.Body.AlwaysReturns)
        {
            throw new SemanticError(
                $"Function '{node.Name}' does not return a value",
                node.Position);
        }
    }

    public override void Visit(BlockStatement node)
    {
        base.Visit(node);

        node.AlwaysReturns = node.Statements.Any(
            static statement => statement.AlwaysReturns);
    }

    public override void Visit(ReturnStatement node)
    {
        node.AlwaysReturns = true;
    }
}