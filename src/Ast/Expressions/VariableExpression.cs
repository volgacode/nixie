using Lexing;

namespace Ast.Expressions;

public sealed class VariableExpression(string name, SourcePosition position)
    : Expression(position)
{
    public string Name { get; } = name;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}