namespace MooVC.Syntax.CSharp.IndexerTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.CSharp.IndexerExtensions_Resources;

public sealed class WhenAcceptsIsCalled
{
    private const string ParameterName = "value";

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GivenNullBuilderThenThrows(bool specifyInstance)
    {
        // Arrange
        Indexer subject = IndexerTestsData.Create();
        Func<Parameter, Parameter>? builder = default;

        // Act
        Action act = () => _ = specifyInstance
            ? subject.Accepts(Parameter.Undefined, builder!)
            : subject.Accepts(builder!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(builder), AcceptsBuilderRequired);
    }

    [Test]
    public async Task GivenNullInstanceThenThrowsBeforeInvokingBuilder()
    {
        // Arrange
        Indexer subject = IndexerTestsData.Create();
        Parameter? instance = default;

        // Act
        Action act = () => _ = subject.Accepts(instance!, parameter => parameter);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(instance), AcceptsParameterRequired);
    }

    [Test]
    public async Task GivenNullParameterInArrayThenThrows()
    {
        // Arrange
        Indexer subject = IndexerTestsData.Create();
        Parameter[] parameters = [Parameter.Undefined, null!];

        // Act
        Action act = () => _ = subject.Accepts(parameters);

        // Assert
        await GuardAssert.Throws<ExistingItemException>(act, nameof(parameters), AcceptsParametersRequired);
    }

    [Test]
    public async Task GivenNullParametersThenThrows()
    {
        // Arrange
        Indexer subject = IndexerTestsData.Create();
        Parameter[]? parameters = default;

        // Act
        Action act = () => _ = subject.Accepts(parameters!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(parameters), AcceptsParametersRequired);
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GivenNullSubjectWhenBuilderIsProvidedThenThrows(bool specifyInstance)
    {
        // Arrange
        Indexer? subject = default;

        // Act
        Action act = () => _ = specifyInstance
            ? subject!.Accepts(Parameter.Undefined, parameter => parameter)
            : subject!.Accepts(parameter => parameter);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(subject), AcceptsIndexerRequired);
    }

    [Test]
    public async Task GivenNullSubjectWhenParameterIsProvidedThenThrows()
    {
        // Arrange
        Indexer? subject = default;

        // Act
        Action act = () => _ = subject!.Accepts(Parameter.Undefined);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(subject), AcceptsIndexerRequired);
    }

    [Test]
    public async Task GivenNullSubjectWhenParametersAreProvidedThenThrows()
    {
        // Arrange
        Indexer? subject = default;
        Parameter[] parameters = [Parameter.Undefined];

        // Act
        Action act = () => _ = subject!.Accepts(parameters);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(subject), AcceptsIndexerRequired);
    }

    [Test]
    public async Task GivenNullValueThenThrows()
    {
        // Arrange
        Indexer subject = IndexerTestsData.Create();
        Parameter? value = default;

        // Act
        Action act = () => _ = subject.Accepts(value!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(value), AcceptsParameterRequired);
    }

    [Test]
    public async Task GivenParameterThenReturnsNewInstanceWithUpdatedParameter()
    {
        // Arrange
        Indexer original = IndexerTestsData.Create();

        var parameter = new Parameter
        {
            Name = ParameterName,
            Type = new() { Name = IndexerTestsData.DefaultParameterType },
        };

        // Act
        Indexer result = original.Accepts(parameter);

        // Assert
        _ = await Assert.That(result).IsNotSameReferenceAs(original);
        _ = await Assert.That(result.Behaviours).IsEqualTo(original.Behaviours);
        _ = await Assert.That(result.Parameter).IsEqualTo(parameter);
        _ = await Assert.That(result.Result).IsEqualTo(original.Result);
        _ = await Assert.That(result.Scope).IsEqualTo(original.Scope);
    }

    [Test]
    public async Task GivenUndefinedParameterThenClearsAllParameters()
    {
        // Arrange
        Indexer original = IndexerTestsData.Create()
            .WithParameters(Parameter.Undefined.Named(ParameterName).OfType(typeof(int)));

        // Act
        Indexer result = original.Accepts(Parameter.Undefined);

        // Assert
        _ = await Assert.That(result.Parameters).IsEmpty();
        _ = await Assert.That(original.Parameters.Length).IsEqualTo(2);
    }
}