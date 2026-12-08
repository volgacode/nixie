using Ast.Expressions;

namespace Ast;

public interface IAstVisitor
{
    void Visit(IntegerLiteral node);

    void Visit(UnaryExpression node);

    void Visit(BinaryExpression node);

    void Visit(CallExpression node);
}