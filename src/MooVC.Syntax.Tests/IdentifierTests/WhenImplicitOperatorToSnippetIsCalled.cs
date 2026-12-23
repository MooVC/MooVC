namespace MooVC.Syntax.IdentifierTests;

using static MooVC.Syntax.Validation.ObjectExtensions_Resources;

public sealed class WhenImplicitOperatorToSnippetIsCalled
{
    private const string IdentifierName = "Identifier";

    [Test]
    public async Task GivenIdentifierThenSnippetMatchesStringRepresentation()
    {
        // Arrange
        var subject = new Identifier(IdentifierName);

        // Act
        Snippet result = subject;

        // Assert
        _ = await Assert.That(result).IsEqualTo(Snippet.From(subject.ToString()));
    }

    [Test]
    public async Task GivenNullSubjectThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Identifier? from = default;
        string expected = ConversionSourceRequired.Format(typeof(Identifier), typeof(Snippet));

        // Act
        Action act = () => _ = (Snippet)from!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(from), expected);
    }
}