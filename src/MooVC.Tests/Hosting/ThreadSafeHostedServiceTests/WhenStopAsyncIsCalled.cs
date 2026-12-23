namespace MooVC.Hosting.ThreadSafeHostedServiceTests;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public sealed class WhenStopAsyncIsCalled
{
    private readonly ThreadSafeHostedService _host;
    private readonly IHostedService _service;

    public WhenStopAsyncIsCalled()
    {
        _service = Substitute.For<IHostedService>();
        _host = new ThreadSafeHostedService(Substitute.For<ILogger<ThreadSafeHostedService>>(), [_service]);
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
        Func<Task> act = () => _host.StopAsync(cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        await _service.Received(isStarted ? 1 : 0).StartAsync(Arg.Any<CancellationToken>());
        await _service.DidNotReceive().StopAsync(Arg.Any<CancellationToken>());

        await _host.StopAsync(CancellationToken.None);
        await _service.Received(isStarted ? 1 : 0).StopAsync(CancellationToken.None);
    }

    [Test]
    public async Task GivenARestartThenTheServiceIsStoppedTheSecondTime()
    {
        // Arrange
        await _host.StartAsync(CancellationToken.None);
        await _host.StopAsync(CancellationToken.None);
        await _host.StartAsync(CancellationToken.None);

        // Act
        await _host.StopAsync(CancellationToken.None);

        // Assert
        await _service.Received(2).StartAsync(Arg.Any<CancellationToken>());
        await _service.Received(2).StopAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenAStartedHostThenTheServiceStops()
    {
        // Arrange
        await _host.StartAsync(CancellationToken.None);

        // Act
        await _host.StopAsync(CancellationToken.None);

        // Assert
        await _service.Received(1).StartAsync(Arg.Any<CancellationToken>());
        await _service.Received(1).StopAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenAStoppedHostThenTheServiceIsNotStopped()
    {
        // Act
        await _host.StopAsync(CancellationToken.None);

        // Assert
        await _service.DidNotReceive().StopAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenMultipleStartsAndStopsThenServiceIsStartedAndStoppedCorrectNumberOfTimes()
    {
        // Arrange
        await _host.StartAsync(CancellationToken.None);

        // Act
        await _host.StartAsync(CancellationToken.None);
        await _host.StopAsync(CancellationToken.None);
        await _host.StopAsync(CancellationToken.None);

        // Assert
        await _service.Received(1).StartAsync(Arg.Any<CancellationToken>());
        await _service.Received(1).StopAsync(Arg.Any<CancellationToken>());
    }
}