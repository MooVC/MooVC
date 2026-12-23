namespace MooVC.Syntax.Project.PropertyGroupExtensionsTests;

using static MooVC.Syntax.Project.PropertyGroupExtensions_Resources;

public sealed class WhenWithPropertyIsCalled
{
    [Test]
    public async Task GivenNullValueThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = new PropertyGroup();
        Snippet? value = default;

        // Act
        Action act = () => subject.WithProperty(Name.Unnamed, value!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(value), PropertyValueRequired);
    }

    [Test]
    public async Task GivenNullGroupThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        PropertyGroup? group = default;

        // Act
        Action act = () => group!.WithProperty(Name.Unnamed, Snippet.Empty);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(group), PropertyGroupRequired);
    }

    [Test]
    public async Task GivenNullNameThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = new PropertyGroup();
        Name? name = default;

        // Act
        Action act = () => subject.WithProperty(name!, Snippet.Empty);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(name), PropertyNameRequired);
    }
}