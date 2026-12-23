namespace MooVC.Syntax.SnippetTests;

using static MooVC.Syntax.Validation.ObjectExtensions_Resources;

public sealed class WhenImplicitOperatorToStringIsCalled
{
    [Test]
    public async Task GivenNullSnippetThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Snippet? from = default;
        string expected = ConversionSourceRequired.Format(typeof(Snippet), typeof(string));

        // Act
        Action act = () => _ = (string)from!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(from), expected);
    }

    [Test]
    public async Task GivenSnippetThenReturnsStringRepresentation()
    {
        // Arrange
        var subject = Snippet.From("value");

        // Act
        string result = subject;

        // Assert
        _ = await Assert.That(result).IsEqualTo(subject.ToString());
    }
}