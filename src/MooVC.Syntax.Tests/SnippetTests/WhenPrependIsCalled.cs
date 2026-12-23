namespace MooVC.Syntax.SnippetTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.Snippet_Resources;

public sealed class WhenPrependIsCalled
{
    private const string Alpha = "alpha";
    private const string Beta = "beta";
    private const string Gamma = "gamma";
    private const string Phi = "phi";

    [Test]
    public async Task GivenMultiLineValuesThenTheLinesArePrepended()
    {
        // Arrange
        string expected = string.Join(Environment.NewLine, Beta, Phi, Gamma, Alpha);
        var subject = Snippet.From(Alpha);

        // Act
        Snippet result = subject.Prepend($"{Beta}{Environment.NewLine}{Phi}", Gamma);

        // Assert
        string text = result.ToString();
        _ = await Assert.That(text).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenNullOptionsAndValuesThenThrows()
    {
        // Arrange
        var subject = Snippet.From(Alpha);
        Snippet.Options? options = default;

        // Act
        Action act = () => subject.Prepend(options!, Beta);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), CombineOptionsRequired);
    }

    [Test]
    public async Task GivenSnippetsThenTheyArePrepended()
    {
        // Arrange
        string expected = string.Join(Environment.NewLine, Beta, Phi, Gamma, Alpha);

        var subject = Snippet.From(Alpha);
        var first = Snippet.From($"{Beta}{Environment.NewLine}{Phi}");
        var second = Snippet.From(Gamma);

        // Act
        Snippet result = subject.Prepend(first, second);

        // Assert
        string text = result.ToString();
        _ = await Assert.That(text).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenStringValuesThenTheyArePrepended()
    {
        // Arrange
        string expected = string.Join(Environment.NewLine, Beta, Gamma, Alpha);
        var subject = Snippet.From(Alpha);

        // Act
        Snippet result = subject.Prepend(Beta, Gamma);

        // Assert
        string text = result.ToString();
        _ = await Assert.That(text).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenNullSnippetsThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = Snippet.From(Alpha);
        Snippet[]? values = default;

        // Act
        Action act = () => subject.Prepend(values!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(values), CombineSnippetsRequired);
    }

    [Test]
    public async Task GivenNullStringValuesThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = Snippet.From(Alpha);
        string[]? values = default;
        string expected = FromValueRequired.Format(nameof(values));

        // Act
        Action act = () => subject.Prepend(values!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(values), expected);
    }

    [Test]
    public async Task GivenNullOptionsWithSnippetsThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = Snippet.From(Alpha);
        Snippet.Options? options = default;

        // Act
        Action act = () => subject.Prepend(options!, Snippet.Empty);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), CombineOptionsRequired);
    }

    [Test]
    public async Task GivenSnippetsContainingNullThenExistingItemExceptionIsThrown()
    {
        // Arrange
        Snippet subject = Snippet.Blank;
        Snippet[] values = [Snippet.Empty, null!];

        // Act
        Action act = () => subject.Prepend(values);

        // Assert
        await GuardAssert.Throws<ExistingItemException>(act, nameof(values), CombineSnippetsRequired);
    }
}