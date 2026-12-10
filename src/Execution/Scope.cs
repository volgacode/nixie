namespace Execution;

internal sealed class Scope(Scope? parent = null)
{
    private readonly Dictionary<string, int> _variables =
        new(StringComparer.Ordinal);

    public Scope? Parent { get; } = parent;

    public Scope? Find(string name)
    {
        return _variables.ContainsKey(name)
            ? this
            : Parent?.Find(name);
    }

    public void Declare(string name, int value)
    {
        _variables.Add(name, value);
    }

    public int Read(string name)
    {
        return _variables[name];
    }

    public void Assign(string name, int value)
    {
        _variables[name] = value;
    }
}