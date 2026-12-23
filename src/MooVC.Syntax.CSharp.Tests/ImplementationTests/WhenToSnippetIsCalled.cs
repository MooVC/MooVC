namespace MooVC.Syntax.CSharp.ImplementationTests;

using static MooVC.Syntax.CSharp.Implementation_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Implementation subject = Implementation.Unspecified;
        Qualification.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Implementation)));
    }
}