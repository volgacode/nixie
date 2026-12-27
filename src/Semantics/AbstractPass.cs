using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Semantics;

internal abstract class AbstractPass : IAstVisitor
{
    public virtual void Visit(ProgramNode node)
    {
        foreach (FunctionDeclaration function in node.Declarations)
        {
            function.Accept(this);
        }
    }

    public virtual void Visit(FunctionDeclaration node)
    {
        foreach (ParameterDeclaration parameter in node.Parameters)
        {
            parameter.Accept(this);
        }

        node.Body.Accept(this);
    }

    public virtual void Visit(ParameterDeclaration node)
    {
    }

    public virtual void Visit(VariableDeclaration node)
    {
        node.Initializer.Accept(this);
    }

    public virtual void Visit(BlockStatement node)
    {
        foreach (Statement statement in node.Statements)
        {
            statement.Accept(this);
        }
    }

    public virtual void Visit(DeclarationStatement node)
    {
        node.Declaration.Accept(this);
    }

    public virtual void Visit(AssignmentStatement node)
    {
        node.Value.Accept(this);
    }

    public virtual void Visit(ReturnStatement node)
    {
        node.Expression?.Accept(this);
    }

    public virtual void Visit(ExpressionStatement node)
    {
        node.Expression.Accept(this);
    }

    public virtual void Visit(IntegerLiteral node)
    {
    }

    public virtual void Visit(FloatLiteral node)
    {
    }

    public virtual void Visit(BooleanLiteral node)
    {
    }

    public virtual void Visit(VariableExpression node)
    {
    }

    public virtual void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);
    }

    public virtual void Visit(BinaryExpression node)
    {
        node.Left.Accept(this);
        node.Right.Accept(this);
    }

    public virtual void Visit(CallExpression node)
    {
        foreach (Expression argument in node.Arguments)
        {
            argument.Accept(this);
        }
    }

    public virtual void Visit(IfStatement node)
    {
        node.Condition.Accept(this);
        node.ThenBlock.Accept(this);
        node.ElseBlock?.Accept(this);
    }

    public virtual void Visit(WhileStatement node)
    {
        node.Condition.Accept(this);
        node.Body.Accept(this);
    }

    public virtual void Visit(ForStatement node)
    {
        node.Initializer.Accept(this);
        node.Condition.Accept(this);
        node.Step.Accept(this);
        node.Body.Accept(this);
    }

    public virtual void Visit(BreakStatement node)
    {
    }
}