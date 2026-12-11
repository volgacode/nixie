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
                AstType.Void,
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

    public int ExitCode { get; private set; }

    private CallFrame CurrentFrame => _frames.Peek();

    public void Visit(ProgramNode node)
    {
        _functions.Clear();
        _values.Clear();
        ExitCode = 0;

        foreach (Declaration declaration in node.Declarations)
        {
            if (declaration is not FunctionDeclaration function)
            {
                throw new RuntimeError("Expected a function declaration", declaration.Position);
            }

            if (_builtins.ContainsKey(function.Name) || !_functions.TryAdd(function.Name, function))
            {
                throw new RuntimeError($"Duplicate function '{function.Name}'", function.Position);
            }
        }

        if (!_functions.TryGetValue("main", out FunctionDeclaration? main))
        {
            throw new RuntimeError("Entry point 'main' was not found", node.Position);
        }

        if (main.ReturnType != AstType.Int || main.Parameters.Count != 0)
        {
            throw new RuntimeError("Entry point must be int main()", main.Position);
        }

        ExitCode = InvokeFunction(main, []) ?? 0;
    }

    public void Visit(FunctionDeclaration node)
    {
        ExecuteStatements(node.Body);
    }

    public void Visit(ParameterDeclaration node)
    {
        DeclareVariable(node.Name, _values.Pop(), node.Position);
    }

    public void Visit(VariableDeclaration node)
    {
        EnsureNameAvailable(node.Name, node.Position);
        int value = EvaluateValue(node.Initializer);
        CurrentFrame.Scope.Declare(node.Name, value);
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
        if (node.Expression is CallExpression call)
        {
            _ = InvokeCall(call, allowVoid: true);
        }
        else
        {
            _ = EvaluateValue(node.Expression);
        }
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
        int? result = InvokeCall(node, allowVoid: false);
        _values.Push(result ?? throw new InvalidOperationException("Expected a function result"));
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

    private void DeclareVariable(string name, int value, SourcePosition position)
    {
        EnsureNameAvailable(name, position);
        CurrentFrame.Scope.Declare(name, value);
    }

    private Scope ResolveVariable(string name, SourcePosition position)
    {
        return CurrentFrame.Scope.Find(name)
            ?? throw new RuntimeError($"Unknown variable '{name}'", position);
    }

    private int EvaluateValue(Expression expression)
    {
        int previousCount = _values.Count;

        expression.Accept(this);

        if (_values.Count != previousCount + 1)
        {
            throw new InvalidOperationException(
                "Expression must push exactly one value onto the stack.");
        }

        return _values.Pop();
    }

    private int? InvokeCall(CallExpression node, bool allowVoid)
    {
        if (node.Name == "main")
        {
            throw new RuntimeError("Calling 'main' is not allowed", node.Position);
        }

        if (_builtins.TryGetValue(node.Name, out BuiltinFunction? builtin))
        {
            int count = node.Arguments.Count;

            if (count < builtin.MinArguments || count > builtin.MaxArguments)
            {
                throw new RuntimeError($"Invalid argument count for '{node.Name}'", node.Position);
            }

            EnsureValueAllowed(
                builtin.ReturnType == AstType.Void,
                allowVoid,
                node.Position);

            return builtin.Invoke(EvaluateArguments(node), node.Position);
        }

        if (!_functions.TryGetValue(node.Name, out FunctionDeclaration? function))
        {
            throw new RuntimeError($"Unknown function '{node.Name}'", node.Position);
        }

        if (node.Arguments.Count != function.Parameters.Count)
        {
            throw new RuntimeError($"Invalid argument count for '{node.Name}'", node.Position);
        }

        EnsureValueAllowed(function.ReturnType == AstType.Void, allowVoid, node.Position);

        foreach (CallFrame activeFrame in _frames)
        {
            if (activeFrame.Function == function)
            {
                throw new RuntimeError($"Recursive call to '{function.Name}' is not supported", node.Position);
            }
        }

        return InvokeFunction(function, EvaluateArguments(node));
    }

    private static void EnsureValueAllowed(bool isVoid, bool allowVoid, SourcePosition position)
    {
        if (isVoid && !allowVoid)
        {
            throw new RuntimeError("A void function cannot be used as a value", position);
        }
    }

    private int[] EvaluateArguments(CallExpression node)
    {
        int[] arguments = new int[node.Arguments.Count];

        for (int i = 0; i < arguments.Length; i++)
        {
            arguments[i] = EvaluateValue(node.Arguments[i]);
        }

        return arguments;
    }

    private int? InvokeFunction(FunctionDeclaration function, int[] arguments)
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

            throw new RuntimeError($"Function '{function.Name}' did not return a value", function.Position);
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
        if (result < int.MinValue || result > int.MaxValue)
        {
            throw new RuntimeError(
                $"Integer overflow in '{operation}'", position);
        }

        return (int)result;
    }

    private static bool IsIntegerText(string text)
    {
        if (text.Length == 0)
        {
            return false;
        }

        int start = text[0] is '+' or '-' ? 1 : 0;

        if (start == text.Length)
        {
            return false;
        }

        for (int i = start; i < text.Length; i++)
        {
            if (!char.IsAsciiDigit(text[i]))
            {
                return false;
            }
        }

        return true;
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

        if (!IsIntegerText(text)
            || !int.TryParse(
                text,
                NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out int value))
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
        AstType ReturnType,
        Func<int[], SourcePosition, int?> Invoke);
}