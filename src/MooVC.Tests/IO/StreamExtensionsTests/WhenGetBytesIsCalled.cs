namespace MooVC.IO.StreamExtensionsTests;

using System.IO;
using System.Text;
using static MooVC.IO.StreamExtensions_Resources;

public sealed class WhenGetBytesIsCalled
{
    [Test]
    public async Task GivenAnUnreadableStreamThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        using Stream source = Substitute.For<Stream>();
        _ = source.CanSeek.Returns(true);

        // Act
        Action act = () => source.GetBytes();

        // Assert
        await GuardAssert.Throws<ArgumentException>(act, nameof(source), ReadSourceRequired);
    }

    [Test]
    public async Task GivenANonSeekableStreamThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        using Stream source = Substitute.For<Stream>();
        _ = source.CanRead.Returns(true);

        // Act
        Action act = () => source.GetBytes();

        // Assert
        await GuardAssert.Throws<ArgumentException>(act, nameof(source), ReadSeekableSourceRequired);
    }

    [Test]
    public async Task GivenAnEmptyStreamThenAnEmptyByteCollectionIsReturned()
    {
        // Arrange
        byte[] expected = [];
        using var stream = new MemoryStream(expected);

        // Act
        IEnumerable<byte> actual = stream.GetBytes();

        // Assert
        _ = await Assert.That(actual).IsEmpty();
    }

    [Test]
    public async Task GivenANullStreamThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        Stream? source = default;

        // Act
        Action act = () => source!.GetBytes();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(source), GetBytesSourceRequired);
    }

    [Test]
    public async Task GivenAStreamThenTheBytesWithinTheStreamAreReturned()
    {
        // Arrange
        byte[] expected = [1, 2, 3];
        using var stream = new MemoryStream(expected);

        // Act
        IEnumerable<byte> actual = stream.GetBytes();

        // Assert
        _ = await Assert.That(actual).IsEquivalentTo(expected);
    }
}