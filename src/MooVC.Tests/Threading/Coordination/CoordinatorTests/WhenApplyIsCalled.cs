namespace MooVC.Threading.Coordination.CoordinatorTests;

using MooVC.Threading.Coordination;
using static MooVC.Threading.Coordination.Coordinator_Resources;

public sealed class WhenApplyIsCalled
    : IDisposable
{
    private readonly ICoordinator<string> _coordinator;

    public WhenApplyIsCalled()
    {
        _coordinator = new Coordinator<string>();
    }

    public void Dispose()
    {
        _coordinator.Dispose();
    }

    [Test]
    public async Task GivenACancelledTokenThenCancellationPrecedesKeyLookup()
    {
        // Arrange
        ITestCoordinatable subject = Substitute.For<ITestCoordinatable>();
        _ = subject.GetKey().Returns(nameof(ITestCoordinatable));
        using var coordinator = new Coordinator<ITestCoordinatable>();
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => coordinator.Apply(subject, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = subject.DidNotReceive().GetKey();

        using IContext<ITestCoordinatable> context = await coordinator.Apply(subject, CancellationToken.None, TimeSpan.Zero);
        _ = await Assert.That(context.Subject).IsSameReferenceAs(subject);
        _ = subject.Received(1).GetKey();
    }

    [Test]
    [Arguments(-2L)]
    [Arguments((long)int.MaxValue + 1)]
    public async Task GivenAnInvalidTimeoutThenAnArgumentOutOfRangeExceptionIsThrown(long milliseconds)
    {
        // Arrange
        TimeSpan timeout = TimeSpan.FromMilliseconds(milliseconds);

        // Act
        Func<Task> act = () => _coordinator.Apply(string.Empty, CancellationToken.None, timeout);

        // Assert
        await GuardAssert.Throws<ArgumentOutOfRangeException>(act, nameof(timeout), CoordinationTimeoutInvalid);
    }

    [Test]
    public async Task GivenACoordinatableContextThenItsKeyIsUsedForCoordination()
    {
        // Arrange
        string expected = Guid.NewGuid().ToString();
        ITestCoordinatable context = Substitute.For<ITestCoordinatable>();
        var subject = new Coordinator<ITestCoordinatable>();

        _ = context.GetKey().Returns(expected);

        // Act
        IContext<ITestCoordinatable> coordination = await subject
            .Apply(context, CancellationToken.None);

        // Assert
        using (coordination)
        {
            _ = context.Received(1).GetKey();
        }
    }

    [Test]
    public async Task GivenADisposedCoordinatorThenAnObjectDisposedExceptionIsThrown()
    {
        // Arrange
        _coordinator.Dispose();
        string? expectedObjectName = typeof(Coordinator<string>).FullName;
        string expectedMessage = new ObjectDisposedException(expectedObjectName, CoordinationDisposed).Message;

        // Act
        Func<Task> act = async () => await _coordinator.Apply("N/A", CancellationToken.None);

        // Assert
        ObjectDisposedException exception = await Assert.That(act).ThrowsExactly<ObjectDisposedException>().And.IsNotNull();
        _ = await Assert.That(exception.ObjectName).IsEqualTo(expectedObjectName);
        _ = await Assert.That(exception.Message).IsEqualTo(expectedMessage);
    }

    [Test]
    public async Task GivenAnEmptyContextThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        string? subject = default;

        // Act
        Func<Task> act = async () => await _coordinator.Apply(subject!, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(subject), ApplyAsyncContextRequired);
    }

    [Test]
    public async Task GivenANonCoordinatableContextThenItsStringIsUsedForCoordination()
    {
        // Arrange
        object context = Substitute.For<object>();
        var subject = new Coordinator<object>();

        // Act
        IContext<object> coordination = await subject
            .Apply(context, CancellationToken.None);

        using (coordination)
        {
            _ = context.Received(1).GetHashCode();
        }
    }

    [Test]
    public async Task GivenATimedOutRequestThenATimeoutExceptionIsThrown()
    {
        // Arrange
        const string Subject = "Test";
        using IContext<string> context = await _coordinator.Apply(Subject, CancellationToken.None);

        // Act
        Func<Task> act = () => _coordinator.Apply(Subject, CancellationToken.None, TimeSpan.Zero);

        // Assert
        TimeoutException exception = await Assert.That(act).ThrowsExactly<TimeoutException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(ApplyAsyncTimeout.Format(Subject));
    }

    [Test]
    public async Task GivenMultipleThreadsNoConcurrencyExceptionsAreThrown()
    {
        // Arrange
        const int ExpectedCount = 5;
        int counter = 0;
        string subject = "Test";

        Task[] tasks = CreateTasks(
            async () =>
            {
                IContext<string> coordination = await _coordinator
                    .Apply(subject, CancellationToken.None);

                using (coordination)
                {
                    counter++;
                }
            },
            ExpectedCount);

        // Act
        await Task.WhenAll(tasks);

        // Assert
        _ = await Assert.That(counter).IsEqualTo(ExpectedCount);
    }

    private static Task[] CreateTasks(Func<Task> operation, int total)
    {
        var tasks = new List<Task>();

        for (int index = 0; index < total; index++)
        {
            tasks.Add(operation());
        }

        return [.. tasks];
    }
}