namespace MooVC.Composition.CollectionFactoryTests;

using static MooVC.Composition.CollectionFactory_Resources;
using TestOptions = MooVC.Composition.CollectionFactoryTests.WhenCreateIsCalled.TestOptions;

public sealed class WhenConstructorIsCalled
{
    [Test]
    public async Task GivenNullStrategiesThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        IEnumerable<ICollectionStrategy<object, TestOptions, int>> strategies = null!;

        // Act
        Action act = () => _ = new CollectionFactory<object, TestOptions, int>(strategies);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(strategies), StrategiesRequired);
    }

    [Test]
    public async Task GivenNoStrategiesThenAnInstanceIsCreated()
    {
        // Act
        var factory = new CollectionFactory<object, TestOptions, int>([]);

        // Assert
        _ = await Assert.That(factory).IsNotNull();
    }
}