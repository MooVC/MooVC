namespace MooVC.Infrastructure.Serialization.Json.Newtonsoft.SerializerTests;

using System.Globalization;
using global::Newtonsoft.Json;
using static MooVC.Infrastructure.Serialization.Json.Newtonsoft.Serializer_Resources;

public sealed class WhenDeserializeIsCalled
{
    [Test]
    public async Task GivenAJsonNullLiteralThenAJsonSerializationExceptionIsThrown()
    {
        // Arrange
        var serializer = new Serializer();
        byte[] data = "null"u8.ToArray();
        string expected = string.Format(CultureInfo.InvariantCulture, SerializerDeserializeFailure, typeof(SerializableClass));

        // Act
        Func<Task> act = () => serializer.Deserialize<SerializableClass>(data, CancellationToken.None);

        // Assert
        JsonSerializationException exception = await Assert.That(act).ThrowsExactly<JsonSerializationException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(expected);
    }
}