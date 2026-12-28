using Ast;
using Ast.Declarations;
using Ast.Statements;

using static Diagnostics.ErrorException;

namespace Semantics;

internal sealed class ControlFlowPass : AbstractPass
{
    private int _loopDepth;
    private bool _mayBreak;

    public override void Visit(FunctionDeclaration node)
    {
        node.Body.Accept(this);

        if (node.ReturnType != AstType.Void
            && node.Name != ProgramNode.EntryPointName
            && !node.Body.AlwaysReturns)
        {
            throw new SemanticError(
                $"Function '{node.Name}' does not return a value",
                node.Position);
        }
    }

    public override void Visit(BlockStatement node)
    {
        bool alwaysReturns = false;
        bool mayBreak = false;

        foreach (Statement statement in node.Statements)
        {
            _mayBreak = false;
            statement.Accept(this);

            if (!alwaysReturns && !mayBreak)
            {
                alwaysReturns = statement.AlwaysReturns;
                mayBreak = _mayBreak;
            }
        }

        node.AlwaysReturns = alwaysReturns;
        _mayBreak = mayBreak;
    }

    public override void Visit(IfStatement node)
    {
        node.ThenBlock.Accept(this);
        bool thenMayBreak = _mayBreak;

        node.ElseBlock?.Accept(this);

        _mayBreak = thenMayBreak || _mayBreak;

        node.AlwaysReturns =
            node.ThenBlock.AlwaysReturns && node.ElseBlock?.AlwaysReturns == true;
    }

    public override void Visit(WhileStatement node)
    {
        _loopDepth++;
        base.Visit(node);
        _loopDepth--;

        _mayBreak = false;
    }

    public override void Visit(ForStatement node)
    {
        _loopDepth++;
        base.Visit(node);
        _loopDepth--;

        _mayBreak = false;
    }

    public override void Visit(BreakStatement node)
    {
        if (_loopDepth == 0)
        {
            throw new SemanticError(
                "A break statement requires a loop",
                node.Position);
        }

        _mayBreak = true;
    }

    public override void Visit(ReturnStatement node)
    {
        node.AlwaysReturns = true;
    }
}