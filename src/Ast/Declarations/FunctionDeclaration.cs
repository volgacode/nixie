using Ast.Statements;
using Lexing;

namespace Ast.Declarations;

public sealed class FunctionDeclaration(
    string name,
    TokenType returnType,
    IReadOnlyList<ParameterDeclaration> parameters,
    BlockStatement body,
    SourcePosition position)
    : Declaration(position)
{
    public string Name { get; } = name;

    public TokenType ReturnType { get; } = returnType;

    public IReadOnlyList<ParameterDeclaration> Parameters { get; } = parameters;

    public BlockStatement Body { get; } = body;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}