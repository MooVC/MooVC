namespace MooVC.Syntax.QualifierTests;

using System.Collections.Immutable;
using static MooVC.Syntax.Validation.ObjectExtensions_Resources;

public sealed class WhenImplicitOperatorToSnippetIsCalled
{
    private const string First = "System";
    private const string Second = "Collections";

    [Test]
    public async Task GivenNullSubjectThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Qualifier? from = default;
        string expected = ConversionSourceRequired.Format(typeof(Qualifier), typeof(Snippet));

        // Act
        Action act = () => _ = (Snippet)from!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(from), expected);
    }

    [Test]
    public async Task GivenQualifierThenSnippetMatchesStringRepresentation()
    {
        // Arrange
        Qualifier subject = ImmutableArray.Create(
            new Name(First),
            new Name(Second));

        // Act
        Snippet result = subject;

        // Assert
        _ = await Assert.That(result).IsEqualTo(Snippet.From(subject.ToString()));
    }
}