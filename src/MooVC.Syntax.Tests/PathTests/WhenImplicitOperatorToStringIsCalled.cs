namespace MooVC.Syntax.PathTests;

using static MooVC.Syntax.Validation.ObjectExtensions_Resources;

public sealed class WhenImplicitOperatorToStringIsCalled
{
    private const string Alpha = "Assets";

    [Test]
    public async Task GivenAsciiThenMatchesValue()
    {
        // Arrange
        var subject = new Path(Alpha);
        string expected = Alpha;

        // Act
        string result = subject;

        // Assert
        _ = await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenEmptyThenMatchesValue()
    {
        // Arrange
        var subject = new Path(string.Empty);

        // Act
        string result = subject;

        // Assert
        _ = await Assert.That(result).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task GivenMemberWithNullValueThenResultIsEmpty()
    {
        // Arrange
        var subject = new Path(default);

        // Act
        string result = subject;

        // Assert
        _ = await Assert.That(result).IsEmpty();
    }

    [Test]
    public async Task GivenNullSubjectThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Path? from = default;
        string expected = ConversionSourceRequired.Format(typeof(Path), typeof(string));

        // Act
        Action act = () => _ = (string)from!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(from), expected);
    }

    [Test]
    public async Task GivenVeryLongThenMatchesValue()
    {
        // Arrange
        string value = new('x', 64_000);
        var subject = new Path(value);

        // Act
        string result = subject;

        // Assert
        _ = await Assert.That(result).IsEqualTo(value);
    }
}