namespace MooVC.Syntax.CSharp.ScopesTests;

using static MooVC.Syntax.CSharp.Scopes_Resources;

public sealed class WhenPlusOperatorIsCalled
{
    [Test]
    public async Task GivenInvalidCombinationThenThrows()
    {
        // Arrange
        Scopes left = Scopes.Private;
        Scopes right = Scopes.Public;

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
        Scopes? left = default;
        Scopes right = Scopes.Public;

        // Act
        Action act = () => _ = left! + right;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(left),
            PlusOperatorLeftRequired.Format(nameof(Scopes), right));
    }

    [Test]
    public async Task GivenNullRightThenThrows()
    {
        // Arrange
        Scopes left = Scopes.Public;
        Scopes? right = default;

        // Act
        Action act = () => _ = left + right!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(right),
            PlusOperatorRightRequired.Format(nameof(Scopes), left));
    }

    [Test]
    public async Task GivenPrivateProtectedThenCombinedScopeReturned()
    {
        // Arrange
        Scopes left = Scopes.Private;
        Scopes right = Scopes.Protected;

        // Act
        Scopes result = left + right;

        // Assert
        _ = await Assert.That(result.ToString()).IsEqualTo("private protected");
    }

    [Test]
    public async Task GivenProtectedInternalThenCombinedScopeReturned()
    {
        // Arrange
        Scopes left = Scopes.Protected;
        Scopes right = Scopes.Internal;

        // Act
        Scopes result = left + right;

        // Assert
        _ = await Assert.That(result.ToString()).IsEqualTo("protected internal");
    }
}