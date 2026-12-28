using Common;

namespace Diagnostics;

// Стандартные конструкторы исключений не реализованы, поскольку позиция ошибки в исходном коде является обязательной.
#pragma warning disable RCS1194
public abstract class ErrorException(string message, SourcePosition position, string kind)
    : Exception(message)
{
    public SourcePosition Position { get; } = position;

    public string Kind { get; } = kind;

    public sealed class RuntimeError(string message, SourcePosition position)
        : ErrorException(message, position, "runtime error");

    public sealed class SemanticError(string message, SourcePosition position)
        : ErrorException(message, position, "semantic error");

    public sealed class SyntaxError(string message, SourcePosition position)
        : ErrorException(message, position, "syntax error");

    public sealed class LexicalError(string message, SourcePosition position)
        : ErrorException(message, position, "lexical error");
}
#pragma warning restore RCS1194