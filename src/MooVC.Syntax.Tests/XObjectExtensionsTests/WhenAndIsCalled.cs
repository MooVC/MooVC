namespace MooVC.Syntax.XObjectExtensionsTests;

using System.Xml.Linq;
using static MooVC.Syntax.XObjectExtensions_Resources;

public sealed class WhenAndIsCalled
{
    [Test]
    public async Task GivenTwoTypedSequencesThenReturnsCombinedObjects()
    {
        // Arrange
        XElement[] first = [new XElement("First")];
        XComment[] second = [new XComment("Second")];

        // Act
        string[] result = [.. first.And(second).Select(item => item.ToString()!)];

        // Assert
        _ = await Assert.That(result).IsEquivalentTo(["<First />", "<!--Second-->"]);
    }

    [Test]
    public async Task GivenXObjectSequenceAndSingleObjectThenReturnsCombinedObjects()
    {
        // Arrange
        XObject[] first = [new XElement("First")];
        var second = new XComment("Second");

        // Act
        string[] result = [.. first.And(second).Select(item => item.ToString()!)];

        // Assert
        _ = await Assert.That(result).IsEquivalentTo(["<First />", "<!--Second-->"]);
    }

    [Test]
    public async Task GivenXObjectSequenceAndTypedSequenceThenReturnsCombinedObjects()
    {
        // Arrange
        XObject[] first = [new XElement("First")];
        XComment[] second = [new XComment("Second")];

        // Act
        string[] result = [.. first.And(second).Select(item => item.ToString()!)];

        // Assert
        _ = await Assert.That(result).IsEquivalentTo(["<First />", "<!--Second-->"]);
    }

    [Test]
    public async Task GivenNullFirstSequenceThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        XElement[]? first = default;
        XComment[] second = [];

        // Act
        Action act = () => first!.And(second);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(first), XmlFirstRequired);
    }

    [Test]
    public async Task GivenNullSecondSequenceThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        XObject[] first = [];
        XElement[]? second = default;

        // Act
        Action act = () => first.And(second!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(second), XmlSecondRequired);
    }

    [Test]
    public async Task GivenNullFirstSequenceAndSingleObjectThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        XObject[]? first = default;
        var second = new XComment(nameof(XComment));

        // Act
        Action act = () => first!.And(second);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(first), XmlFirstRequired);
    }

    [Test]
    public async Task GivenNullSecondObjectThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        XObject[] first = [];
        XComment? second = default;

        // Act
        Action act = () => first.And(second!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(second), XmlSecondRequired);
    }
}