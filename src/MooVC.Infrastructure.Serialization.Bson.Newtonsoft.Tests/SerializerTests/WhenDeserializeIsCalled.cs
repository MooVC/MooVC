namespace MooVC.Infrastructure.Serialization.Bson.Newtonsoft.SerializerTests;

using System.Globalization;
using global::Newtonsoft.Json;
using static MooVC.Infrastructure.Serialization.Bson.Newtonsoft.Serializer_Resources;

public sealed class WhenDeserializeIsCalled
{
    [Test]
    public async Task GivenAnEmptyBsonPayloadThenAJsonSerializationExceptionIsThrown()
    {
        // Arrange
        var serializer = new Serializer();
        byte[] data = [];
        string expected = string.Format(CultureInfo.InvariantCulture, SerializerDeserializeFailure, typeof(SerializableClass));

        // Act
        Func<Task> act = () => serializer.Deserialize<SerializableClass>(data, CancellationToken.None);

        // Assert
        JsonSerializationException exception = await Assert.That(act).ThrowsExactly<JsonSerializationException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(expected);
    }
}