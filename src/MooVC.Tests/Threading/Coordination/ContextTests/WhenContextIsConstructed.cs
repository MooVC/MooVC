namespace MooVC.Threading.Coordination.ContextTests;

using static MooVC.Threading.Coordination.Context_Resources;

public sealed class WhenContextIsConstructed
{
    [Test]
    public async Task GivenANullSemaphoreThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        SemaphoreSlim? semaphore = default;

        // Act
        Action act = () => new Context<string>(semaphore!, string.Empty).Dispose();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(semaphore), CoordinationSemaphoreRequired);
    }

    [Test]
    public async Task GivenANullSubjectThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        using var semaphore = new SemaphoreSlim(0);
        string? subject = default;

        // Act
        Action act = () => new Context<string>(semaphore, subject!).Dispose();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(subject), CoordinationSubjectRequired);
    }
}