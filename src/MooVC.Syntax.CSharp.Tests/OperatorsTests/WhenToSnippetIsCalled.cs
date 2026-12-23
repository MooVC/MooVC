namespace MooVC.Syntax.CSharp.OperatorsTests;

using System.Collections.Immutable;
using MooVC.Syntax.CSharp;
using MooVC.Syntax.CSharp.BinaryTests;
using MooVC.Syntax.CSharp.ComparisonTests;
using MooVC.Syntax.CSharp.ConversionTests;
using MooVC.Syntax.CSharp.UnaryTests;
using static MooVC.Syntax.CSharp.Operators_Resources;

public sealed class WhenToSnippetIsCalled
{
    private const string GivenValuesThenSnippetReturnedExpected = """
        public static Value operator +(Value left, Value right)
        {
            return left + right;
        }

        public static bool operator ==(Value left, Value right)
        {
            return left == right;
        }

        public static implicit operator Other(Value subject)
        {
            return new Value();
        }

        public static Value operator +(Value value)
        {
            return +value;
        }
        """;

    [Test]
    public async Task GivenNullTypeOptionsThenThrows()
    {
        // Arrange
        Operators subject = Operators.Undefined;
        Type.Options? options = default;
        OperatorsTestsData.TestType type = OperatorsTestsData.Create();

        // Act
        Action act = () => _ = subject.ToSnippet(options!, type);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToStringOptionsRequired.Format(typeof(Operators)));
    }

    [Test]
    public async Task GivenNullTypeThenThrows()
    {
        // Arrange
        Operators subject = Operators.Undefined;
        OperatorsTestsData.TestType? type = default;

        // Act
        Action act = () => _ = subject.ToSnippet(Type.Options.Default, type!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(type),
            ToStringTypeRequired.Format(nameof(Type), nameof(Operators)));
    }

    [Test]
    public async Task GivenUndefinedThenEmptyReturned()
    {
        // Arrange
        Operators subject = Operators.Undefined;
        OperatorsTestsData.TestType type = OperatorsTestsData.Create();

        // Act
        var snippet = subject.ToSnippet(Type.Options.Default, type);

        // Assert
        _ = await Assert.That(snippet).IsEqualTo(Snippet.Empty);
    }

    [Test]
    public async Task GivenValuesThenSnippetReturned()
    {
        // Arrange
        OperatorsTestsData.TestType type = OperatorsTestsData.Create();
        ImmutableArray<Binary> binaries = [BinaryTestsData.Create()];
        ImmutableArray<Comparison> comparisons = [ComparisonTestsData.Create()];
        ImmutableArray<Conversion> conversions = [ConversionTestsData.Create()];
        ImmutableArray<Unary> unaries = [UnaryTestsData.Create()];

        Operators subject = OperatorsSubjectData.Create(
            binaries: binaries,
            comparisons: comparisons,
            conversions: conversions,
            unaries: unaries);

        // Act
        var snippet = subject.ToSnippet(Type.Options.Default, type);

        // Assert
        _ = await Assert.That(snippet.ToString()).IsEqualTo(GivenValuesThenSnippetReturnedExpected);
    }
}