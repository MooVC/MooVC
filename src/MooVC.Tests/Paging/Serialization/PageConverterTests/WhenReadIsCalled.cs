namespace MooVC.Paging.Serialization.PageConverterTests;

using System.Text.Json;
using static MooVC.Paging.Serialization.PageConverter_Resources;

public sealed class WhenReadIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var converter = new PageConverter();
        JsonSerializerOptions? options = default;

        // Act
        Action act = () =>
        {
            var reader = new Utf8JsonReader("{}"u8);
            _ = converter.Read(ref reader, typeof(Page<int>), options!);
        };

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), PageOptionsRequired);
    }

    [Test]
    public async Task GivenANullTypeThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var converter = new PageConverter();
        Type? typeToConvert = default;

        // Act
        Action act = () =>
        {
            var reader = new Utf8JsonReader("{}"u8);
            _ = converter.Read(ref reader, typeToConvert!, JsonSerializerOptions.Default);
        };

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(typeToConvert), PageConversionTypeRequired);
    }

    [Test]
    public async Task GivenAnUnsupportedTypeThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        var converter = new PageConverter();
        Type typeToConvert = typeof(string);

        // Act
        Action act = () =>
        {
            var reader = new Utf8JsonReader("{}"u8);
            _ = converter.Read(ref reader, typeToConvert, JsonSerializerOptions.Default);
        };

        // Assert
        await GuardAssert.Throws<ArgumentException>(act, nameof(typeToConvert), PageTypeRequired);
    }
}