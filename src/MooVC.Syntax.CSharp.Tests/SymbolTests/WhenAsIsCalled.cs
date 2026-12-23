namespace MooVC.Syntax.CSharp.SymbolTests;

using static MooVC.Syntax.CSharp.Symbol_Resources;
using Type = System.Type;

public sealed class WhenAsIsCalled
{
    [Test]
    public async Task GivenNullWrapperThenThrows()
    {
        // Arrange
        Symbol subject = typeof(string);
        Type? wrapper = default;

        // Act
        Action act = () => _ = subject.As(wrapper!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(wrapper), AsWrapperRequired.Format(subject));
    }
}