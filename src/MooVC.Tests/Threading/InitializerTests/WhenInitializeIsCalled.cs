namespace MooVC.Threading.InitializerTests;

using static MooVC.Threading.Initializer_Resources;

public sealed class WhenInitializeIsCalled
{
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GivenACancelledTokenThenInitializationStateIsPreserved(bool isInitialized)
    {
        // Arrange
        var expected = new object();
        Func<CancellationToken, Task<object>> factory = Substitute.For<Func<CancellationToken, Task<object>>>();
        _ = factory(CancellationToken.None).Returns(expected);
        var initializer = new Initializer<object>(factory);

        if (isInitialized)
        {
            _ = await initializer.Initialize(CancellationToken.None);
        }

        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => initializer.Initialize(cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = await factory.Received(isInitialized ? 1 : 0).Invoke(Arg.Any<CancellationToken>());
        _ = await Assert.That(initializer.IsInitialized).IsEqualTo(isInitialized);

        object actual = await initializer.Initialize(CancellationToken.None);
        _ = await Assert.That(actual).IsSameReferenceAs(expected);
        _ = await factory.Received(1).Invoke(CancellationToken.None);
    }

    [Test]
    public async Task GivenAnInitializerReturningNullThenAnInvalidOperationExceptionIsThrown()
    {
        // Arrange
        var initializer = new Initializer<object?>(_ => Task.FromResult<object?>(null));

        // Act
        Func<Task> act = () => initializer.Initialize(CancellationToken.None);

        // Assert
        InvalidOperationException exception = await Assert.That(act).ThrowsExactly<InvalidOperationException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(InitializeAsyncResourceRequired);
        _ = await Assert.That(initializer.IsInitialized).IsFalse();
    }

    [Test]
    public async Task GivenACancelledWaiterThenInitializationRemainsExclusive()
    {
        // Arrange
        var completion = new TaskCompletionSource<object>(TaskCreationOptions.RunContinuationsAsynchronously);
        int invocations = 0;
        var initializer = new Initializer<object>(_ =>
        {
            invocations++;
            return completion.Task;
        });
        using var cancellation = new CancellationTokenSource();
        Task<object> first = initializer.Initialize(CancellationToken.None);
        Task<object> waiting = initializer.Initialize(cancellation.Token);

        // Act
        await cancellation.CancelAsync();
        Func<Task> act = () => waiting;
        _ = await Assert.That(act).Throws<OperationCanceledException>();
        Task<object> next = initializer.Initialize(CancellationToken.None);
        completion.SetResult(new object());

        // Assert
        object expected = await first;
        object actual = await next;
        _ = await Assert.That(actual).IsEqualTo(expected);
        _ = await Assert.That(invocations).IsEqualTo(1);
    }

    [Test]
    public async Task GivenAnInitializerThenTheInitializerIsOnlyCalledOnceAndTheInstanceIsAlwaysTheSame()
    {
        // Arrange
        const int ExpectedInvocations = 1;
        int invocations = 0;

        Task<object> Initializer(CancellationToken cancellationToken)
        {
            invocations++;

            return Task.FromResult(new object());
        }

        var initializer = new Initializer<object>(Initializer);

        // Act
        object? first = await initializer.Initialize(CancellationToken.None);
        object? second = await initializer.Initialize(CancellationToken.None);
        object? third = await initializer.Initialize(CancellationToken.None);

        // Assert
        _ = await Assert.That(invocations).IsEqualTo(ExpectedInvocations);
        _ = await Assert.That(first).IsNotNull();
        _ = await Assert.That(first).IsEqualTo(second);
        _ = await Assert.That(first).IsEqualTo(third);
        _ = await Assert.That(second).IsEqualTo(third);
    }

    [Test]
    public async Task GivenAnInitializerWhenContinueOnCapturedContextIsFalseThenTheInitializerIsOnlyCalledOnce()
    {
        // Arrange
        const int ExpectedInvocations = 1;
        int invocations = 0;

        Task<object> Initializer(CancellationToken cancellationToken)
        {
            invocations++;

            return Task.FromResult(new object());
        }

        var initializer = new Initializer<object>(Initializer);

        // Act
        Func<Task> act = () => GivenAnInitializerWhenContinueOnCapturedContextIsFalseThenTheInitializerIsOnlyCalledOnceActionAsync(initializer);

        await act();

        // Assert
        _ = await Assert.That(invocations).IsEqualTo(ExpectedInvocations);
    }

    [Test]
    public async Task GivenAnInitializerWithDelayThenTheInitializerIsStillCalledOnlyOnce()
    {
        // Arrange
        const int ExpectedInvocations = 1;
        int invocations = 0;

        async Task<object> Initializer(CancellationToken cancellationToken)
        {
            invocations++;
            await Task.Delay(500, cancellationToken);
            return new object();
        }

        var initializer = new Initializer<object>(Initializer);

        // Act
        IEnumerable<Task<object>> tasks = Enumerable
            .Range(0, 10)
            .Select(_ => initializer.Initialize(CancellationToken.None));

        _ = await Task.WhenAll(tasks);

        // Assert
        _ = await Assert.That(invocations).IsEqualTo(ExpectedInvocations);
    }

    private static async Task GivenAnInitializerWhenContinueOnCapturedContextIsFalseThenTheInitializerIsOnlyCalledOnceActionAsync(
        Initializer<object> initializer)
    {
        _ = await initializer
            .Initialize(CancellationToken.None)
            .ConfigureAwait(false);

        _ = await initializer
            .Initialize(CancellationToken.None)
            .ConfigureAwait(false);

        _ = await initializer
            .Initialize(CancellationToken.None)
            .ConfigureAwait(false);
    }
}