namespace MooVC.Syntax.CSharp.BinaryTests;

using static MooVC.Syntax.CSharp.Binary_Resources;

public sealed class WhenImplicitOperatorFromTupleIsCalled
{
    [Test]
    public async Task GivenNullBodyThenThrows()
    {
        // Arrange
        (Snippet Body, Binary.Types Type) binary = (null!, Binary.Types.Add);

        // Act
        Action act = () => _ = (Binary)binary;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(binary)}.{nameof(binary.Body)}",
            OperatorBodyRequired);
    }

    [Test]
    public async Task GivenNullTypeThenThrows()
    {
        // Arrange
        (Snippet Body, Binary.Types Type) binary = (Snippet.Empty, null!);

        // Act
        Action act = () => _ = (Binary)binary;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(binary)}.{nameof(binary.Type)}",
            OperatorTypeRequired);
    }
}