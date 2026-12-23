namespace MooVC.Syntax.Formatting.CharExtensionsTests;

using System.Collections.Immutable;
using System.Linq;
using static MooVC.Syntax.Formatting.StringExtensions_Resources;

public sealed class WhenCombineIsCalled
{
    private const char Separator = ',';
    private static readonly string[] _samples = ["first", "second", "third"];

    [Test]
    public async Task GivenElementsThenTheyAreFormattedAndCombined()
    {
        // Arrange
        var elements = ImmutableArray.Create(_samples);
        string expected = string.Join(Separator, _samples.Select(value => value.ToUpperInvariant()));

        // Act
        string result = Separator.Combine(elements, value => value.ToUpperInvariant());

        // Assert
        _ = await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenFormatterIsNullThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var elements = ImmutableArray.Create(_samples);
        Func<string, string>? formatter = default;

        // Act
        Action action = () => Separator.Combine(elements, formatter!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(action, nameof(formatter), CombineFormatterRequired);
    }

    [Test]
    public async Task GivenMultipleValuesThenTheyAreCombinedWithTheSeparator()
    {
        // Arrange
        string expected = string.Join(Separator, _samples);

        // Act
        string result = Separator.Combine(_samples);

        // Assert
        _ = await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenSingleValueThenTheValueIsReturned()
    {
        // Arrange
        string value = _samples[0];

        // Act
        string result = Separator.Combine(value);

        // Assert
        _ = await Assert.That(result).IsEqualTo(value);
    }

    [Test]
    public async Task GivenValuesAreNullThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        string[]? values = default;
        string expected = CombineValuesRequired.Format(Separator.ToString());

        // Act
        Action action = () => Separator.Combine(values!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(action, nameof(values), expected);
    }
}