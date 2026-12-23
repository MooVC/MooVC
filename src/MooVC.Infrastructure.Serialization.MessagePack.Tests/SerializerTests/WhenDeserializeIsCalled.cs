namespace MooVC.Infrastructure.Serialization.MessagePack.SerializerTests;

using System.Globalization;
using global::MessagePack;
using static MooVC.Infrastructure.Serialization.MessagePack.Serializer_Resources;

public sealed class WhenDeserializeIsCalled
{
    [Test]
    public async Task GivenANilValueThenAMessagePackSerializationExceptionIsThrown()
    {
        // Arrange
        var serializer = new Serializer();
        byte[] data = [MessagePackCode.Nil];
        string expected = string.Format(CultureInfo.InvariantCulture, SerializerPerformDeserializeAsyncFailure, typeof(SerializableClass));

        // Act
        Func<Task> act = () => serializer.Deserialize<SerializableClass>(data, CancellationToken.None);

        // Assert
        MessagePackSerializationException exception = await Assert.That(act).ThrowsExactly<MessagePackSerializationException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(expected);
    }
}