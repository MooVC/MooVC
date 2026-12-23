namespace MooVC.Syntax.CSharp.EventTests;

using static MooVC.Syntax.CSharp.Event_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenDefaultBehavioursThenSignatureIsTerminated()
    {
        // Arrange
        Event subject = EventTestsData.Create();

        // Act
        string representation = subject.ToSnippet(Event.Options.Default);

        // Assert
        _ = await Assert.That(representation).IsEqualTo("public event Handler Occurred;");
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Event subject = EventTestsData.Create();
        Event.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Event)));
    }
}