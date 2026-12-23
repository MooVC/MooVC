namespace MooVC.Syntax.Validation.ObjectExtensionsTests;

using static MooVC.Syntax.Validation.ObjectExtensions_Resources;

public sealed class WhenMustNotBeNullForConversionToIsCalled
{
    [Test]
    public async Task GivenANonNullSourceThenTheSameReferenceIsReturned()
    {
        // Arrange
        var from = new Identifier(nameof(Identifier));

        // Act
        Identifier result = from.MustNotBeNullForConversionTo(typeof(string));

        // Assert
        _ = await Assert.That(result).IsSameReferenceAs(from);
    }

    [Test]
    public async Task GivenANullDestinationTypeThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Type? destinationType = default;

        // Act
        Action act = () => Identifier.Unnamed.MustNotBeNullForConversionTo(destinationType!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(destinationType), ConversionDestinationRequired);
    }

    [Test]
    public async Task GivenANullSourceThenArgumentNullExceptionIdentifiesBothTypes()
    {
        // Arrange
        Identifier? from = default;
        Type destinationType = typeof(string);
        string expected = ConversionSourceRequired.Format(typeof(Identifier), destinationType);

        // Act
        Action act = () => from!.MustNotBeNullForConversionTo(destinationType);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(from), expected);
    }
}