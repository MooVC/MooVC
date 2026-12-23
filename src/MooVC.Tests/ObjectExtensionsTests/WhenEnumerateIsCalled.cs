namespace MooVC.ObjectExtensionsTests;

using static MooVC.ObjectExtensions_Resources;

public sealed class WhenEnumerateIsCalled
{
    [Test]
    public async Task GivenANullSubjectThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        string? subject = default;
        IEnumerable<int> enumerable = [];

        // Act
        Action act = () => subject!.Enumerate((_, current) => current, enumerable);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(subject), EnumerateSubjectRequired);
    }

    [Test]
    public async Task GivenANullActionThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Action<int>? action = default;

        // Act
        Action act = () => string.Empty.Enumerate(action!, _ => []);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(action), EnumerateActionRequired);
    }

    [Test]
    public async Task GivenANullProjectionThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Func<int, string, string>? action = default;

        // Act
        Action act = () => string.Empty.Enumerate(action!, _ => []);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(action), EnumerateActionRequired);
    }

    [Test]
    public async Task GivenANullSequenceWithAnActionThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        IEnumerable<int>? enumerable = default;
        Action<int> action = Substitute.For<Action<int>>();

        // Act
        Action act = () => string.Empty.Enumerate(action, enumerable!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(enumerable), EnumerateEnumerableRequired);
    }

    [Test]
    public async Task GivenANullSequenceWithAProjectionThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        IEnumerable<int>? enumerable = default;

        // Act
        Action act = () => string.Empty.Enumerate((_, current) => current, enumerable!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(enumerable), EnumerateEnumerableRequired);
    }

    [Test]
    public async Task GivenANullSequenceSelectorWithAnActionThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Func<string, IEnumerable<int>>? enumerable = default;
        Action<int> action = Substitute.For<Action<int>>();

        // Act
        Action act = () => string.Empty.Enumerate(action, enumerable!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(enumerable), EnumerateEnumerableRequired);
    }

    [Test]
    public async Task GivenANullSequenceSelectorWithAProjectionThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Func<string, IEnumerable<int>>? enumerable = default;

        // Act
        Action act = () => string.Empty.Enumerate((_, current) => current, enumerable!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(enumerable), EnumerateEnumerableRequired);
    }
}