namespace MooVC.Serialization.SynchronousSerializerTests;

using System.IO;

public sealed class WhenPerformDeserializeIsCalled
{
    [Test]
    public async Task GivenACancelledTokenThenSynchronousWorkDoesNotStart()
    {
        // Arrange
        Func<object, object> callback = Substitute.For<Func<object, object>>();
        var serializer = new TestableSynchronousSerializer(onDeserialize: callback);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => serializer.InvokePerformDeserialize<string>(Stream.Null, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = callback.DidNotReceive().Invoke(Arg.Any<object>());
    }
}