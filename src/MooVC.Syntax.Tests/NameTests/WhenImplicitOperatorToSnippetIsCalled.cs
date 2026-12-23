namespace MooVC.Syntax.NameTests;

using static MooVC.Syntax.Validation.ObjectExtensions_Resources;

public sealed class WhenImplicitOperatorToSnippetIsCalled
{
    private const string Value = "Segment";

    [Test]
    public async Task GivenNullSubjectThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Name? from = default;
        string expected = ConversionSourceRequired.Format(typeof(Name), typeof(Snippet));

        // Act
        Action act = () => _ = (Snippet)from!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(from), expected);
    }

    [Test]
    public async Task GivenSegmentThenSnippetMatchesStringRepresentation()
    {
        // Arrange
        Name subject = Value;

        // Act
        Snippet result = subject;

        // Assert
        _ = await Assert.That(result).IsEqualTo(Snippet.From(subject.ToString()));
    }
}