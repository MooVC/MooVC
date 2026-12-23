namespace MooVC.Syntax.CSharp.DeclarationTests;

using static MooVC.Syntax.CSharp.Declaration_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Declaration subject = DeclarationTestsData.Create();
        Snippet.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Declaration)));
    }
}