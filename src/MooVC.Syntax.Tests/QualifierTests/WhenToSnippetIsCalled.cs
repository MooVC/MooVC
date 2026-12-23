namespace MooVC.Syntax.QualifierTests;

using static MooVC.Syntax.Qualifier_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Qualifier subject = Qualifier.Unqualified;
        Snippet.Options? options = default;
        string expected = ToSnippetOptionsRequired.Format(typeof(Qualifier));

        // Act
        Action act = () => subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), expected);
    }
}