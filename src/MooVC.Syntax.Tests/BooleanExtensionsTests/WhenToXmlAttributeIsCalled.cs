namespace MooVC.Syntax.BooleanExtensionsTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.BooleanExtensions_Resources;

public sealed class WhenToXmlAttributeIsCalled
{
    [Test]
    public async Task GivenNullNameThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        const bool value = true;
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
        const bool value = true;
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
        const bool value = true;
        const string name = " ";

        // Act
        Action act = () => value.ToXmlAttribute(name);

        // Assert
        await GuardAssert.Throws<WhiteSpaceStringException>(act, nameof(name), XmlAttributeNameRequired);
    }
}