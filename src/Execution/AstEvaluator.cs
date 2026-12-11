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
    private readonly Dictionary<string, FunctionDeclaration> _functions = new(StringComparer.Ordinal);
    private readonly Dictionary<string, BuiltinFunction> _builtins;

    public AstEvaluator(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;

        _builtins = new Dictionary<string, BuiltinFunction>(StringComparer.Ordinal)
        {
            ["printInt"] = new(
                1,
                1,
                null,
                (arguments, _) =>
                {
                    _output.Write(arguments[0].ToString(CultureInfo.InvariantCulture) + "\n");
                    return null;
                }),

            ["inputInt"] = new(
                0,
                0,
                AstType.Int,
                (_, position) => ReadInteger(position)),

            ["abs"] = new(
                1,
                1,
                AstType.Int,
                static (arguments, position) =>
                    CheckedResult(Math.Abs((long)arguments[0]), "abs", position)),

            ["min"] = new(
                1,
                int.MaxValue,
                AstType.Int,
                static (arguments, _) => arguments.Min()),

            ["max"] = new(
                1,
                int.MaxValue,
                AstType.Int,
                static (arguments, _) => arguments.Max()),
        };
    }

    private CallFrame CurrentFrame => _frames.Peek();

    public void Visit(ProgramNode node)
    {
        _functions.Clear();
        _values.Clear();

        foreach (FunctionDeclaration function in node.Declarations)
        {
            if (_builtins.ContainsKey(function.Name)
                || !_functions.TryAdd(function.Name, function))
            {
                throw new SemanticError(
                    $"Duplicate function '{function.Name}'",
                    function.Position);
            }
        }

        if (!_functions.TryGetValue("main", out FunctionDeclaration? main))
        {
            throw new SemanticError("Entry point 'main' was not found", node.Position);
        }

        if (main.ReturnType != AstType.Int || main.Parameters.Count != 0)
        {
            throw new SemanticError("Entry point must be int main()", main.Position);
        }

        _ = InvokeFunction(main, [], main.Position);
    }

    public void Visit(FunctionDeclaration node)
    {
        ExecuteStatements(node.Body);
    }

    public void Visit(ParameterDeclaration node)
    {
        int value = _values.Pop();

        DeclareVariable(
            node.Name,
            () => value,
            node.Position);
    }

    public void Visit(VariableDeclaration node)
    {
        DeclareVariable(
            node.Name,
            () => EvaluateValue(node.Initializer),
            node.Position);
    }

    public void Visit(BlockStatement node)
    {
        Scope previous = CurrentFrame.Scope;
        CurrentFrame.Scope = new Scope(previous);

        try
        {
            ExecuteStatements(node);
        }
        finally
        {
            CurrentFrame.Scope = previous;
        }
    }

    public void Visit(DeclarationStatement node)
    {
        node.Declaration.Accept(this);
    }

    public void Visit(AssignmentStatement node)
    {
        Scope scope = ResolveVariable(node.Name, node.Position);
        int value = EvaluateValue(node.Value);
        scope.Assign(node.Name, value);
    }

    public void Visit(ReturnStatement node)
    {
        CallFrame frame = CurrentFrame;

        if (frame.Function.ReturnType is null)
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
        _ = EvaluateValue(node.Expression);
    }

    public void Visit(CallStatement node)
    {
        _ = InvokeCall(node.Name, node.Arguments, node.CallPosition, allowVoid: true);
    }

    public void Visit(IntegerLiteral node)
    {
        _values.Push(node.Value);
    }

    public void Visit(VariableExpression node)
    {
        _values.Push(ResolveVariable(node.Name, node.Position).Read(node.Name));
    }

    public void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);

        int operand = _values.Pop();

        int result = node.Operator switch
        {
            UnaryOperator.Negate => CheckedResult(
                -(long)operand, "-", node.Position),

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
        int result = InvokeCall(
            node.Name,
            node.Arguments,
            node.Position,
            allowVoid: false)
            ?? throw new InvalidOperationException(
                "A call expression must produce a value");

        _values.Push(result);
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

    private void EnsureNameAvailable(string name, SourcePosition position)
    {
        if (_builtins.ContainsKey(name)
            || _functions.ContainsKey(name)
            || CurrentFrame.Scope.Find(name) is not null)
        {
            throw new RuntimeError($"Name '{name}' is already declared", position);
        }
    }

    private void DeclareVariable(
        string name,
        Func<int> getValue,
        SourcePosition position)
    {
        EnsureNameAvailable(name, position);
        int value = getValue();
        CurrentFrame.Scope.Declare(name, value);
    }

    private Scope ResolveVariable(string name, SourcePosition position)
    {
        return CurrentFrame.Scope.Find(name)
            ?? throw new RuntimeError($"Unknown variable '{name}'", position);
    }

    private int EvaluateValue(Expression expression)
    {
        expression.Accept(this);

        return _values.Pop();
    }

    private int? InvokeCall(
        string name,
        IReadOnlyList<Expression> arguments,
        SourcePosition position,
        bool allowVoid)
    {
        if (name == "main")
        {
            throw new RuntimeError(
                "Calling 'main' is not allowed", position);
        }

        if (_builtins.TryGetValue(name, out BuiltinFunction? builtin))
        {
            int count = arguments.Count;

            if (count < builtin.MinArguments || count > builtin.MaxArguments)
            {
                throw new RuntimeError(
                    $"Invalid argument count for '{name}'", position);
            }

            EnsureValueAllowed(
                builtin.ReturnType is null,
                allowVoid,
                position);

            return builtin.Invoke(
                EvaluateArguments(arguments), position);
        }

        if (!_functions.TryGetValue(name, out FunctionDeclaration? function))
        {
            if (CurrentFrame.Scope.Find(name) is not null)
            {
                throw new RuntimeError(
                    $"'{name}' is not a function", position);
            }

            throw new RuntimeError(
                $"Unknown function '{name}'", position);
        }

        if (arguments.Count != function.Parameters.Count)
        {
            throw new RuntimeError(
                $"Invalid argument count for '{name}'", position);
        }

        EnsureValueAllowed(
            function.ReturnType is null,
            allowVoid,
            position);

        foreach (CallFrame activeFrame in _frames)
        {
            if (activeFrame.Function == function)
            {
                throw new RuntimeError(
                    $"Recursive call to '{function.Name}' is not supported",
                    position);
            }
        }

        return InvokeFunction(
            function, EvaluateArguments(arguments), position);
    }

    private static void EnsureValueAllowed(bool isVoid, bool allowVoid, SourcePosition position)
    {
        if (isVoid && !allowVoid)
        {
            throw new RuntimeError("A void function cannot be used as a value", position);
        }
    }

    private int[] EvaluateArguments(
    IReadOnlyList<Expression> expressions)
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
        int[] arguments,
        SourcePosition callPosition)
    {
        CallFrame frame = new(function);
        _frames.Push(frame);

        try
        {
            for (int i = 0; i < arguments.Length; i++)
            {
                _values.Push(arguments[i]);
                function.Parameters[i].Accept(this);
            }

            function.Accept(this);

            if (function.ReturnType is null)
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

        return CheckedResult((long)left / right, "/", position);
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
                "inputInt(): input line is not a valid 32-bit integer",
                position);
        }

        return value;
    }

    private sealed record BuiltinFunction(
        int MinArguments,
        int MaxArguments,
        AstType? ReturnType,
        Func<int[], SourcePosition, int?> Invoke);
}