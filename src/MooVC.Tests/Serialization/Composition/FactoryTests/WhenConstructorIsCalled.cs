namespace MooVC.Serialization.Composition.FactoryTests;

using static MooVC.Serialization.Composition.Factory_Resources;

public sealed class WhenConstructorIsCalled
{
    [Test]
    public async Task GivenNoCompressorsThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange & Act
        Action act = () => _ = new TestFactory(null!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, "compressors", CompressorsRequired);
    }

    [Test]
    public async Task GivenNoCompressorStrategiesThenAFactoryIsCreated()
    {
        // Arrange & Act
        var factory = new TestFactory([]);

        // Assert
        _ = await Assert.That(factory.CreationCount).IsEqualTo(0);
    }
}