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
        RequireType(node.Initializer, node.ValueType);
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

    public override void Visit(FloatLiteral node)
    {
        node.ResultType = AstType.Float;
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

        node.ResultType = node.Operator switch
        {
            UnaryOperator.Negate => RequireNumericType(node.Operand),
            UnaryOperator.Not => RequireType(node.Operand, AstType.Bool),
            _ => throw new InvalidOperationException(),
        };
    }

    public override void Visit(BinaryExpression node)
    {
        base.Visit(node);

        AstType operandType = node.Operator switch
        {
            BinaryOperator.And or BinaryOperator.Or => RequireType(node.Left, AstType.Bool),
            BinaryOperator.Remainder => RequireType(node.Left, AstType.Int),
            _ => RequireNumericType(node.Left),
        };

        RequireType(node.Right, operandType);

        node.ResultType = node.Operator switch
        {
            BinaryOperator.Equal or BinaryOperator.NotEqual
                or BinaryOperator.Less or BinaryOperator.LessOrEqual
                or BinaryOperator.Greater or BinaryOperator.GreaterOrEqual => AstType.Bool,

            _ => operandType,
        };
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

    private static string TypeName(AstType type)
    {
        return type.ToString().ToLowerInvariant();
    }

    private static AstType RequireNumericType(Expression expression)
    {
        AstType type = RequireValueType(expression);

        if (type is not (AstType.Int or AstType.Float))
        {
            throw new SemanticError(
                $"Expected int or float but found {TypeName(type)}",
                expression.Position);
        }

        return type;
    }

    private static AstType RequireValueType(Expression expression)
    {
        if (expression.ResultType == AstType.Void)
        {
            throw new SemanticError(
                "A void function cannot be used as a value",
                expression.Position);
        }

        return expression.ResultType
            ?? throw new InvalidOperationException("Missing expression type");
    }

    private static AstType RequireType(Expression expression, AstType expected)
    {
        AstType actual = RequireValueType(expression);

        if (actual != expected)
        {
            throw new SemanticError(
                $"Expected {TypeName(expected)} but found {TypeName(actual)}",
                expression.Position);
        }

        return actual;
    }
}