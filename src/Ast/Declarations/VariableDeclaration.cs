using Ast.Expressions;

using Lexing;

namespace Ast.Declarations;

public sealed class VariableDeclaration(
    string name,
    AstType variableType,
    Expression initializer,
    SourcePosition position)
    : Declaration(position)
{
    public string Name { get; } = name;

    public AstType VariableType { get; } = variableType;

    public Expression Initializer { get; } = initializer;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}