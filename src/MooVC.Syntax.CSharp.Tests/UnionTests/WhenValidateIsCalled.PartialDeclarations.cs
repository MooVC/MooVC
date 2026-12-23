namespace MooVC.Syntax.CSharp.UnionTests;

using System.ComponentModel.DataAnnotations;
using MooVC.Syntax.CSharp.IndexerTests;

public sealed partial class WhenValidateIsCalled
{
    [Test]
    [Arguments(nameof(Union.Attributes))]
    [Arguments(nameof(Union.Constructors))]
    [Arguments(nameof(Union.Events))]
    [Arguments(nameof(Union.Fields))]
    [Arguments(nameof(Union.Indexers))]
    [Arguments(nameof(Union.Interfaces))]
    [Arguments(nameof(Union.Methods))]
    [Arguments(nameof(Union.Operators))]
    [Arguments(nameof(Union.Properties))]
    [Arguments(nameof(Union.Types))]
    public async Task GivenPartialUnionWithOneContributionAndNoCasesThenNoValidationErrorsAreReturned(string contribution)
    {
        // Arrange
        Union declaration = Type.New<Union>().Named(Name);
        Union subject = contribution switch
        {
            nameof(Union.Attributes) => declaration.AttributedWith(typeof(ObsoleteAttribute)),
            nameof(Union.Constructors) => declaration.WithConstructors(CreateConstructor(Scopes.Private)),
            nameof(Union.Events) => declaration.WithEvents(@event => @event
                .Named("Changed")
                .WithHandler(typeof(EventHandler))
                .WithExtensibility(Modifiers.Static)),
            nameof(Union.Fields) => declaration.WithFields(field => field.Named("Count").OfType(typeof(int)).IsStatic(true)),
            nameof(Union.Indexers) => declaration.WithIndexers(IndexerTestsData.Create(
                behaviours: Indexer.Methods.Default.WithGet("index.ToString();"))),
            nameof(Union.Interfaces) => declaration.Implements(Symbol.Undefined.Named("IChoice")),
            nameof(Union.Methods) => declaration.WithMethods(method => method
                .Named("Visit")
                .Returns(Result.Void)
                .WithBody("return;")),
            nameof(Union.Operators) => declaration.WithOperators(operators => operators
                .WithUnaries(Unary.Undefined.WithOperator(Unary.Types.Plus).WithBody("return choice;"))),
            nameof(Union.Properties) => declaration.WithProperties(property => property
                .Named("IsNumber")
                .OfType(typeof(bool))
                .WithBehaviours(behaviours => behaviours
                    .WithGet("Value is int;")
                    .WithSet(setter => setter.WithMode(Property.Methods.Setter.Modes.ReadOnly)))),
            nameof(Union.Types) => declaration.Containing(Type.New<Record>().Named("Detail")),
            _ => throw new ArgumentOutOfRangeException(nameof(contribution)),
        };

        // Act
        IEnumerable<ValidationResult> results = subject.Validate(new(subject));

        // Assert
        _ = await Assert.That(results).IsEmpty();
    }
}