using Lexing;

namespace Ast.Expressions;

public sealed class UnaryExpression(
    TokenType @operator,
    Expression operand,
    SourcePosition position)
    : Expression(position)
{
    public TokenType Operator { get; } = @operator;

    public Expression Operand { get; } = operand;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}