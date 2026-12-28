namespace MooVC.Syntax.CSharp.StructTests;

using static MooVC.Syntax.CSharp.Type_Resources;

public sealed class WhenToSnippetIsCalled
{
    private const string ConstraintInterfaceName = "IComponent";
    private const string GenericName = "T";
    private const string ParameterName = "Value";
    private const string StructName = "Payload";

    [Test]
    public async Task GivenImplementedInterfacesThenQualifiedNamesFollowTheDeclaration()
    {
        // Arrange
        Struct subject = StructTestsData.Create().Implements(Symbol.Undefined.Named("Example.IComponent"), Symbol.Undefined.Named("Example.IPayload"));
        Type.Options options = Type.Options.Default.WithQualifications(qualifications => qualifications.WithFormat(Qualification.Options.Formats.Global));

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).Contains(": global::Example.IComponent, global::Example.IPayload");
    }

    [Test]
    public async Task GivenMultipleGenericConstraintsThenSeparateWhereClausesAreRendered()
    {
        // Arrange
        Declaration declaration = ((Declaration)StructName).WithArguments(
            Generic.Undefined.Named("TSource").WithConstraints(Constraint.Unspecified.WithNature(Natures.Class)),
            Generic.Undefined.Named("TResult").WithConstraints(Constraint.Unspecified.WithNature(Natures.Struct)));
        Struct subject = StructTestsData.Create(name: declaration);
        string expected = $$"""
            public struct {{StructName}}<TSource, TResult>

                where TSource : class
                where TResult : struct
            {
            }
            """;

        // Act
        string result = subject.ToSnippet(Type.Options.Default);

        // Assert
        _ = await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenOptionsNotProvidedThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Struct subject = StructTestsData.Create();
        Type.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Type)));
    }

    [Test]
    public async Task GivenReadOnlyStructWithParametersThenIncludesSignatureDetails()
    {
        // Arrange
        var constraint = new Constraint
        {
            Interfaces =
            [
                new() { Name = ConstraintInterfaceName },
            ],
        };

        var genericParameter = new Generic
        {
            Name = GenericName,
            Constraints =
            [
                constraint,
            ],
        };

        var subject = new Struct
        {
            Behavior = Struct.Kinds.ReadOnly,
            Declaration = new()
            {
                Name = StructName,
                Arguments =
                [
                    genericParameter,
                ],
            },
            Parameters =
            [
                new Parameter { Name = new(ParameterName), Type = typeof(int) },
            ],
        };

        // Act
        string result = subject.ToSnippet(Type.Options.Default);

        // Assert
        _ = await Assert.That(result).Contains($"{Struct.Kinds.ReadOnly} partial struct {StructName}");
        _ = await Assert.That(result).Contains(ParameterName);
        _ = await Assert.That(result).Contains("where");
    }

    [Test]
    public async Task GivenRecordStructThenRecordKeywordFollowsPartial()
    {
        // Arrange
        Struct subject = StructTestsData.Create(behavior: Struct.Kinds.Record, isPartial: true).Named(StructName);

        // Act
        string result = subject.ToSnippet(Type.Options.Default);

        // Assert
        _ = await Assert.That(result).Contains($"partial record struct {StructName}");
    }
}