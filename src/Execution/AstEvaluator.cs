using System.Globalization;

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
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly Stack<int> _values = new();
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

        _values.Clear();
        _ = InvokeFunction(main, main.Position);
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
        CallFrame frame = CurrentFrame;

        if (frame.Function.ReturnType == AstType.Void)
        {
            if (node.Expression is not null)
            {
                throw new RuntimeError("A void function cannot return a value", node.Position);
            }

            frame.Return(null);
        }
        else
        {
            if (node.Expression is null)
            {
                throw new RuntimeError("A return value is required", node.Position);
            }

            frame.Return(EvaluateValue(node.Expression));
        }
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
        _values.Push(node.Value);
    }

    public void Visit(VariableExpression node)
    {
        _values.Push(CurrentFrame.Locals[node.Target!]);
    }

    public void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);

        int operand = _values.Pop();

        int result = node.Operator switch
        {
            UnaryOperator.Negate => -operand,

            _ => throw new InvalidOperationException(
                $"Unexpected unary operator '{node.Operator}'"),
        };

        _values.Push(result);
    }

    public void Visit(BinaryExpression node)
    {
        node.Left.Accept(this);
        node.Right.Accept(this);

        int right = _values.Pop();
        int left = _values.Pop();

        int result = node.Operator switch
        {
            BinaryOperator.Add => CheckedResult(
                (long)left + right, "+", node.Position),

            BinaryOperator.Subtract => CheckedResult(
                (long)left - right, "-", node.Position),

            BinaryOperator.Multiply => CheckedResult(
                (long)left * right, "*", node.Position),

            BinaryOperator.Divide => Divide(
                left, right, node.Position),

            _ => throw new InvalidOperationException(
                $"Unexpected binary operator '{node.Operator}'"),
        };

        _values.Push(result);
    }

    public void Visit(CallExpression node)
    {
        if (node.Target is FunctionDeclaration function)
        {
            if (_frames.Any(frame => frame.Function == function))
            {
                throw new RuntimeError(
                    $"Recursive call to '{function.Name}' is not allowed",
                    node.Position);
            }

            foreach (Expression argument in node.Arguments)
            {
                argument.Accept(this);
            }

            if (InvokeFunction(function, node.Position) is int value)
            {
                _values.Push(value);
            }

            return;
        }

        InvokeBuiltin(node);
    }

    private void ExecuteStatements(BlockStatement block)
    {
        foreach (Statement statement in block.Statements)
        {
            statement.Accept(this);

            if (CurrentFrame.HasReturned)
            {
                break;
            }
        }
    }

    private int EvaluateValue(Expression expression)
    {
        expression.Accept(this);

        return _values.Pop();
    }

    private void InvokeBuiltin(CallExpression node)
    {
        int[] arguments = EvaluateArguments(node.Arguments);

        if (node.Name == "printInt")
        {
            _output.Write(arguments[0].ToString(CultureInfo.InvariantCulture) + "\n");
            return;
        }

        int result = node.Name switch
        {
            "inputInt" => ReadInteger(node.Position),
            "abs" => Math.Abs(arguments[0]),
            "min" => arguments.Min(),
            "max" => arguments.Max(),
            _ => throw new InvalidOperationException(
                $"Unexpected builtin '{node.Name}'"),
        };

        _values.Push(result);
    }

    private int[] EvaluateArguments(IReadOnlyList<Expression> expressions)
    {
        int[] arguments = new int[expressions.Count];

        for (int i = 0; i < arguments.Length; i++)
        {
            arguments[i] = EvaluateValue(expressions[i]);
        }

        return arguments;
    }

    private int? InvokeFunction(
        FunctionDeclaration function,
        SourcePosition callPosition)
    {
        CallFrame frame = new(function);
        _frames.Push(frame);

        try
        {
            function.Accept(this);

            if (function.ReturnType == AstType.Void)
            {
                return null;
            }

            if (frame.ReturnValue is int value)
            {
                return value;
            }

            if (function.Name == "main")
            {
                return 0;
            }

            throw new RuntimeError(
                $"Function '{function.Name}' did not return a value",
                callPosition);
        }
        finally
        {
            _ = _frames.Pop();
        }
    }

    private static int Divide(int left, int right, SourcePosition position)
    {
        if (right == 0)
        {
            throw new RuntimeError("Division by zero", position);
        }

        return left / right;
    }

    private static int CheckedResult(long result, string operation, SourcePosition position)
    {
        if (result < MinIntegerValue || result > int.MaxValue)
        {
            throw new RuntimeError(
                $"Integer overflow in '{operation}'", position);
        }

        return (int)result;
    }

    private int ReadInteger(SourcePosition position)
    {
        string? line = _input.ReadLine();

        if (line is null)
        {
            throw new RuntimeError(
                "inputInt(): unexpected end of input",
                position);
        }

        string text = line.Trim(' ', '\t', '\n', '\r', '\f');
        if (text.Contains('\0')
            || !int.TryParse(
                text,
                NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out int value)
            || value < MinIntegerValue)
        {
            throw new RuntimeError(
                "inputInt(): input line is not a valid symmetric 32-bit integer",
                position);
        }

        return value;
    }
}