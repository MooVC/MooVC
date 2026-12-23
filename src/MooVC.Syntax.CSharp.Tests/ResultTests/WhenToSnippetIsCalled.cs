namespace MooVC.Syntax.CSharp.ResultTests;

using static MooVC.Syntax.CSharp.Result_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Result subject = Result.Task;
        Qualification.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Result)));
    }
}