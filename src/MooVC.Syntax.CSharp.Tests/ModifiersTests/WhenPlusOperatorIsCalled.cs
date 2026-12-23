namespace MooVC.Syntax.CSharp.ModifiersTests;

using static MooVC.Syntax.CSharp.Modifiers_Resources;

public sealed class WhenPlusOperatorIsCalled
{
    [Test]
    public async Task GivenInvalidCombinationThenThrows()
    {
        // Arrange
        Modifiers left = Modifiers.Static;
        Modifiers right = Modifiers.Override;

        // Act
        Action act = () => _ = left + right;

        // Assert
        InvalidOperationException exception = await Assert.That(act).ThrowsExactly<InvalidOperationException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(PlusOperatorNotSupported.Format(left, right));
    }

    [Test]
    public async Task GivenNullLeftThenThrows()
    {
        // Arrange
        Modifiers? left = default;
        Modifiers right = Modifiers.Abstract;

        // Act
        Action act = () => _ = left! + right;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(left),
            PlusOperatorLeftRequired.Format(nameof(Modifiers), right));
    }

    [Test]
    public async Task GivenNullRightThenThrows()
    {
        // Arrange
        Modifiers left = Modifiers.Static;
        Modifiers? right = default;

        // Act
        Action act = () => _ = left + right!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(right),
            PlusOperatorRightRequired.Format(nameof(Modifiers), left));
    }

    [Test]
    public async Task GivenSealedOverrideThenCombinedModifiersReturned()
    {
        // Arrange
        Modifiers left = Modifiers.Sealed;
        Modifiers right = Modifiers.Override;

        // Act
        Modifiers result = left + right;

        // Assert
        _ = await Assert.That(result.ToString()).IsEqualTo("sealed override");
    }

    [Test]
    public async Task GivenStaticAbstractThenCombinedModifiersReturned()
    {
        // Arrange
        Modifiers left = Modifiers.Static;
        Modifiers right = Modifiers.Abstract;

        // Act
        Modifiers result = left + right;

        // Assert
        _ = await Assert.That(result.ToString()).IsEqualTo("static abstract");
    }
}