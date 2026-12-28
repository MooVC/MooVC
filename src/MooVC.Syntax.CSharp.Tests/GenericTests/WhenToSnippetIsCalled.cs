namespace MooVC.Syntax.CSharp.GenericTests;

using static MooVC.Syntax.CSharp.Generic_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenMultipleConstraintsThenOneWhereClauseIsRendered()
    {
        // Arrange
        Generic subject = Generic.Undefined.Named("T").WithConstraints(
            Constraint.Unspecified.WithNature(Natures.Class),
            Constraint.Unspecified.WithNew(New.Required));

        // Act
        string representation = subject.ToSnippet(Qualification.Options.Default);

        // Assert
        _ = await Assert.That(representation).IsEqualTo("where T : class, new()");
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Generic subject = Generic.Undefined;
        Qualification.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Generic)));
    }
}