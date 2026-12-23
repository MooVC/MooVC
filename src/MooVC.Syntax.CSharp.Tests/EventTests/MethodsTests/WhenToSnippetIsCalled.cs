namespace MooVC.Syntax.CSharp.EventTests.MethodsTests;

using static MooVC.Syntax.CSharp.Event_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        var subject = new Event.Methods
        {
            Add = Snippet.From("add => value"),
        };

        Snippet.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            MethodsToSnippetOptionsRequired.Format(nameof(Snippet.Options), nameof(Snippet), nameof(Event.Methods)));
    }

    [Test]
    public async Task GivenRemoveBodyThenAddStubIsPrepended()
    {
        // Arrange
        var subject = new Event.Methods
        {
            Remove = Snippet.From("value;"),
        };

        // Act
        string representation = subject
            .ToSnippet(Snippet.Options.Default
                .WithBlock(blocks => blocks
                    .WithInline(Snippet.Options.Blocks.Styles.Lambda)));

        // Assert
        const string expected = """
            add;
            remove => value;
            """;

        _ = await Assert.That(representation).IsEqualTo(expected);
    }
}