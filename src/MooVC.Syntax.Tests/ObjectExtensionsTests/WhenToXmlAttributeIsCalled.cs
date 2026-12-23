namespace MooVC.Syntax.ObjectExtensionsTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.ObjectExtensions_Resources;

public sealed class WhenToXmlAttributeIsCalled
{
    [Test]
    public async Task GivenNullNameThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var value = new object();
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
        var value = new object();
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
        var value = new object();
        const string name = " ";

        // Act
        Action act = () => value.ToXmlAttribute(name);

        // Assert
        await GuardAssert.Throws<WhiteSpaceStringException>(act, nameof(name), XmlAttributeNameRequired);
    }
}