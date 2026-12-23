namespace MooVC.Modelling.ZipWriterOptionsTests;

using System.IO.Compression;
using Light.GuardClauses.Exceptions;
using static MooVC.Modelling.ZipWriter_Resources;

public sealed class WhenZipWriterOptionsIsConstructed
{
    [Test]
    [Arguments((CompressionLevel)(-1))]
    public async Task GivenAnInvalidCompressionLevelThenEnumValueNotDefinedExceptionIsThrown(CompressionLevel compression)
    {
        // Act
        Action act = () => _ = new ZipWriter.Options(compression);

        // Assert
        await GuardAssert.Throws<EnumValueNotDefinedException>(act, nameof(compression), ZipCompressionInvalid);
    }

    [Test]
    public async Task GivenDefaultConstructorThenDefaultValuesAreApplied()
    {
        // Arrange
        // Act
        ZipWriter.Options options = new();

        // Assert
        _ = await Assert.That(options.Compression).IsEqualTo(ZipWriter.Options.Default.Compression);
    }
}