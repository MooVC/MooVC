namespace MooVC.Syntax.SnippetTests;

using System.Collections.Immutable;
using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.Snippet_Resources;

public sealed class WhenFromIsCalled
{
    private const string CarriageReturn = "\r";
    private const string CarriageReturnLineFeed = "\r\n";
    private const string First = "alpha";
    private const string LineFeed = "\n";
    private const string Second = "beta";
    private const string Third = "gamma";

    [Test]
    public async Task GivenEmptyThenReturnsEmpty()
    {
        // Arrange & Act
        var result = Snippet.From(string.Empty);

        // Assert
        _ = await Assert.That(result).IsEqualTo(Snippet.Empty);
        _ = await Assert.That(result.IsEmpty).IsTrue();
    }

    [Test]
    public async Task GivenMixedLineEndingsThenConsecutiveAndTrailingEmptyLinesArePreserved()
    {
        // Arrange
        const string value = First + CarriageReturnLineFeed + CarriageReturn + Second + LineFeed + Third + CarriageReturnLineFeed + CarriageReturn;
        string[] lines = [First, string.Empty, Second, Third, string.Empty, string.Empty];
        string expected = string.Join(Environment.NewLine, lines);

        // Act
        var result = Snippet.From(Snippet.Options.Default, value);

        // Assert
        _ = await Assert.That(result.Lines).IsEqualTo(lines.Length);
        _ = await Assert.That(result.ToString()).IsEqualTo(expected);
    }

    [Test]
    [Arguments(CarriageReturn)]
    [Arguments(CarriageReturnLineFeed)]
    [Arguments(LineFeed)]
    public async Task GivenOnlyNewLineThenReturnsBlank(string lineEnding)
    {
        // Arrange & Act
        var result = Snippet.From(lineEnding);

        // Assert
        _ = await Assert.That(result).IsEqualTo(Snippet.Blank);
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        string[] values = [First];
        Snippet.Options? options = default;
        string expected = FromOptionsRequired.Format(nameof(Snippet.Options), nameof(values));

        // Act
        Action act = () => Snippet.From(options!, values);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), expected);
    }

    [Test]
    public async Task GivenNullValueThenThrows()
    {
        // Arrange
        string[]? values = default;
        string expected = FromValueRequired.Format(nameof(values));

        // Act
        Action act = () => Snippet.From(values!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(values), expected);
    }

    [Test]
    [Arguments(CarriageReturn)]
    [Arguments(CarriageReturnLineFeed)]
    [Arguments(LineFeed)]
    public async Task GivenTextThenCreatesSnippetFromLines(string lineEnding)
    {
        // Arrange
        string value = string.Join(lineEnding, First, Second);

        // Act
        var result = Snippet.From(value);
        ImmutableArray<string> converted = result;

        // Assert
        _ = await Assert.That(converted).IsEquivalentTo([First, Second]);
    }

    [Test]
    public async Task GivenMultipleLinesContainingNullThenExistingItemExceptionIsThrown()
    {
        // Arrange
        string[] values = [First, null!];

        // Act
        Action act = () => Snippet.From(values);

        // Assert
        await GuardAssert.Throws<ExistingItemException>(act, nameof(values), SnippetLinesRequired);
    }
}