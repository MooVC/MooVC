namespace MooVC.Syntax.CSharp.AliasesTests;

using static MooVC.Syntax.CSharp.Aliases_Resources;
using Type = System.Type;

public sealed class WhenTryGetIsCalled
{
    [Test]
    public async Task GivenNullTypeThenThrows()
    {
        // Arrange
        Type? type = default;

        // Act
        Action act = () => _ = Aliases.TryGet(type!, out _);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(type), AliasTypeRequired);
    }
}