using Ast.Expressions;

using Common;

namespace Ast.Declarations;

public sealed class VariableDeclaration(
    string name,
    AstType variableType,
    Expression initializer,
    SourcePosition position)
    : LocalDeclaration(name, variableType, position)
{
    public AstType VariableType => ValueType;

    public Expression Initializer { get; } = initializer;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}