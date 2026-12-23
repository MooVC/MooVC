namespace MooVC.Syntax.CSharp.BaseTests;

using static MooVC.Syntax.CSharp.Base_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Base subject = Base.Unspecified;
        Qualification.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Base)));
    }
}