namespace MooVC.Syntax.CSharp.QualificationTests;

using static MooVC.Syntax.CSharp.Qualification_Resources;

public sealed class WhenToSnippetIsCalled
{
    private const string TypeName = "CustomerAttribute";

    [Test]
    public async Task GivenAQualifiedTypeWithMinimumFormatThenOnlyTheQualifierIsRemoved()
    {
        // Arrange
        Qualification subject = $"Example.{TypeName}";
        Qualification.Options options = Qualification.Options.Default.WithFormat(Qualification.Options.Formats.Minimum);

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo(TypeName);
    }

    [Test]
    public async Task GivenAnUnqualifiedTypeThenTheAttributeSuffixIsPreserved()
    {
        // Arrange
        Qualification subject = TypeName;
        Qualification.Options options = Qualification.Options.Default.WithFormat(Qualification.Options.Formats.Full);

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo(TypeName);
    }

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