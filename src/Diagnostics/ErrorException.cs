using Common;

namespace Diagnostics;

// Стандартные конструкторы исключений не реализованы, поскольку позиция ошибки в исходном коде является обязательной.
#pragma warning disable RCS1194
public abstract class ErrorException(string message, SourcePosition position)
    : Exception(message)
{
    public SourcePosition Position { get; } = position;

    public sealed class RuntimeError(string message, SourcePosition position)
        : ErrorException(message, position);

    public sealed class SemanticError(string message, SourcePosition position)
        : ErrorException(message, position);

    public sealed class SyntaxError(string message, SourcePosition position)
        : ErrorException(message, position);

    public sealed class LexicalError(string message, SourcePosition position)
        : ErrorException(message, position);
}
#pragma warning restore RCS1194