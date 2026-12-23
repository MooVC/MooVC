namespace MooVC.Syntax.SnippetTests.OptionsTests.StrategiesTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.Snippet_Resources;

public sealed class WhenImplicitOperatorFromArrayIsCalled
{
    [Test]
    public async Task GivenNullStrategyThenExistingItemExceptionIsThrown()
    {
        // Arrange
        Snippet.Options.IChain[] options = [null!];

        // Act
        Action act = () => _ = (Snippet.Options.Strategies)options;

        // Assert
        await GuardAssert.Throws<ExistingItemException>(act, nameof(options), SnippetChainsRequired);
    }
}