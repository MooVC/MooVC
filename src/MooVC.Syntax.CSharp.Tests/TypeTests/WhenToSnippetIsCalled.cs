namespace MooVC.Syntax.CSharp.TypeTests;

using static MooVC.Syntax.CSharp.Type_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenOptionsNotProvidedThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = new TestType();
        Type.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Type)));
    }

    [Test]
    public async Task GivenUndefinedThenReturnsEmptySnippet()
    {
        // Arrange
        var subject = new TestType { IsUndefinedValue = true };

        // Act
        var result = subject.ToSnippet(Type.Options.Default);

        // Assert
        _ = await Assert.That(result).IsEqualTo(Snippet.Empty);
    }
}