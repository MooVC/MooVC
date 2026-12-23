namespace MooVC.Syntax.CSharp.ConversionExtensionsTests;

using System;
using System.Collections.Immutable;
using MooVC.Syntax.CSharp;
using MooVC.Syntax.CSharp.ConversionTests;
using static MooVC.Syntax.CSharp.Conversion_Resources;
using Type = MooVC.Syntax.CSharp.Type;

public sealed class WhenToSnippetIsCalled
{
    private const string GivenValuesThenAnOrderedSnippetIsReturnedExpected = """
        public static implicit operator Alpha(Value subject)
        {
            return new Value();
        }

        public static implicit operator Value(Alpha subject)
        {
            return new Value();
        }

        protected static implicit operator Beta(Value subject)
        {
            return new Value();
        }
        """;

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task GivenEmptyArrayThenEmptySnippetReturned(bool isDefault)
    {
        // Arrange
        ImmutableArray<Conversion> conversions = isDefault
            ? default
            : [];

        OperatorsTestsData.TestType type = OperatorsTestsData.Create();

        // Act
        var result = conversions.ToSnippet(Type.Options.Default, type);

        // Assert
        _ = await Assert.That(result).IsEqualTo(Snippet.Empty);
    }

    [Test]
    public async Task GivenNullConstructThenAnExceptionIsThrown()
    {
        // Arrange
        ImmutableArray<Conversion> conversions = [ConversionTestsData.Create()];
        OperatorsTestsData.TestType? type = default;

        // Act
        Action act = () => _ = conversions.ToSnippet(Type.Options.Default, type!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(type),
            ToSnippetTypeRequired.Format(nameof(Type), nameof(Conversion)));
    }

    [Test]
    public async Task GivenNullOptionsThenAnExceptionIsThrown()
    {
        // Arrange
        ImmutableArray<Conversion> conversions = [ConversionTestsData.Create()];
        OperatorsTestsData.TestType type = OperatorsTestsData.Create();
        Type.Options? options = default;

        // Act
        Action act = () => _ = conversions.ToSnippet(options!, type);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Conversion)));
    }

    [Test]
    public async Task GivenValuesThenAnOrderedSnippetIsReturned()
    {
        // Arrange
        OperatorsTestsData.TestType type = OperatorsTestsData.Create();
        Conversion publicAlphaTo = ConversionTestsData.Create(scope: Scopes.Public, subject: new Symbol { Name = "Alpha" });
        Conversion publicAlphaFrom = ConversionTestsData.Create(direction: Conversion.Intents.From, scope: Scopes.Public, subject: new Symbol { Name = "Alpha" });
        Conversion protectedBetaTo = ConversionTestsData.Create(scope: Scopes.Protected, subject: new Symbol { Name = "Beta" });

        ImmutableArray<Conversion> conversions = [protectedBetaTo, publicAlphaFrom, publicAlphaTo];

        // Act
        var snippet = conversions.ToSnippet(Type.Options.Default, type);

        // Assert
        _ = await Assert.That(snippet.ToString()).IsEqualTo(GivenValuesThenAnOrderedSnippetIsReturnedExpected);
    }
}