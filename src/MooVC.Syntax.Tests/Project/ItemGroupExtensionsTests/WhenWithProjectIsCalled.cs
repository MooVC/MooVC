namespace MooVC.Syntax.Project.ItemGroupExtensionsTests;

using static MooVC.Syntax.Project.ItemGroupExtensions_Resources;

public sealed class WhenWithProjectIsCalled
{
    [Test]
    public async Task GivenNullPathThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = new ItemGroup();
        Snippet? path = default;

        // Act
        Action act = () => subject.WithProject(path!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(path), ReferencePathRequired);
    }

    [Test]
    public async Task GivenNullGroupThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        ItemGroup? group = default;

        // Act
        Action act = () => group!.WithProject(Snippet.Empty);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(group), ReferenceGroupRequired);
    }
}