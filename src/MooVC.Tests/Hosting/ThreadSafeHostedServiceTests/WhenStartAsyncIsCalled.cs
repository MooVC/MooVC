namespace MooVC.Hosting.ThreadSafeHostedServiceTests;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using static MooVC.Hosting.ThreadSafeHostedService_Resources;

public sealed class WhenStartAsyncIsCalled
{
    private readonly ThreadSafeHostedService _host;
    private readonly IHostedService _service;

    public WhenStartAsyncIsCalled()
    {
        _service = Substitute.For<IHostedService>();
        _host = new ThreadSafeHostedService(Substitute.For<ILogger<ThreadSafeHostedService>>(), [_service]);
    }

    [Test]
    public async Task GivenANullServiceThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        IHostedService[] services = [null!];
        var host = new ThreadSafeHostedService(Substitute.For<ILogger<ThreadSafeHostedService>>(), services);

        // Act
        Func<Task> act = () => host.StartAsync(CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(services), HostServiceRequired);
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GivenACancelledRequestThenTheServiceStateIsPreserved(bool isStarted)
    {
        // Arrange
        if (isStarted)
        {
            await _host.StartAsync(CancellationToken.None);
        }

        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => _host.StartAsync(cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        await _service.Received(isStarted ? 1 : 0).StartAsync(Arg.Any<CancellationToken>());
        await _service.DidNotReceive().StopAsync(Arg.Any<CancellationToken>());

        await _host.StartAsync(CancellationToken.None);
        await _service.Received(1).StartAsync(CancellationToken.None);
    }

    [Test]
    public async Task GivenARestartThenTheServiceIsStartedTheSecondTime()
    {
        // Arrange
        await _host.StartAsync(CancellationToken.None);
        await _host.StopAsync(CancellationToken.None);

        // Act
        await _host.StartAsync(CancellationToken.None);

        // Assert
        await _service.Received(2).StartAsync(Arg.Any<CancellationToken>());
        await _service.Received(1).StopAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenAStartedHostThenTheServiceIsNotStartedASecondTime()
    {
        // Arrange
        await _host.StartAsync(CancellationToken.None);

        // Act
        await _host.StartAsync(CancellationToken.None);

        // Assert
        await _service.Received(1).StartAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenAStoppedHostStartAsyncIsNotCalled()
    {
        // Assert
        _ = _service.DidNotReceive().StartAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenAStoppedHostThenTheServiceStarts()
    {
        // Act
        await _host.StartAsync(CancellationToken.None);

        // Assert
        await _service.Received(1).StartAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenServiceStartAsyncThrowsExceptionAndStopAsyncAlsoThrowsThenHostIsStillStopped()
    {
        // Arrange
        var start = new InvalidOperationException("Service failed to start.");
        var stop = new InvalidOperationException("Service failed to stop.");
        _service.When(service => service.StartAsync(Arg.Any<CancellationToken>())).Do(_ => throw start);
        _service.When(services => _service.StopAsync(Arg.Any<CancellationToken>())).Do(_ => throw stop);

        // Act
        Func<Task> act = () => _host.StartAsync(CancellationToken.None);

        // Assert
        AggregateException actual = await Assert.That(act).ThrowsExactly<AggregateException>().And.IsNotNull();
        _ = await Assert.That(actual.Message).IsEqualTo(new AggregateException(actual.InnerExceptions).Message);

        _ = await Assert.That(actual.InnerException).IsEqualTo(start);
        _ = await Assert.That(actual.InnerExceptions).DoesNotContain(stop);

        await _service.Received(1).StopAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenServiceStartAsyncThrowsExceptionThenHostIsStopped()
    {
        // Arrange
        var expected = new InvalidOperationException("Service failed to start.");
        _service.When(service => service.StartAsync(Arg.Any<CancellationToken>())).Do(_ => throw expected);

        // Act
        Func<Task> act = () => _host.StartAsync(CancellationToken.None);

        // Assert
        AggregateException actual = await Assert.That(act).ThrowsExactly<AggregateException>().And.IsNotNull();
        _ = await Assert.That(actual.Message).IsEqualTo(new AggregateException(actual.InnerExceptions).Message);

        _ = await Assert.That(actual.InnerException).IsEqualTo(expected);

        await _service.Received(1).StopAsync(Arg.Any<CancellationToken>());
    }
}