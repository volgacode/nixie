using Ast;
using Ast.Declarations;
using Ast.Statements;

using static Diagnostics.ErrorException;

namespace Semantics;

internal sealed class ControlFlowPass : AbstractPass
{
    private int _loopDepth;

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

        node.AlwaysReturns = _loopDepth == 0
            && node.Statements.Any(static statement => statement.AlwaysReturns);
    }

    public override void Visit(IfStatement node)
    {
        base.Visit(node);

        node.AlwaysReturns =
            node.ThenBlock.AlwaysReturns && node.ElseBlock?.AlwaysReturns == true;
    }

    public override void Visit(WhileStatement node)
    {
        _loopDepth++;
        base.Visit(node);
        _loopDepth--;
    }

    public override void Visit(ForStatement node)
    {
        _loopDepth++;
        base.Visit(node);
        _loopDepth--;
    }

    public override void Visit(BreakStatement node)
    {
        if (_loopDepth == 0)
        {
            throw new SemanticError(
                "A break statement requires a loop",
                node.Position);
        }
    }

    public override void Visit(ReturnStatement node)
    {
        node.AlwaysReturns = true;
    }
}