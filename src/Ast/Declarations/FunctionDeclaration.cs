using Ast.Statements;
using Lexing;

namespace Ast.Declarations;

public sealed class FunctionDeclaration(
    string name,
    AstType returnType,
    IReadOnlyList<ParameterDeclaration> parameters,
    BlockStatement body,
    SourcePosition position)
    : Declaration(position)
{
    public string Name { get; } = name;

    public AstType ReturnType { get; } = returnType;

    public IReadOnlyList<ParameterDeclaration> Parameters { get; } = parameters;

    public BlockStatement Body { get; } = body;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}