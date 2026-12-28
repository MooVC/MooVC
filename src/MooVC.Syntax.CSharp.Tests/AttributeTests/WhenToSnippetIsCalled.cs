namespace MooVC.Syntax.CSharp.AttributeTests;

using static MooVC.Syntax.CSharp.Attribute_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenAGenericAttributeThenOnlyTheAttributeNameIsShortened()
    {
        // Arrange
        Symbol name = Symbol.Undefined.Named("MarkerAttribute").WithArguments(Symbol.Undefined.Named("CustomerAttribute"));
        Attribute subject = name;

        // Act
        string result = subject.ToSnippet(Attribute.Options.Separate);

        // Assert
        _ = await Assert.That(result).IsEqualTo("Marker<CustomerAttribute>");
    }

    [Test]
    public async Task GivenAnAttributeWithGlobalFormatThenTheQualifiedNameIsPreserved()
    {
        // Arrange
        Attribute subject = typeof(ObsoleteAttribute);
        Attribute.Options options = Attribute.Options.Separate
            .WithQualifications(qualifications => qualifications.WithFormat(Qualification.Options.Formats.Global));

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo("global::System.ObsoleteAttribute");
    }

    [Test]
    public async Task GivenAnAttributeWithMinimumFormatThenItsSuffixIsOmitted()
    {
        // Arrange
        Attribute subject = typeof(ObsoleteAttribute);

        // Act
        string result = subject.ToSnippet(Attribute.Options.Separate);

        // Assert
        _ = await Assert.That(result).IsEqualTo("Obsolete");
    }

    [Test]
    public async Task GivenAttributeAsTheEntireNameThenTheNameIsPreserved()
    {
        // Arrange
        Attribute subject = AttributeTestsData.Create(nameof(Attribute));

        // Act
        string result = subject.ToSnippet(Attribute.Options.Separate);

        // Assert
        _ = await Assert.That(result).IsEqualTo(nameof(Attribute));
    }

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