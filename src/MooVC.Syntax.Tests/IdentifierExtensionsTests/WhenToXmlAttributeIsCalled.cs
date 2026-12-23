namespace MooVC.Syntax.IdentifierExtensionsTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.IdentifierExtensions_Resources;

public sealed class WhenToXmlAttributeIsCalled
{
    [Test]
    public async Task GivenNullValueThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Identifier? value = default;

        // Act
        Action act = () => value!.ToXmlAttribute(nameof(value));

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(value), XmlIdentifierRequired);
    }

    [Test]
    public async Task GivenNullNameThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Identifier value = Identifier.Unnamed;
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
        Identifier value = Identifier.Unnamed;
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
        Identifier value = Identifier.Unnamed;
        const string name = " ";

        // Act
        Action act = () => value.ToXmlAttribute(name);

        // Assert
        await GuardAssert.Throws<WhiteSpaceStringException>(act, nameof(name), XmlAttributeNameRequired);
    }
}