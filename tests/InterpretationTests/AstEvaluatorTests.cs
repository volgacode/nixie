using Ast.Expressions;

using Common;

using Execution;

using Xunit;

namespace InterpretationTests;

public class AstEvaluatorTests
{
    public static TheoryData<bool, string> InvalidOperatorData() => new()
    {
        { true, "Unexpected unary operator '42'" },
        { false, "Unexpected binary operator '42'" },
    };

    [Theory]
    [MemberData(nameof(InvalidOperatorData))]
    public void Visit_InvalidOperator_ThrowsInvalidOperationException(
        bool isUnary, string expectedMessage)
    {
        SourcePosition position = new(1, 1);
        AstEvaluator evaluator = new(TextReader.Null, TextWriter.Null);

        Expression expression = isUnary
            ? new UnaryExpression(
                (UnaryOperator)42,
                new IntegerLiteral(1, position),
                position)
            : new BinaryExpression(
                new IntegerLiteral(1, position),
                (BinaryOperator)42,
                new IntegerLiteral(2, position),
                position);

        InvalidOperationException error =
            Assert.Throws<InvalidOperationException>(
                () => expression.Accept(evaluator));

        Assert.Equal(expectedMessage, error.Message);
    }
}