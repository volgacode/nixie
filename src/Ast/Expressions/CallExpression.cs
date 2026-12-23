using Common;

namespace Ast.Expressions;

public sealed class CallExpression(
    string name,
    IReadOnlyList<Expression> arguments,
    SourcePosition position)
    : Expression(position)
{
    public string Name { get; } = name;

    public IReadOnlyList<Expression> Arguments { get; } = Array.AsReadOnly(arguments.ToArray());

    public IFunctionSymbol? Target { get; internal set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}