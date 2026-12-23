namespace MooVC.Syntax.CSharp.ComparisonTests;

using static MooVC.Syntax.CSharp.Comparison_Resources;

public sealed class WhenImplicitOperatorFromTupleIsCalled
{
    [Test]
    public async Task GivenNullBodyThenThrows()
    {
        // Arrange
        (Snippet Body, Comparison.Types Type) comparison = (null!, Comparison.Types.Equality);

        // Act
        Action act = () => _ = (Comparison)comparison;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(comparison)}.{nameof(comparison.Body)}",
            OperatorBodyRequired);
    }

    [Test]
    public async Task GivenNullTypeThenThrows()
    {
        // Arrange
        (Snippet Body, Comparison.Types Type) comparison = (Snippet.Empty, null!);

        // Act
        Action act = () => _ = (Comparison)comparison;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(comparison)}.{nameof(comparison.Type)}",
            OperatorTypeRequired);
    }
}