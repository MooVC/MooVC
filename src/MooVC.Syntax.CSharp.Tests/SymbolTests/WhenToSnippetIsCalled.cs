namespace MooVC.Syntax.CSharp.SymbolTests;

using System.Collections.Immutable;
using static MooVC.Syntax.CSharp.Symbol_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenAWrappedSymbolThenTheArgumentsAreApplied()
    {
        // Arrange
        Symbol argument = typeof(int);
        Symbol wrapper = typeof(ImmutableArray<>);

        Symbol wrapped = wrapper.WithArguments(symbol => symbol
            .IsNullable(argument.IsNullable)
            .Named(argument.Name));

        // Act
        var representation = wrapped.ToSnippet(Qualification.Options.Default);

        // Assert
        _ = await Assert.That(representation).IsEqualTo(Snippet.From("ImmutableArray<int>"));
    }

    [Test]
    public async Task GivenNullableThenSuffixIsApplied()
    {
        // Arrange
        Symbol subject = SymbolTestsData.Create();
        subject.IsNullable = true;

        // Act
        string representation = subject.ToSnippet(Qualification.Options.Default);

        // Assert
        _ = await Assert.That(representation).IsEqualTo("Result?");
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Symbol subject = SymbolTestsData.Create();
        Qualification.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Symbol)));
    }
}