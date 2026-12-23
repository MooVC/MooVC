namespace MooVC.Syntax.NameExtensionsTests;

using static MooVC.Syntax.NameExtensions_Resources;

public sealed class WhenToXmlElementNameIsCalled
{
    [Test]
    public async Task GivenNullValueThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Name? value = default;

        // Act
        Action act = () => value!.ToXmlElementName();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(value), XmlElementNameRequired);
    }

    [Test]
    public async Task GivenUnnamedValueThenNotSupportedExceptionIsThrown()
    {
        // Arrange
        Name value = Name.Unnamed;

        // Act
        Action act = () => value.ToXmlElementName();

        // Assert
        NotSupportedException exception = await Assert.That(act).ThrowsExactly<NotSupportedException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(XmlElementNameUnnamed);
    }
}