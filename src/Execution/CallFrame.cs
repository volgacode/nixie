using Ast.Declarations;

namespace Execution;

internal sealed class CallFrame(FunctionDeclaration function)
{
    public FunctionDeclaration Function { get; } = function;

    public Dictionary<LocalDeclaration, int> Locals { get; } = new();

    public bool HasReturned { get; private set; }

    public int? ReturnValue { get; private set; }

    public void Return(int? value)
    {
        ReturnValue = value;
        HasReturned = true;
    }
}