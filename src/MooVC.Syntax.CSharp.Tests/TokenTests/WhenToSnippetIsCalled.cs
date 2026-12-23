namespace MooVC.Syntax.CSharp.TokenTests;

using static MooVC.Syntax.CSharp.Token_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Token subject = Token.Unspecified;
        Qualification.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Token)));
    }
}