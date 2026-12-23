namespace MooVC.Syntax.CSharp.UnionTests;

using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Resources;
using MooVC.Syntax.Validation;
using static MooVC.Syntax.CSharp.Union_Resources;
using ClrType = System.Type;

public sealed partial class WhenValidateIsCalled
{
    [Test]
    public async Task GivenCaseWithUndefinedTypeArgumentThenArgumentErrorIsReturned()
    {
        // Arrange
        Symbol box = Symbol.Undefined.Named("Box").WithArguments(Symbol.Undefined);
        Union subject = Create().WithCases(box);

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Symbol.Arguments), GetConditionMessage(nameof(Symbol.Arguments), typeof(Symbol)));
    }

    [Test]
    public async Task GivenConstructorWithUnnamedParameterThenParameterNameErrorIsReturned()
    {
        // Arrange
        Union subject = Create().WithConstructors(constructor => constructor
            .WithScope(Scopes.Private)
            .WithParameters(Parameter.Undefined.OfType(typeof(bool)))
            .WithArguments("0"));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Parameter.Name), GetConditionMessage(nameof(Parameter.Name), typeof(Variable)));
    }

    [Test]
    public async Task GivenStaticFieldWithoutTypeThenFieldTypeErrorIsReturned()
    {
        // Arrange
        Union subject = Create().WithFields(field => field.Named("Count").IsStatic(true));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Field.Type), GetConditionMessage(nameof(Field.Type), typeof(Symbol)));
    }

    [Test]
    public async Task GivenUndefinedCaseThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Type.New<Union>().Named(Name).WithCases(Symbol.Undefined);

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Cases), GetConditionMessage(nameof(Union.Cases), typeof(Symbol)));
    }

    [Test]
    [Arguments(nameof(Union.Constructors), typeof(Constructor))]
    [Arguments(nameof(Union.Fields), typeof(Field))]
    public async Task GivenUndefinedChildThenValidationIdentifiesTheCollection(string member, ClrType childType)
    {
        // Arrange
        Union subject = member switch
        {
            nameof(Union.Constructors) => Create().WithConstructors(Constructor.Undefined),
            nameof(Union.Fields) => Create().WithFields(Field.Undefined),
            _ => throw new ArgumentOutOfRangeException(nameof(member)),
        };

        string message = GetConditionMessage(member, childType);

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        _ = await Assert.That(results).Contains(error => error.MemberNames.Contains(member) && error.ErrorMessage == message);
    }

    [Test]
    [Arguments(nameof(Union.Cases))]
    [Arguments(nameof(Union.Constructors))]
    [Arguments(nameof(Union.Fields))]
    public async Task GivenUninitializedCollectionAndNoCasesThenOnlyTheMissingCasesAreReported(string collection)
    {
        // Arrange
        Union subject = collection switch
        {
            nameof(Union.Cases) => new Union { Declaration = Name, Cases = default },
            nameof(Union.Constructors) => new Union { Declaration = Name, Constructors = default },
            nameof(Union.Fields) => new Union { Declaration = Name, Fields = default },
            _ => throw new ArgumentOutOfRangeException(nameof(collection)),
        };

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Cases), ValidateCasesRequired);
    }

    private static string GetConditionMessage(string member, ClrType childType)
    {
        var resources = new ResourceManager($"{typeof(ValidationContextExtensions).FullName}.Resources", typeof(Snippet).Assembly);
        string template = resources.GetString("ValidateConditionNotSatisified", CultureInfo.CurrentUICulture)!;

        return template.Format(member, childType);
    }
}