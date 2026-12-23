namespace MooVC.Syntax.IdentifierTests;

using MooVC.Syntax.Formatting;
using static MooVC.Syntax.Validation.ObjectExtensions_Resources;

public sealed class WhenImplicitOperatorToStringIsCalled
{
    private const string Alpha = "Alpha";
    private const string Unicode = "Álpha";

    [Test]
    public async Task GivenAsciiThenMatchesValue()
    {
        // Arrange
        var subject = new Identifier(Alpha);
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
        var subject = new Identifier(string.Empty);

        // Act
        string result = subject;

        // Assert
        _ = await Assert.That(result).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task GivenMemberWithNullValueThenResultIsEmpty()
    {
        // Arrange
        var subject = new Identifier(default);

        // Act
        string result = subject;

        // Assert
        _ = await Assert.That(result).IsEmpty();
    }

    [Test]
    public async Task GivenNullSubjectThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Identifier? from = default;
        string expected = ConversionSourceRequired.Format(typeof(Identifier), typeof(string));

        // Act
        Action act = () => _ = (string)from!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(from), expected);
    }

    [Test]
    public async Task GivenUnicodeThenMatchesValueInPascalCase()
    {
        // Arrange
        var subject = new Identifier(Unicode);
        string expected = Unicode;

        // Act
        string result = subject;

        // Assert
        _ = await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenVeryLongThenMatchesValue()
    {
        // Arrange
        string value = new('x', 64_000);
        var subject = new Identifier(value);
        string expected = value.ToPascalCase();

        // Act
        string result = subject;

        // Assert
        _ = await Assert.That(result).IsEqualTo(expected);
    }
}