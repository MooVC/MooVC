namespace MooVC.Syntax.CSharp.UnionTests;

using System.ComponentModel.DataAnnotations;
using static MooVC.Syntax.CSharp.Union_Resources;

public sealed partial class WhenValidateIsCalled
{
    private const string Name = "Choice";

    [Test]
    public async Task GivenChainedPrivateSingleParameterConstructorThenNoValidationErrorsAreReturned()
    {
        // Arrange
        Union subject = Create().WithConstructors(CreateConstructor(Scopes.Private));

        // Act
        IEnumerable<ValidationResult> results = subject.Validate(new(subject));

        // Assert
        _ = await Assert.That(results).IsEmpty();
    }

    [Test]
    public async Task GivenChainedPublicTwoParameterConstructorThenNoValidationErrorsAreReturned()
    {
        // Arrange
        Union subject = Create().WithConstructors(CreateTwoParameterConstructor().WithArguments("first + second"));

        // Act
        IEnumerable<ValidationResult> results = subject.Validate(new(subject));

        // Assert
        _ = await Assert.That(results).IsEmpty();
    }

    [Test]
    public async Task GivenDuplicateCasesThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Type.New<Union>().Named(Name).WithCases(typeof(int), typeof(int));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Cases), ValidateCasesDuplicate);
    }

    [Test]
    public async Task GivenEquivalentCaseSymbolsThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Type.New<Union>().Named(Name).WithCases(typeof(int), Symbol.Undefined.Named("int"));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Cases), ValidateCasesDuplicate);
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GivenArgumentsWithoutThisDelegationThenValidationErrorIsReturned(bool useBase)
    {
        // Arrange
        Constructor.Initializers initializer = useBase ? Constructor.Initializers.Base : Constructor.Initializers.None;
        Constructor constructor = CreateTwoParameterConstructor()
            .WithArguments("first + second")
            .WithInitializer(initializer);
        Union subject = Create().WithConstructors(constructor);

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Constructors), ValidateConstructorInitializerRequired);
    }

    [Test]
    public async Task GivenExplicitDelegationToAParameterlessConstructorThenNoValidationErrorsAreReturned()
    {
        // Arrange
        Union subject = Create().WithConstructors(
            Constructor.Undefined.WithArguments("1"),
            CreateTwoParameterConstructor().WithInitializer(Constructor.Initializers.This));

        // Act
        IEnumerable<ValidationResult> results = subject.Validate(new(subject));

        // Assert
        _ = await Assert.That(results).IsEmpty();
    }

    [Test]
    public async Task GivenFieldLikeInstanceEventThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Create().WithEvents(@event => @event.Named("Changed").WithHandler(typeof(EventHandler)));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Events), ValidateEventsInvalid);
    }

    [Test]
    public async Task GivenIndirectDelegationToACaseConstructorThenNoValidationErrorsAreReturned()
    {
        // Arrange
        Union subject = Create().WithConstructors(
            new Constructor { Arguments = ["1", "2"], Body = "return;" },
            CreateTwoParameterConstructor().WithArguments("first + second"));

        // Act
        IEnumerable<ValidationResult> results = subject.Validate(new(subject));

        // Assert
        _ = await Assert.That(results).IsEmpty();
    }

    [Test]
    public async Task GivenIndirectDelegationToAConstructorWithoutAnInitializerThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Create().WithConstructors(
            new Constructor { Arguments = ["1", "2"], Body = "return;" },
            CreateTwoParameterConstructor());

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Constructors), ValidateConstructorInitializerRequired);
    }

    [Test]
    public async Task GivenInstanceAutoPropertyThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Create().WithProperties(property => property.Named("Count").OfType(typeof(int)));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Properties), ValidatePropertiesInvalid);
    }

    [Test]
    public async Task GivenInstanceConstructorWithoutInitializerThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Create().WithConstructors(new Constructor { Body = "return;" });

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Constructors), ValidateConstructorInitializerRequired);
    }

    [Test]
    public async Task GivenInstanceFieldThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Create().WithFields(field => field.Named("Count").OfType(typeof(int)));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Fields), ValidateFieldsInvalid);
    }

    [Test]
    public async Task GivenMissingDeclarationThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Type.New<Union>().WithCases(typeof(int));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        _ = await Assert.That(results).HasSingleItem();
        _ = await Assert.That(results[0].MemberNames).Contains(nameof(Union.Declaration));
    }

    [Test]
    public async Task GivenNoCasesThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Type.New<Union>().Named(Name);

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Cases), ValidateCasesRequired);
    }

    [Test]
    public async Task GivenNonPartialUnionWithMembersAndNoCasesThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Type.New<Union>().Named(Name).IsPartial(false).Containing(Type.New<Record>().Named("Detail"));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Cases), ValidateCasesRequired);
    }

    [Test]
    public async Task GivenNullValidationContextThenThrowsBeforeEnumeration()
    {
        // Arrange
        Union subject = Union.Undefined;
        ValidationContext? validationContext = default;

        // Act
        Action act = () => _ = subject.Validate(validationContext!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(validationContext), ValidateContextRequired);
    }

    [Test]
    public async Task GivenPublicSingleParameterConstructorThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Create().WithConstructors(CreateConstructor(Scopes.Public));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Constructors), ValidateConstructorParametersInvalid);
    }

    [Test]
    [Arguments(nameof(Union.Events))]
    [Arguments(nameof(Union.Fields))]
    [Arguments(nameof(Union.Methods))]
    [Arguments(nameof(Union.Properties))]
    [Arguments(nameof(Union.Types))]
    public async Task GivenReservedNameThenValidationIdentifiesTheConflictingMember(string member)
    {
        // Arrange
        const string Reserved = "Value";
        Union subject = member switch
        {
            nameof(Union.Events) => Create().WithEvents(@event => @event
                .Named(Reserved)
                .WithHandler(typeof(EventHandler))
                .WithExtensibility(Modifiers.Static)),
            nameof(Union.Fields) => Create().WithFields(field => field.Named(Reserved).OfType(typeof(int)).IsStatic(true)),
            nameof(Union.Methods) => Create().WithMethods(method => method.Named(Reserved).Returns(Result.Void).WithBody("return;")),
            nameof(Union.Properties) => Create().WithProperties(property => property
                .Named(Reserved)
                .OfType(typeof(int))
                .WithBehaviours(behaviours => behaviours
                    .WithGet("42;")
                    .WithSet(setter => setter.WithMode(Property.Methods.Setter.Modes.ReadOnly)))),
            nameof(Union.Types) => Create().Containing(Type.New<Record>().Named(Reserved)),
            _ => throw new ArgumentOutOfRangeException(nameof(member)),
        };

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, member, ValidateValueReserved);
    }

    [Test]
    public async Task GivenSingleCaseThenNoValidationErrorsAreReturned()
    {
        // Arrange
        Union subject = Type.New<Union>().Named(Name).WithCases(typeof(int));

        // Act
        IEnumerable<ValidationResult> results = subject.Validate(new(subject));

        // Assert
        _ = await Assert.That(results).IsEmpty();
    }

    [Test]
    public async Task GivenStaticConstructorWithoutInitializerThenNoValidationErrorsAreReturned()
    {
        // Arrange
        Union subject = Create().WithConstructors(constructor => constructor
            .WithScope(Scopes.Unspecified)
            .WithExtensibility(Modifiers.Static)
            .WithBody("return;"));

        // Act
        IEnumerable<ValidationResult> results = subject.Validate(new(subject));

        // Assert
        _ = await Assert.That(results).IsEmpty();
    }

    [Test]
    public async Task GivenStaticFieldAutoPropertyAndFieldLikeEventThenNoValidationErrorsAreReturned()
    {
        // Arrange
        Union subject = Create()
            .WithEvents(@event => @event.Named("Changed").WithHandler(typeof(EventHandler)).WithExtensibility(Modifiers.Static))
            .WithFields(field => field.Named("Count").OfType(typeof(int)).IsStatic(true))
            .WithProperties(property => property
                .Named("Maximum")
                .OfType(typeof(int))
                .WithExtensibility(Modifiers.Static)
                .WithBehaviours(behaviours => behaviours.WithSet(setter => setter.WithMode(Property.Methods.Setter.Modes.Set))));

        // Act
        IEnumerable<ValidationResult> results = subject.Validate(new(subject));

        // Assert
        _ = await Assert.That(results).IsEmpty();
    }

    [Test]
    public async Task GivenUndefinedThenNoValidationErrorsAreReturned()
    {
        // Arrange
        Union subject = Union.Undefined;

        // Act
        IEnumerable<ValidationResult> results = subject.Validate(new(subject));

        // Assert
        _ = await Assert.That(results).IsEmpty();
    }

    [Test]
    public async Task GivenVoidKeywordAsCaseThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Type.New<Union>().Named(Name).WithCases(Symbol.Undefined.Named("void"));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Cases), ValidateCasesInvalid);
    }

    [Test]
    public async Task GivenVoidTypeAsCaseThenValidationErrorIsReturned()
    {
        // Arrange
        Union subject = Type.New<Union>().Named(Name).WithCases(typeof(void));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Cases), ValidateCasesInvalid);
    }

    private static async Task AssertError(ValidationResult[] results, string memberName, string message)
    {
        _ = await Assert.That(results).HasSingleItem();
        _ = await Assert.That(results[0].MemberNames).Contains(memberName);
        _ = await Assert.That(results[0].ErrorMessage).IsEqualTo(message);
    }

    private static Union Create()
    {
        return Type.New<Union>().Named(Name).WithCases(typeof(int), typeof(string));
    }

    private static Constructor CreateConstructor(Scopes scope)
    {
        return new Constructor
        {
            Arguments = ["flag ? 1 : 0"],
            Parameters = [Parameter.Undefined.Named("Flag").OfType(typeof(bool))],
            Scope = scope,
        };
    }

    private static Constructor CreateTwoParameterConstructor()
    {
        return Constructor.Undefined
            .WithParameters((Name: "First", Type: typeof(int)), (Name: "Second", Type: typeof(int)))
            .WithBody("return;");
    }
}