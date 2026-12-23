namespace MooVC.Paging.Serialization.PageConverterTests;

using System.IO;
using System.Text.Json;
using static MooVC.Paging.Serialization.PageConverter_Resources;

public sealed class WhenWriteIsCalled
{
    [Test]
    public async Task GivenNullOptionsThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var converter = new PageConverter();
        using var writer = new Utf8JsonWriter(Stream.Null);
        var page = new Page<int>(default, []);
        JsonSerializerOptions? options = default;

        // Act
        Action act = () => converter.Write(writer, page, options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), PageOptionsRequired);
    }

    [Test]
    public async Task GivenANullWriterThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var converter = new PageConverter();
        var page = new Page<int>(default, []);
        Utf8JsonWriter? writer = default;

        // Act
        Action act = () => converter.Write(writer!, page, JsonSerializerOptions.Default);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(writer), PageWriterRequired);
    }

    [Test]
    public async Task GivenAnUnsupportedTypeThenAJsonExceptionIsThrown()
    {
        // Arrange
        var converter = new PageConverter();
        using var writer = new Utf8JsonWriter(Stream.Null);

        // Act
        Action act = () => converter.Write(writer, string.Empty, JsonSerializerOptions.Default);

        // Assert
        JsonException exception = await Assert.That(act).ThrowsExactly<JsonException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(PageTypeRequired);
    }

    [Test]
    public async Task GivenANullValueThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var converter = new PageConverter();
        using var writer = new Utf8JsonWriter(Stream.Null);
        object? value = default;

        // Act
        Action act = () => converter.Write(writer, value!, JsonSerializerOptions.Default);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(value), PageValueRequired);
    }
}