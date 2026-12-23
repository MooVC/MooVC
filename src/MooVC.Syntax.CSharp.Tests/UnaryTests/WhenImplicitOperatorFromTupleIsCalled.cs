namespace MooVC.Syntax.CSharp.UnaryTests;

using static MooVC.Syntax.CSharp.Unary_Resources;

public sealed class WhenImplicitOperatorFromTupleIsCalled
{
    [Test]
    public async Task GivenNullBodyThenThrows()
    {
        // Arrange
        (Snippet Body, Unary.Types Type) unary = (null!, Unary.Types.Plus);

        // Act
        Action act = () => _ = (Unary)unary;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(unary)}.{nameof(unary.Body)}",
            OperatorBodyRequired);
    }

    [Test]
    public async Task GivenNullTypeThenThrows()
    {
        // Arrange
        (Snippet Body, Unary.Types Type) unary = (Snippet.Empty, null!);

        // Act
        Action act = () => _ = (Unary)unary;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(unary)}.{nameof(unary.Type)}",
            OperatorTypeRequired);
    }
}