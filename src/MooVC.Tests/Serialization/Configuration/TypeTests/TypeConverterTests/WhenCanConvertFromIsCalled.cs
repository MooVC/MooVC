namespace MooVC.Serialization.Configuration.TypeConverterTests;

using static MooVC.Serialization.Configuration.TypeConverter_Resources;
using Converter = MooVC.Serialization.Configuration.TypeConverter;
using SystemType = System.Type;

public sealed class WhenCanConvertFromIsCalled
{
    [Test]
    public async Task GivenNullSourceTypeThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var converter = new Converter();
        SystemType? sourceType = default;

        // Act
        Action act = () => converter.CanConvertFrom(sourceType!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(sourceType), ConvertSourceTypeRequired);
    }

    [Test]
    [Arguments(typeof(string), true)]
    [Arguments(typeof(int), false)]
    [Arguments(typeof(bool), false)]
    [Arguments(typeof(object), false)]
    public async Task GivenASourceTypeThenStringConversionSupportIsReported(SystemType sourceType, bool expected)
    {
        // Arrange
        var converter = new Converter();

        // Act
        bool actual = converter.CanConvertFrom(sourceType);

        // Assert
        _ = await Assert.That(actual).IsEqualTo(expected);
    }
}