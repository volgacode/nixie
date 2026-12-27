using Ast.Declarations;

namespace Execution;

internal sealed class CallFrame
{
    public Dictionary<LocalDeclaration, RuntimeValue> Locals { get; } = new();

    public bool HasReturned { get; private set; }

    public bool BreakRequested { get; set; }

    public RuntimeValue? ReturnValue { get; private set; }

    public void Return(RuntimeValue? value)
    {
        ReturnValue = value;
        HasReturned = true;
    }
}