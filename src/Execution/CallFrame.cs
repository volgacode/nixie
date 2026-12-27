using Ast.Declarations;

namespace Execution;

internal sealed class CallFrame
{
    public Dictionary<LocalDeclaration, int> Locals { get; } = new();

    public bool HasReturned { get; private set; }

    public bool BreakRequested { get; set; }

    public int? ReturnValue { get; private set; }

    public void Return(int? value)
    {
        ReturnValue = value;
        HasReturned = true;
    }
}