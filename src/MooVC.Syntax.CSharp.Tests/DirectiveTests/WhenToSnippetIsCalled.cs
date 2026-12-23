namespace MooVC.Syntax.CSharp.DirectiveTests;

using static MooVC.Syntax.CSharp.Directive_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        var subject = new Directive
        {
            Qualifier = new(["MooVC", "Syntax"]),
        };

        Snippet.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Directive)));
    }
}