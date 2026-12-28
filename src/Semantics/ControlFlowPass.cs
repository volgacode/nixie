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
        node.AlwaysReturns = GuaranteesReturn(node.Body);

        if (node.ReturnType != AstType.Void
            && node.Name != ProgramNode.EntryPointName
            && !node.AlwaysReturns)
        {
            throw new SemanticError(
                $"Function '{node.Name}' does not return a value",
                node.Position);
        }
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

    private static bool GuaranteesReturn(Statement statement)
    {
        return statement switch
        {
            ReturnStatement => true,
            BlockStatement block => block.Statements.Any(GuaranteesReturn),
            IfStatement { ElseBlock: not null } branch =>
                GuaranteesReturn(branch.ThenBlock) && GuaranteesReturn(branch.ElseBlock),
            _ => false,
        };
    }
}