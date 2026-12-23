namespace MooVC.Syntax.CSharp.IndexerTests.MethodsTests;

using static MooVC.Syntax.CSharp.Indexer_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        var subject = new Indexer.Methods
        {
            Get = Snippet.From("get => value"),
        };

        Snippet.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            MethodsToStringOptionsRequired.Format(nameof(Indexer.Methods)));
    }

    [Test]
    public async Task GivenNullScopeThenThrows()
    {
        // Arrange
        var subject = new Indexer.Methods();
        Scopes? scope = default;

        // Act
        Action act = () => _ = subject.ToSnippet(Snippet.Options.Default, scope!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(scope), AccessorScopeRequired);
    }
}