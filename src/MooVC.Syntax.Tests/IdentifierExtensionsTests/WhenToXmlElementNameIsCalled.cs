namespace MooVC.Syntax.IdentifierExtensionsTests;

using static MooVC.Syntax.IdentifierExtensions_Resources;

public sealed class WhenToXmlElementNameIsCalled
{
    [Test]
    public async Task GivenNullValueThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Identifier? value = default;

        // Act
        Action act = () => value!.ToXmlElementName();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(value), XmlIdentifierRequired);
    }

    [Test]
    public async Task GivenUnnamedValueThenNotSupportedExceptionIsThrown()
    {
        // Arrange
        Identifier value = Identifier.Unnamed;

        // Act
        Action act = () => value.ToXmlElementName();

        // Assert
        NotSupportedException exception = await Assert.That(act).ThrowsExactly<NotSupportedException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(XmlElementNameUnnamed);
    }
}