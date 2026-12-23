namespace MooVC.Paging.Serialization.PageConverterTests;

using static MooVC.Paging.Serialization.PageConverter_Resources;

public sealed class WhenCanConvertIsCalled
{
    [Test]
    public async Task GivenANullTypeThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var converter = new PageConverter();
        Type? typeToConvert = default;

        // Act
        Action act = () => converter.CanConvert(typeToConvert!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(typeToConvert), PageConversionTypeRequired);
    }

    [Test]
    [Arguments(typeof(Page<>), false)]
    [Arguments(typeof(string), false)]
    [Arguments(typeof(Page<int>), true)]
    public async Task GivenATypeThenOnlyClosedPageTypesAreSupported(Type typeToConvert, bool expected)
    {
        // Arrange
        var converter = new PageConverter();

        // Act
        bool actual = converter.CanConvert(typeToConvert);

        // Assert
        _ = await Assert.That(actual).IsEqualTo(expected);
    }
}