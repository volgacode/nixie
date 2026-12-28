using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

using Common;

using static Diagnostics.ErrorException;

namespace Execution;

public sealed class AstEvaluator : IAstVisitor
{
    private const int MinIntegerValue = -int.MaxValue;
    private static readonly Regex FloatInputPattern = new(@"\A[+-]?[0-9]+(?:\.[0-9]+)?(?:[eE][+-]?[0-9]+)?\z");
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly Stack<RuntimeValue> _values = new();
    private readonly Stack<CallFrame> _frames = new();

    public AstEvaluator(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    private CallFrame CurrentFrame => _frames.Peek();

    public void Visit(ProgramNode node)
    {
        FunctionDeclaration main = node.EntryPoint
            ?? throw new InvalidOperationException(
                "Semantic analysis is required before execution");

        _ = InvokeFunction(main);
    }

    public void Visit(FunctionDeclaration node)
    {
        for (int i = node.Parameters.Count - 1; i >= 0; i--)
        {
            node.Parameters[i].Accept(this);
        }

        node.Body.Accept(this);
    }

    public void Visit(ParameterDeclaration node)
    {
        CurrentFrame.Locals.Add(node, _values.Pop());
    }

    public void Visit(VariableDeclaration node)
    {
        CurrentFrame.Locals[node] = EvaluateValue(node.Initializer);
    }

    public void Visit(BlockStatement node)
    {
        ExecuteStatements(node);
    }

    public void Visit(DeclarationStatement node)
    {
        node.Declaration.Accept(this);
    }

    public void Visit(AssignmentStatement node)
    {
        CurrentFrame.Locals[node.Target!] = EvaluateValue(node.Value);
    }

    public void Visit(ReturnStatement node)
    {
        CurrentFrame.Return(node.Expression is null ? null : EvaluateValue(node.Expression));
    }

    public void Visit(ExpressionStatement node)
    {
        node.Expression.Accept(this);

        if (node.Expression.ResultType != AstType.Void)
        {
            _ = _values.Pop();
        }
    }

    public void Visit(IntegerLiteral node)
    {
        _values.Push(new RuntimeValue(node.Value));
    }

    public void Visit(FloatLiteral node)
    {
        _values.Push(new RuntimeValue(node.Value));
    }

    public void Visit(BooleanLiteral node)
    {
        _values.Push(new RuntimeValue(node.Value));
    }

    public void Visit(VariableExpression node)
    {
        _values.Push(CurrentFrame.Locals[node.Target!]);
    }

    public void Visit(UnaryExpression node)
    {
        RuntimeValue operand = EvaluateValue(node.Operand);

        RuntimeValue result = node.Operator switch
        {
            UnaryOperator.Not => new RuntimeValue(!operand.AsBool),
            UnaryOperator.Negate when operand.Type == AstType.Int => new RuntimeValue(-operand.AsInt),
            UnaryOperator.Negate => new RuntimeValue(-operand.AsFloat),

            _ => throw new InvalidOperationException(),
        };

        _values.Push(result);
    }

    public void Visit(BinaryExpression node)
    {
        RuntimeValue left = EvaluateValue(node.Left);

        if (node.Operator == BinaryOperator.And)
        {
            _values.Push(left.AsBool ? EvaluateValue(node.Right) : left);
            return;
        }

        if (node.Operator == BinaryOperator.Or)
        {
            _values.Push(left.AsBool ? left : EvaluateValue(node.Right));
            return;
        }

        RuntimeValue right = EvaluateValue(node.Right);

        _values.Push(left.Type == AstType.Int
            ? EvaluateInteger(node, left.AsInt, right.AsInt)
            : EvaluateFloat(node, left.AsFloat, right.AsFloat));
    }

    public void Visit(CallExpression node)
    {
        if (node.Target is FunctionDeclaration function)
        {
            if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
            {
                throw new RuntimeError(
                    "Call stack limit exceeded",
                    node.Position);
            }

            foreach (Expression argument in node.Arguments)
            {
                argument.Accept(this);
            }

            if (InvokeFunction(function) is RuntimeValue value)
            {
                _values.Push(value);
            }

            return;
        }

        if (node.Target is BuiltinFunction builtin)
        {
            InvokeBuiltin(builtin.Kind, node);
            return;
        }

        throw new InvalidOperationException($"Unresolved function '{node.Name}'");
    }

    public void Visit(IfStatement node)
    {
        if (EvaluateValue(node.Condition).AsBool)
        {
            node.ThenBlock.Accept(this);
        }
        else
        {
            node.ElseBlock?.Accept(this);
        }
    }

    public void Visit(WhileStatement node)
    {
        ExecuteLoop(node.Condition, node.Body, null);
    }

    public void Visit(ForStatement node)
    {
        node.Initializer.Accept(this);
        ExecuteLoop(node.Condition, node.Body, node.Step);
    }

    public void Visit(BreakStatement node)
    {
        CurrentFrame.BreakRequested = true;
    }

    private void ExecuteLoop(
        Expression condition,
        BlockStatement body,
        AssignmentStatement? step)
    {
        while (EvaluateValue(condition).AsBool)
        {
            body.Accept(this);

            if (CurrentFrame.HasReturned)
            {
                return;
            }

            if (CurrentFrame.BreakRequested)
            {
                CurrentFrame.BreakRequested = false;
                return;
            }

            step?.Accept(this);
        }
    }

    private void ExecuteStatements(BlockStatement block)
    {
        foreach (Statement statement in block.Statements)
        {
            statement.Accept(this);

            if (CurrentFrame.HasReturned || CurrentFrame.BreakRequested)
            {
                break;
            }
        }
    }

    private RuntimeValue EvaluateValue(Expression expression)
    {
        expression.Accept(this);

        return _values.Pop();
    }

    private void InvokeBuiltin(BuiltinKind kind, CallExpression node)
    {
        RuntimeValue[] arguments = EvaluateArguments(node.Arguments);

        switch (kind)
        {
            case BuiltinKind.PrintInt:
                _output.Write(arguments[0].AsInt.ToString(CultureInfo.InvariantCulture) + "\n");
                return;
            case BuiltinKind.InputInt:
                _values.Push(new RuntimeValue(ReadInteger(node)));
                return;
            case BuiltinKind.PrintFloat:
                PrintFloat(arguments[0].AsFloat);
                return;
            case BuiltinKind.InputFloat:
                _values.Push(new RuntimeValue(ReadFloat(node)));
                return;
            case BuiltinKind.ToFloat:
                _values.Push(new RuntimeValue((double)arguments[0].AsInt));
                return;
            case BuiltinKind.ToInt:
                _values.Push(new RuntimeValue(ToInteger(arguments[0].AsFloat, node)));
                return;
            case BuiltinKind.Abs:
                _values.Push(new RuntimeValue(Math.Abs(arguments[0].AsInt)));
                return;
            case BuiltinKind.Min:
                _values.Push(new RuntimeValue(arguments.Min(static x => x.AsInt)));
                return;
            case BuiltinKind.Max:
                _values.Push(new RuntimeValue(arguments.Max(static x => x.AsInt)));
                return;
            default:
                throw new InvalidOperationException($"Unexpected builtin '{kind}'");
        }
    }

    private void PrintFloat(double value)
    {
        string text = value == 0
            ? "0"
            : value.ToString("R", CultureInfo.InvariantCulture);

        _output.Write(text + "\n");
    }

    private string ReadNumberLine(CallExpression node)
    {
        string line = _input.ReadLine()
            ?? throw new RuntimeError(
                $"Unexpected end of input in {node.Name}()", node.Position);

        return line.Trim(' ', '\t', '\n', '\r', '\f');
    }

    private double ReadFloat(CallExpression node)
    {
        string text = ReadNumberLine(node);

        if (!FloatInputPattern.IsMatch(text)
            || !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            || !double.IsFinite(value))
        {
            throw new RuntimeError(
                $"Invalid float input for {node.Name}()",
                node.Position);
        }

        return value;
    }

    private int ReadInteger(CallExpression node)
    {
        string text = ReadNumberLine(node);

        if (text.Contains('\0')
            || !int.TryParse(
                text,
                NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out int value)
            || value < MinIntegerValue)
        {
            throw new RuntimeError(
                $"Invalid input for {node.Name}(), expected a symmetric 32-bit integer",
                node.Position);
        }

        return value;
    }

    private static int ToInteger(double value, CallExpression node)
    {
        double truncated = Math.Truncate(value);

        if (truncated < MinIntegerValue || truncated > int.MaxValue)
        {
            throw new RuntimeError(
                $"Integer overflow in {node.Name}()", node.Position);
        }

        return (int)truncated;
    }

    private RuntimeValue[] EvaluateArguments(IReadOnlyList<Expression> expressions)
    {
        RuntimeValue[] arguments = new RuntimeValue[expressions.Count];

        for (int i = 0; i < arguments.Length; i++)
        {
            arguments[i] = EvaluateValue(expressions[i]);
        }

        return arguments;
    }

    private RuntimeValue? InvokeFunction(FunctionDeclaration function)
    {
        CallFrame frame = new();
        _frames.Push(frame);

        try
        {
            function.Accept(this);

            return frame.ReturnValue;
        }
        finally
        {
            _ = _frames.Pop();
        }
    }

    private static RuntimeValue EvaluateInteger(
        BinaryExpression node, int left, int right)
    {
        if (right == 0 && node.Operator is BinaryOperator.Divide or BinaryOperator.Remainder)
        {
            throw new RuntimeError("Division by zero", node.Position);
        }

        return node.Operator switch
        {
            BinaryOperator.Add => CheckedInteger(
                (long)left + right, "+", node.Position),

            BinaryOperator.Subtract => CheckedInteger(
                (long)left - right, "-", node.Position),

            BinaryOperator.Multiply => CheckedInteger(
                (long)left * right, "*", node.Position),

            BinaryOperator.Divide => new RuntimeValue(left / right),
            BinaryOperator.Remainder => new RuntimeValue(left % right),

            _ => Compare(node.Operator, left.CompareTo(right)),
        };
    }

    private static RuntimeValue EvaluateFloat(
        BinaryExpression node, double left, double right)
    {
        if (node.Operator == BinaryOperator.Divide && right == 0)
        {
            throw new RuntimeError("Division by zero", node.Position);
        }

        return node.Operator switch
        {
            BinaryOperator.Add => CheckedFloat(left + right, node.Position),
            BinaryOperator.Subtract => CheckedFloat(left - right, node.Position),
            BinaryOperator.Multiply => CheckedFloat(left * right, node.Position),
            BinaryOperator.Divide => CheckedFloat(left / right, node.Position),

            _ => Compare(node.Operator, left.CompareTo(right)),
        };
    }

    private static RuntimeValue CheckedInteger(
        long result, string operation, SourcePosition position)
    {
        if (result < MinIntegerValue || result > int.MaxValue)
        {
            throw new RuntimeError(
                $"Integer overflow in '{operation}'", position);
        }

        return new RuntimeValue((int)result);
    }

    private static RuntimeValue CheckedFloat(
        double result, SourcePosition position)
    {
        if (!double.IsFinite(result))
        {
            throw new RuntimeError("Floating-point overflow", position);
        }

        return new RuntimeValue(result);
    }

    private static RuntimeValue Compare(BinaryOperator operation, int order)
    {
        bool result = operation switch
        {
            BinaryOperator.Equal => order == 0,
            BinaryOperator.NotEqual => order != 0,
            BinaryOperator.Less => order < 0,
            BinaryOperator.LessOrEqual => order <= 0,
            BinaryOperator.Greater => order > 0,
            BinaryOperator.GreaterOrEqual => order >= 0,

            _ => throw new InvalidOperationException(),
        };

        return new RuntimeValue(result);
    }
}