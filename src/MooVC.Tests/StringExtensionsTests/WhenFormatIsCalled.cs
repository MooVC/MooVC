namespace MooVC.StringExtensionsTests;

using static MooVC.StringExtensions_Resources;

public sealed class WhenFormatIsCalled
{
    [Test]
    public async Task GivenANullFormatStringThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        string? value = default;

        // Act
        Action act = () => value!.Format();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(value), FormatValueRequired);
    }

    [Test]
    public async Task GivenANullArgumentArrayThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        object[]? arguments = default;

        // Act
        Action act = () => string.Empty.Format(arguments!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(arguments), FormatArgumentsRequired);
    }
}