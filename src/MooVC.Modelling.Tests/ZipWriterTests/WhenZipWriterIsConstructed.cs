namespace MooVC.Modelling.ZipWriterTests;

using Microsoft.Extensions.Options;
using static MooVC.Modelling.ZipWriter_Resources;

public sealed class WhenZipWriterIsConstructed
{
    [Test]
    public async Task GivenNullOptionsThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        IOptionsSnapshot<ZipWriter.Options>? options = default;

        // Act
        Action act = () => _ = new ZipWriter(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), WriteOptionsRequired);
    }
}