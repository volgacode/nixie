using Ast;

namespace Execution;

internal readonly struct RuntimeValue
{
    private readonly double _floating;
    private readonly int _integer;
    private readonly bool _boolean;

    public RuntimeValue(int value)
    {
        Type = AstType.Int;
        _integer = value;
    }

    public RuntimeValue(double value)
    {
        Type = AstType.Float;
        _floating = value;
    }

    public RuntimeValue(bool value)
    {
        Type = AstType.Bool;
        _boolean = value;
    }

    public AstType Type { get; }

    public int AsInt => Type == AstType.Int
        ? _integer
        : throw new InvalidOperationException();

    public double AsFloat => Type == AstType.Float
        ? _floating
        : throw new InvalidOperationException();

    public bool AsBool => Type == AstType.Bool
        ? _boolean
        : throw new InvalidOperationException();
}