namespace MooVC.Syntax.CSharp.DefinitionExtensionsTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.CSharp.DefinitionExtensions_Resources;

public sealed class WhenImportReferencesIsCalled
{
    private const string DefaultNamespace = "MooVC.Testing";
    private const string DiagnosticsNamespace = "MooVC.Testing.Diagnostics";
    private const string ModelNamespace = "MooVC.Testing.Model";
    private const string RulesNamespace = "MooVC.Testing.Rules";

    [Test]
    public async Task GivenExcludedQualifierThenOnlyOtherReferencesAreImported()
    {
        // Arrange
        var subject = new Definition
        {
            Namespace = DefaultNamespace,
            Type = new Class
            {
                Attributes =
                [
                    new Attribute { Name = CreateSymbol("TraceAttribute", DiagnosticsNamespace) },
                    new Attribute { Name = CreateSymbol("ModelAttribute", ModelNamespace) },
                ],
                Declaration = new() { Name = "Sample" },
            },
        };

        // Act
        Definition result = subject.ImportReferences(DiagnosticsNamespace);

        // Assert
        _ = await Assert.That(result.Usings).HasSingleItem();
        _ = await Assert.That(result.Usings[0].Qualifier.ToString()).IsEqualTo(ModelNamespace);
    }

    [Test]
    public async Task GivenExtensionBlockThenReceiverConstraintAndMethodReferencesAreImported()
    {
        // Arrange
        var subject = new Definition
        {
            Namespace = DefaultNamespace,
            Type = Type
                .New<Class>()
                .Named("SampleExtensions")
                .IsStatic(true)
                .WithExtensions(extension => extension
                    .Extends(parameter => parameter
                        .Named("Value")
                        .OfType(CreateSymbol("Model", ModelNamespace)))
                    .WithArguments(Generic.Undefined
                        .Named("T")
                        .WithConstraints(new Constraint
                        {
                            Base = new Base { Name = CreateQualification("Rule", RulesNamespace) },
                        }))
                    .WithMethods(method => method
                        .Named("Perform")
                        .Returns(Result.Void.OfType(CreateSymbol("Trace", DiagnosticsNamespace)))
                        .WithBody("return default;"))),
        };

        // Act
        Definition result = subject.ImportReferences();

        // Assert
        string representation = result.ToSnippet(Options.Default);
        _ = await Assert.That(representation).Contains($"using {ModelNamespace};");
        _ = await Assert.That(representation).Contains($"using {RulesNamespace};");
        _ = await Assert.That(representation).Contains($"using {DiagnosticsNamespace};");
    }

    [Test]
    public async Task GivenComparisonSubjectThenReferenceIsImported()
    {
        // Arrange
        var subject = new Definition
        {
            Namespace = DefaultNamespace,
            Type = new Class
            {
                Declaration = new() { Name = "Sample" },
                Operators = new Operators
                {
                    Comparisons =
                    [
                        new Comparison
                        {
                            Body = Snippet.From("return true;"),
                            Subject = CreateSymbol("Other", ModelNamespace),
                        },
                    ],
                },
            },
        };

        // Act
        Definition result = subject.ImportReferences();

        // Assert
        _ = await Assert.That(result.ToSnippet(Options.Default).ToString()).Contains($"using {ModelNamespace};");
    }

    [Test]
    public async Task GivenMethodAttributeThenReferenceIsImported()
    {
        // Arrange
        var subject = new Definition
        {
            Namespace = DefaultNamespace,
            Type = new Class
            {
                Declaration = new() { Name = "Sample" },
                Methods =
                [
                    new Method
                    {
                        Attributes =
                        [
                            new Attribute { Name = CreateSymbol("TraceAttribute", DiagnosticsNamespace) },
                        ],
                        Body = Snippet.From("return name;"),
                        Name = new() { Name = "Create" },
                        Parameters =
                        [
                            new Parameter { Name = "name", Type = typeof(string) },
                        ],
                        Result = new Result { Mode = Result.Modes.Synchronous, Type = typeof(string) },
                    },
                ],
            },
        };

        // Act
        Definition result = subject.ImportReferences();

        // Assert
        _ = await Assert.That(result.ToSnippet(Options.Default).ToString()).Contains($"using {DiagnosticsNamespace};");
    }

    [Test]
    public async Task GivenNullDefinitionThenThrows()
    {
        // Arrange
        Definition? definition = default;

        // Act
        Action act = () => _ = definition!.ImportReferences();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(definition), ImportReferencesDefinitionRequired);
    }

    [Test]
    public async Task GivenNullExclusionInArrayThenThrows()
    {
        // Arrange
        Definition subject = Definition.Undefined;
        Qualifier[] exclusions = [null!];

        // Act
        Action act = () => _ = subject.ImportReferences(exclusions);

        // Assert
        await GuardAssert.Throws<ExistingItemException>(act, nameof(exclusions), ImportExclusionsRequired);
    }

    [Test]
    public async Task GivenNullExclusionsThenThrows()
    {
        // Arrange
        Definition subject = Definition.Undefined;
        Qualifier[]? exclusions = default;

        // Act
        Action act = () => _ = subject.ImportReferences(exclusions!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(exclusions), ImportExclusionsRequired);
    }

    [Test]
    public async Task GivenTypeGenericConstraintThenReferenceIsImported()
    {
        // Arrange
        var constraint = new Constraint
        {
            Base = new Base { Name = CreateQualification("Rule", RulesNamespace) },
        };

        var generic = new Generic
        {
            Name = "T",
            Constraints = [constraint],
        };

        var subject = new Definition
        {
            Namespace = DefaultNamespace,
            Type = new Class
            {
                Declaration = new()
                {
                    Arguments = [generic],
                    Name = "Sample",
                },
            },
        };

        // Act
        Definition result = subject.ImportReferences();

        // Assert
        _ = await Assert.That(result.ToSnippet(Options.Default).ToString()).Contains($"using {RulesNamespace};");
    }

    private static Qualification CreateQualification(string name, string qualifier)
    {
        return new Qualification
        {
            Moniker = name,
            Qualifier = qualifier,
        };
    }

    private static Symbol CreateSymbol(string name, string qualifier)
    {
        return new Symbol
        {
            Name = CreateQualification(name, qualifier),
        };
    }
}