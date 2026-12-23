namespace MooVC.Syntax.QualifierExtensionsTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.QualifierExtensions_Resources;

public sealed class WhenToXmlAttributeIsCalled
{
    [Test]
    public async Task GivenNullValueThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Qualifier? value = default;

        // Act
        Action act = () => value!.ToXmlAttribute(nameof(value));

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(value), XmlQualifierRequired);
    }

    [Test]
    public async Task GivenNullNameThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Qualifier value = Qualifier.Unqualified;
        string? name = default;

        // Act
        Action act = () => value.ToXmlAttribute(name!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(name), XmlAttributeNameRequired);
    }

    [Test]
    public async Task GivenEmptyNameThenEmptyStringExceptionIsThrown()
    {
        // Arrange
        Qualifier value = Qualifier.Unqualified;
        string name = string.Empty;

        // Act
        Action act = () => value.ToXmlAttribute(name);

        // Assert
        await GuardAssert.Throws<EmptyStringException>(act, nameof(name), XmlAttributeNameRequired);
    }

    [Test]
    public async Task GivenWhitespaceNameThenWhiteSpaceStringExceptionIsThrown()
    {
        // Arrange
        Qualifier value = Qualifier.Unqualified;
        const string name = " ";

        // Act
        Action act = () => value.ToXmlAttribute(name);

        // Assert
        await GuardAssert.Throws<WhiteSpaceStringException>(act, nameof(name), XmlAttributeNameRequired);
    }
}