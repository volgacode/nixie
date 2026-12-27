using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using static Diagnostics.ErrorException;

namespace Semantics;

internal sealed class TypeCheckingPass : AbstractPass
{
    private AstType _returnType;

    public override void Visit(FunctionDeclaration node)
    {
        _returnType = node.ReturnType;
        base.Visit(node);
    }

    public override void Visit(VariableDeclaration node)
    {
        base.Visit(node);
        RequireType(node.Initializer, node.VariableType);
    }

    public override void Visit(AssignmentStatement node)
    {
        base.Visit(node);
        RequireType(node.Value, node.Target!.ValueType);
    }

    public override void Visit(ReturnStatement node)
    {
        if (_returnType == AstType.Void)
        {
            if (node.Expression is not null)
            {
                throw new SemanticError(
                    "A void function cannot return a value", node.Position);
            }

            return;
        }

        if (node.Expression is null)
        {
            throw new SemanticError(
                "A return value is required", node.Position);
        }

        base.Visit(node);
        RequireType(node.Expression, _returnType);
    }

    public override void Visit(IntegerLiteral node)
    {
        node.ResultType = AstType.Int;
    }

    public override void Visit(VariableExpression node)
    {
        node.ResultType = node.Target!.ValueType;
    }

    public override void Visit(UnaryExpression node)
    {
        base.Visit(node);

        AstType type = node.Operator switch
        {
            UnaryOperator.Negate => AstType.Int,
            UnaryOperator.Not => AstType.Bool,

            _ => throw new InvalidOperationException(
                $"Unexpected unary operator '{node.Operator}'"),
        };

        RequireType(node.Operand, type);
        node.ResultType = type;
    }

    public override void Visit(BinaryExpression node)
    {
        base.Visit(node);

        (AstType operandType, AstType resultType) = node.Operator switch
        {
            BinaryOperator.Add or BinaryOperator.Subtract
                or BinaryOperator.Multiply or BinaryOperator.Divide
                => (AstType.Int, AstType.Int),

            BinaryOperator.Equal or BinaryOperator.NotEqual
                or BinaryOperator.Less or BinaryOperator.LessOrEqual
                or BinaryOperator.Greater or BinaryOperator.GreaterOrEqual
                => (AstType.Int, AstType.Bool),

            BinaryOperator.And or BinaryOperator.Or
                => (AstType.Bool, AstType.Bool),

            _ => throw new InvalidOperationException(
                $"Unexpected binary operator '{node.Operator}'"),
        };

        RequireType(node.Left, operandType);
        RequireType(node.Right, operandType);

        node.ResultType = resultType;
    }

    public override void Visit(CallExpression node)
    {
        IFunctionSymbol function = node.Target!;

        if (!function.AcceptsArgumentCount(node.Arguments.Count))
        {
            throw new SemanticError(
                $"Invalid argument count for '{node.Name}'", node.Position);
        }

        base.Visit(node);

        for (int i = 0; i < node.Arguments.Count; i++)
        {
            RequireType(node.Arguments[i], function.GetParameterType(i));
        }

        node.ResultType = function.ReturnType;
    }

    public override void Visit(IfStatement node)
    {
        base.Visit(node);
        RequireType(node.Condition, AstType.Bool);
    }

    public override void Visit(WhileStatement node)
    {
        base.Visit(node);
        RequireType(node.Condition, AstType.Bool);
    }

    public override void Visit(ForStatement node)
    {
        base.Visit(node);
        RequireType(node.Condition, AstType.Bool);
    }

    public override void Visit(BooleanLiteral node)
    {
        node.ResultType = AstType.Bool;
    }

    private static void RequireType(Expression expression, AstType expected)
    {
        if (expression.ResultType == AstType.Void)
        {
            throw new SemanticError(
                "A void function cannot be used as a value",
                expression.Position);
        }

        if (expression.ResultType != expected)
        {
            throw new SemanticError(
                $"Expected {expected} but found {expression.ResultType}",
                expression.Position);
        }
    }
}