using System.Globalization;

using Ast;
using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;
using Lexing;

using static Diagnostics.ErrorException;

namespace Execution;

public sealed class AstEvaluator(TextReader input, TextWriter output)
    : IAstVisitor
{
    private readonly TextReader _input = input;
    private readonly TextWriter _output = output;
    private readonly Stack<int> _values = new();

    public void Visit(ProgramNode node)
    {
        foreach (Declaration declaration in node.Declarations)
        {
            if (declaration is FunctionDeclaration { Name: "main" } mainFunction)
            {
                mainFunction.Accept(this);
                return;
            }
        }

        throw new InvalidOperationException("Entry point 'main' was not found");
    }

    public void Visit(FunctionDeclaration node)
    {
        node.Body.Accept(this);
    }

    public void Visit(ParameterDeclaration node)
    {
        throw new InvalidOperationException(
            $"Unexpected parameter '{node.Name}'");
    }

    public void Visit(BlockStatement node)
    {
        foreach (Statement statement in node.Statements)
        {
            statement.Accept(this);
        }
    }

    public void Visit(ExpressionStatement node)
    {
        node.Expression.Accept(this);
        _ = _values.Pop();
    }

    public void Visit(PrintStatement node)
    {
        node.Expression.Accept(this);

        int value = _values.Pop();

        _output.Write(value.ToString(CultureInfo.InvariantCulture) + "\n");
    }

    public void Visit(IntegerLiteral node)
    {
        _values.Push(node.Value);
    }

    public void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);

        int operand = _values.Pop();

        int result = node.Operator switch
        {
            TokenType.Minus => CheckedResult(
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
            TokenType.Plus => CheckedResult(
                (long)left + right, "+", node.Position),

            TokenType.Minus => CheckedResult(
                (long)left - right, "-", node.Position),

            TokenType.Star => CheckedResult(
                (long)left * right, "*", node.Position),

            TokenType.Slash => Divide(
                left, right, node.Position),

            _ => throw new InvalidOperationException(
                $"Unexpected binary operator '{node.Operator}'"),
        };

        _values.Push(result);
    }

    public void Visit(CallExpression node)
    {
        foreach (Expression argument in node.Arguments)
        {
            argument.Accept(this);
        }

        int result = node.Name switch
        {
            "inputInt" => ReadInteger(node.Position),

            "abs" => CheckedResult(
                Math.Abs((long)_values.Pop()), "abs", node.Position),

            "min" => EvaluateMinMax(isMinimum: true),

            "max" => EvaluateMinMax(isMinimum: false),

            _ => throw new InvalidOperationException(
                $"Unexpected function '{node.Name}'"),
        };

        _values.Push(result);
    }

    public void Visit(VariableDeclaration node)
    {
        throw new NotImplementedException();
    }

    public void Visit(DeclarationStatement node)
    {
        throw new NotImplementedException();
    }

    public void Visit(AssignmentStatement node)
    {
        throw new NotImplementedException();
    }

    public void Visit(ReturnStatement node)
    {
        throw new NotImplementedException();
    }

    public void Visit(VariableExpression node)
    {
        throw new NotImplementedException();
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

    private int EvaluateMinMax(bool isMinimum)
    {
        int second = _values.Pop();
        int first = _values.Pop();

        return isMinimum
            ? Math.Min(first, second)
            : Math.Max(first, second);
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
}