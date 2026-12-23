namespace MooVC.Syntax.CSharp.DefinitionTests;

using static MooVC.Syntax.CSharp.Definition_Resources;

public sealed partial class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Definition subject = Definition.Undefined;
        Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToStringOptionsRequired.Format(nameof(Definition)));
    }
}