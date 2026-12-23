namespace MooVC.Threading.InitializerTests;

using static MooVC.Threading.Initializer_Resources;

public sealed class WhenInitializerIsConstructed
{
    [Test]
    public async Task GivenAnEmptyInitiazerThenAnInstanceIsReturned()
    {
        // Arrange
        static Task<object> Initializer(CancellationToken cancellationToken)
        {
            return Task.FromResult<object>(default!);
        }

        // Act
        Func<Initializer<object>> act = () => new Initializer<object>(Initializer);

        // Assert
        _ = await Assert.That(act).ThrowsNothing();
    }

    [Test]
    public async Task GivenAnInitiazerThenAnInstanceIsReturned()
    {
        // Arrange
        static Task<object> Initializer(CancellationToken cancellationToken)
        {
            return Task.FromResult(new object());
        }

        // Act
        Func<Initializer<object>> act = () => new Initializer<object>(Initializer);

        // Assert
        _ = await Assert.That(act).ThrowsNothing();
    }

    [Test]
    public async Task GivenAnInitiazerWithExceptionThenAnInstanceIsReturned()
    {
        // Arrange
        static Task<object> Initializer(CancellationToken cancellationToken)
        {
            throw new InvalidOperationException();
        }

        // Act
        Func<Initializer<object>> act = () => new Initializer<object>(Initializer);

        // Assert
        _ = await Assert.That(act).ThrowsNothing();
    }

    [Test]
    public async Task GivenANullInitializerThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Func<CancellationToken, Task<object>>? initializer = default;

        // Act
        Action act = () => _ = new Initializer<object>(initializer!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(initializer), InitializerRequired);
    }
}