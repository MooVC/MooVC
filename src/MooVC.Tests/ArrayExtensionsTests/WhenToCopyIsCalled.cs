namespace MooVC.ArrayExtensionsTests;

using static MooVC.ArrayExtensions_Resources;

public sealed class WhenToCopyIsCalled
{
    [Test]
    public async Task GivenANullArrayThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        int[]? values = default;

        // Act
        Action act = () => values!.ToCopy();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(values), ToCopyArrayRequired);
    }
}