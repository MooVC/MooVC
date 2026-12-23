namespace MooVC.Serialization.Json.SerializerTests.FactoryTests;

using static MooVC.Serialization.Composition.Factory_Resources;
using Serializer = MooVC.Serialization.Json.Serializer;

public sealed class WhenFactoryIsConstructed
{
    [Test]
    public async Task GivenNullCompressorsThenAnArgumentNullExceptionIsThrown()
    {
        // Act
        Action act = () => _ = new Serializer.Factory(null!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, "compressors", CompressorsRequired);
    }
}