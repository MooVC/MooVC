namespace MooVC.ObjectExtensionsTests;

using static MooVC.ObjectExtensions_Resources;

public sealed class WhenForkOnIsCalled
{
    [Test]
    public async Task GivenANullSubjectThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        string? subject = default;

        // Act
        Action act = () => subject!.ForkOn(string.IsNullOrEmpty, _ => true, _ => false);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(subject), ForkOnSubjectRequired);
    }

    [Test]
    public async Task GivenANullPredicateThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Predicate<string>? predicate = default;

        // Act
        Action act = () => string.Empty.ForkOn(predicate!, _ => true, _ => false);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(predicate), ForkOnPredicateRequired);
    }

    [Test]
    public async Task GivenANullTruePathWhenThePredicateIsFalseThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Func<string, bool>? @true = default;

        // Act
        Action act = () => string.Empty.ForkOn(_ => false, @true!, _ => false);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(@true), ForkOnPathsRequired);
    }

    [Test]
    public async Task GivenANullFalsePathWhenThePredicateIsTrueThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Func<string, bool>? @false = default;

        // Act
        Action act = () => string.Empty.ForkOn(_ => true, _ => true, @false!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(@false), ForkOnPathsRequired);
    }
}