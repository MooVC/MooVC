namespace MooVC.Syntax.Project.TargetTaskOptionsExtensionsTests;

using static MooVC.Syntax.Project.TargetTaskOptionsExtensions_Resources;

public sealed class WhenToXmlAttributeIsCalled
{
    [Test]
    public async Task GivenNullValueThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        TargetTask.Options? value = default;

        // Act
        Action act = () => value!.ToXmlAttribute();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(value), XmlTaskOptionsRequired);
    }
}