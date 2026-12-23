namespace MooVC.Syntax.SnippetTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.Snippet_Resources;

public sealed class WhenCombineIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Snippet subject = Snippet.Blank;
        Snippet.Options? options = default;

        // Act
        Action act = () => subject.Combine(options!, Snippet.Empty);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), CombineOptionsRequired);
    }

    [Test]
    public async Task GivenNullValuesThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Snippet subject = Snippet.Blank;
        Snippet[]? values = default;

        // Act
        Action act = () => subject.Combine(values!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(values), CombineSnippetsRequired);
    }

    [Test]
    public async Task GivenSnippetsContainingNullThenExistingItemExceptionIsThrown()
    {
        // Arrange
        Snippet subject = Snippet.Blank;
        Snippet[] values = [Snippet.Empty, null!];

        // Act
        Action act = () => subject.Combine(values);

        // Assert
        await GuardAssert.Throws<ExistingItemException>(act, nameof(values), CombineSnippetsRequired);
    }
}