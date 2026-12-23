namespace MooVC.Serialization.ClonerTests;

using static MooVC.Serialization.Cloner_Resources;

public sealed class WhenClonerIsConstructed
{
    [Test]
    public async Task GivenASerializerThenAnInstanceIsReturned()
    {
        // Arrange
        ISerializer serializer = Substitute.For<ISerializer>();

        // Act
        var cloner = new Cloner(serializer);

        // Assert
        _ = await Assert.That(cloner).IsNotNull();
    }

    [Test]
    public async Task GivenNoSerializerThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        ISerializer? serializer = default;

        // Act
        Action act = () => _ = new Cloner(serializer!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(serializer), SerializerRequired);
    }
}