using Ast.Declarations;

namespace Execution;

internal sealed class CallFrame(FunctionDeclaration function)
{
    public FunctionDeclaration Function { get; } = function;

    public Scope Scope { get; set; } = new();

    public bool HasReturned { get; set; }

    public int? ReturnValue { get; set; }
}