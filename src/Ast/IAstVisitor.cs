using Ast.Expressions;

namespace Ast;

public interface IAstVisitor
{
    void Visit(IntegerLiteral node);
}