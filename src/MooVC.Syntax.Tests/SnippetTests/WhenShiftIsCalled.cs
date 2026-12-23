namespace MooVC.Syntax.SnippetTests;

using System.Collections.Immutable;
using static MooVC.Syntax.Snippet_Resources;

public sealed class WhenShiftIsCalled
{
    private static readonly ImmutableArray<string> _lines = ["if (condition)", "return true;"];

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        var subject = new Snippet(_lines);
        Snippet.Options? options = default;

        // Act
        Action act = () => subject.Shift(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), ShiftOptionsRequired);
    }

    [Test]
    public async Task GivenOptionsThenLinesAreShifted()
    {
        // Arrange
        const string expected = """
            	if (condition)
            	return true;
            """;

        const string whitespace = "\t";
        var subject = new Snippet(_lines);

        Snippet.Options options = new Snippet.Options()
            .WithWhitespace(whitespace);

        // Act
        Snippet result = subject.Shift(options);

        // Assert
        string text = result.ToString();
        _ = await Assert.That(text).IsEqualTo(expected);
    }
}