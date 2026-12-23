namespace MooVC.Syntax.CSharp.AttributeTests;

using static MooVC.Syntax.CSharp.Attribute_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Attribute subject = Attribute.Unspecified;
        Attribute.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Attribute)));
    }
}