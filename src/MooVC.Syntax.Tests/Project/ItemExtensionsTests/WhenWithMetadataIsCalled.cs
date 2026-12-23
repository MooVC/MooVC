namespace MooVC.Syntax.Project.ItemExtensionsTests;

using static MooVC.Syntax.Project.ItemExtensions_Resources;

public sealed class WhenWithMetadataIsCalled
{
    [Test]
    public async Task GivenNullNameThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = new Item();
        Name? name = default;

        // Act
        Action act = () => subject.WithMetadata(name!, Snippet.Empty);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(name), MetadataNameRequired);
    }

    [Test]
    public async Task GivenNullItemThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Item? item = default;

        // Act
        Action act = () => item!.WithMetadata(Name.Unnamed, Snippet.Empty);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(item), MetadataItemRequired);
    }

    [Test]
    public async Task GivenNullValueThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var subject = new Item();
        Snippet? value = default;

        // Act
        Action act = () => subject.WithMetadata(Name.Unnamed, value!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(value), MetadataValueRequired);
    }
}