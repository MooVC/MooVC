namespace MooVC.Syntax.CSharp.QualificationTests;

using static MooVC.Syntax.CSharp.Qualification_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Qualification subject = Qualification.Unnamed;
        Qualification.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToStringOptionsRequired.Format(typeof(Qualification)));
    }
}