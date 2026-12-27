using Ast.Declarations;
using Ast.Expressions;
using Ast.Statements;

namespace Ast;

public interface IAstVisitor
{
    void Visit(ProgramNode node);

    void Visit(FunctionDeclaration node);

    void Visit(ParameterDeclaration node);

    void Visit(VariableDeclaration node);

    void Visit(BlockStatement node);

    void Visit(IfStatement node);

    void Visit(WhileStatement node);

    void Visit(ForStatement node);

    void Visit(BreakStatement node);

    void Visit(DeclarationStatement node);

    void Visit(AssignmentStatement node);

    void Visit(ReturnStatement node);

    void Visit(ExpressionStatement node);

    void Visit(IntegerLiteral node);

    void Visit(FloatLiteral node);

    void Visit(BooleanLiteral node);

    void Visit(VariableExpression node);

    void Visit(UnaryExpression node);

    void Visit(BinaryExpression node);

    void Visit(CallExpression node);
}