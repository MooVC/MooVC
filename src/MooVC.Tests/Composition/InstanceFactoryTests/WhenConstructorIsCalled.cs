namespace MooVC.Composition.InstanceFactoryTests;

using static MooVC.Composition.InstanceFactory_Resources;

public sealed class WhenConstructorIsCalled
{
    [Test]
    public async Task GivenNullStrategiesThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        IEnumerable<IInstanceStrategy<object, int>> strategies = null!;

        // Act
        Action act = () => _ = new InstanceFactory<object, int>(strategies);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(strategies), StrategiesRequired);
    }

    [Test]
    public async Task GivenNoStrategiesThenAnInstanceIsCreated()
    {
        // Act
        var factory = new InstanceFactory<object, int>([]);

        // Assert
        _ = await Assert.That(factory).IsNotNull();
    }
}