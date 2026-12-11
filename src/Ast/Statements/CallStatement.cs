using Ast.Expressions;

using Common;

namespace Ast.Statements;

public sealed class CallStatement(
    string name,
    IReadOnlyList<Expression> arguments,
    SourcePosition callPosition,
    SourcePosition position)
    : Statement(position)
{
    public string Name { get; } = name;

    public IReadOnlyList<Expression> Arguments { get; } =
        Array.AsReadOnly(arguments.ToArray());

    public SourcePosition CallPosition { get; } = callPosition;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}