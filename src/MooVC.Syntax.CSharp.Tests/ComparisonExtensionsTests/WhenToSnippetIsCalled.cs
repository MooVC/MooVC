namespace MooVC.Syntax.CSharp.ComparisonExtensionsTests;

using System.Collections.Immutable;
using MooVC.Syntax.CSharp;
using MooVC.Syntax.CSharp.ComparisonTests;
using static MooVC.Syntax.CSharp.Comparison_Resources;

public sealed class WhenToSnippetIsCalled
{
    private const string GivenValuesThenAnOrderedSnippetIsReturnedExpected = """
        public static bool operator <(Value left, Value right)
        {
            return left == right;
        }

        public static bool operator ==(Value left, Value right)
        {
            return left == right;
        }

        protected static bool operator >(Value left, Value right)
        {
            return left == right;
        }
        """;

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task GivenEmptyArrayThenEmptySnippetReturned(bool isDefault)
    {
        // Arrange
        ImmutableArray<Comparison> comparisons = isDefault
            ? default
            : [];

        OperatorsTestsData.TestType type = OperatorsTestsData.Create();

        // Act
        var result = comparisons.ToSnippet(Type.Options.Default, type);

        // Assert
        _ = await Assert.That(result).IsEqualTo(Snippet.Empty);
    }

    [Test]
    public async Task GivenNullConstructThenAnExceptionIsThrown()
    {
        // Arrange
        ImmutableArray<Comparison> comparisons = [ComparisonTestsData.Create()];
        OperatorsTestsData.TestType? type = default;

        // Act
        Action act = () => _ = comparisons.ToSnippet(Type.Options.Default, type!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(type),
            ToSnippetTypeRequired.Format(nameof(Type), nameof(Comparison)));
    }

    [Test]
    public async Task GivenNullOptionsThenAnExceptionIsThrown()
    {
        // Arrange
        ImmutableArray<Comparison> comparisons = [ComparisonTestsData.Create()];
        OperatorsTestsData.TestType type = OperatorsTestsData.Create();
        Type.Options? options = default;

        // Act
        Action act = () => _ = comparisons.ToSnippet(options!, type);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Comparison)));
    }

    [Test]
    public async Task GivenValuesThenAnOrderedSnippetIsReturned()
    {
        // Arrange
        OperatorsTestsData.TestType type = OperatorsTestsData.Create();
        Comparison publicEquality = ComparisonTestsData.Create(@operator: Comparison.Types.Equality, scope: Scopes.Public);
        Comparison publicLessThan = ComparisonTestsData.Create(@operator: Comparison.Types.LessThan, scope: Scopes.Public);
        Comparison protectedGreaterThan = ComparisonTestsData.Create(@operator: Comparison.Types.GreaterThan, scope: Scopes.Protected);

        ImmutableArray<Comparison> comparisons = [publicLessThan, protectedGreaterThan, publicEquality];

        // Act
        var snippet = comparisons.ToSnippet(Type.Options.Default, type);

        // Assert
        _ = await Assert.That(snippet.ToString()).IsEqualTo(GivenValuesThenAnOrderedSnippetIsReturnedExpected);
    }
}