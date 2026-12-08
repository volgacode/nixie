using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Ast;

public interface IAstVisitor
{
    void Visit(ProgramNode node);

    void Visit(FunctionDeclaration node);

    void Visit(ParameterDeclaration node);

    void Visit(BlockStatement node);

    void Visit(ExpressionStatement node);

    void Visit(PrintStatement node);

    void Visit(IntegerLiteral node);

    void Visit(UnaryExpression node);

    void Visit(BinaryExpression node);

    void Visit(CallExpression node);
}