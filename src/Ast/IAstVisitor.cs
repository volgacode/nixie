using Ast.Expressions;
using Ast.Statements;

namespace Ast;

public interface IAstVisitor
{
    void Visit(IntegerLiteral node);

    void Visit(UnaryExpression node);

    void Visit(BinaryExpression node);

    void Visit(CallExpression node);

    void Visit(ExpressionStatement node);

    void Visit(PrintStatement node);

    void Visit(BlockStatement node);
}