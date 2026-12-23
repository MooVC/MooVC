namespace MooVC.Serialization.SerializerTests;

using System.IO;
using static MooVC.Serialization.Serializer_Resources;

public sealed class WhenSerializerIsConstructed
{
    [Test]
    [Arguments(-1)]
    [Arguments(0)]
    public async Task GivenANonPositiveBufferSizeThenAnArgumentExceptionIsThrown(int bufferSize)
    {
        // Act
        Action act = () => _ = new TestSerializer(bufferSize);

        // Assert
        await GuardAssert.Throws<ArgumentException>(act, nameof(bufferSize), BufferSizeRequired);
    }

    private sealed class TestSerializer(int bufferSize)
        : Serializer(bufferSize)
    {
        protected override Task<T> PerformDeserialize<T>(Stream source, CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }

        protected override Task PerformSerialize<T>(T instance, Stream target, CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }
    }
}