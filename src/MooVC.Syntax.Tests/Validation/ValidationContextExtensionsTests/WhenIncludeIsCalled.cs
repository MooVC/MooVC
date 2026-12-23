namespace MooVC.Syntax.Validation.ValidationContextExtensionsTests;

using System.ComponentModel.DataAnnotations;
using static MooVC.Syntax.Validation.ValidationContextExtensions_Resources;

public sealed class WhenIncludeIsCalled
{
    private const string FirstMessage = "First";
    private const string SecondMessage = "Second";

    [Test]
    public async Task GivenExistingResultsThenValidationResultsAreAppended()
    {
        // Arrange
        var initial = new ValidationResult(FirstMessage);
        var validatable = new StubValidatable(new ValidationResult(SecondMessage));
        var context = new ValidationContext(validatable);
        IEnumerable<ValidationResult> results = [initial];

        // Act
        (IEnumerable<ValidationResult> Results, ValidationContext ValidationContext) actual = context.Include(
            nameof(validatable),
            results,
            validatable);

        // Assert
        _ = await Assert.That(actual.ValidationContext).IsSameReferenceAs(context);

        ValidationResult[] combined = [.. actual.Results];
        _ = await Assert.That(combined).IsEquivalentTo([initial, validatable.Results.Single()]);
    }

    [Test]
    public async Task GivenMultipleValidatablesThenAllValidationResultsAreReturned()
    {
        // Arrange
        var first = new StubValidatable(new ValidationResult(FirstMessage));
        var second = new StubValidatable(new ValidationResult(SecondMessage));
        var context = new ValidationContext(first);

        // Act
        (IEnumerable<ValidationResult> Results, ValidationContext ValidationContext) actual = context.Include(
            nameof(first),
            [first, second]);

        // Assert
        _ = await Assert.That(actual.ValidationContext).IsSameReferenceAs(context);

        ValidationResult[] results = [.. actual.Results];
        _ = await Assert.That(results).IsEquivalentTo([first.Results.Single(), second.Results.Single()]);
    }

    [Test]
    public async Task GivenResultsAndMultipleValidatablesThenAllValidationResultsAreAppended()
    {
        // Arrange
        var initial = new ValidationResult(FirstMessage);
        var first = new StubValidatable(new ValidationResult(SecondMessage));
        var second = new StubValidatable(new ValidationResult("Third"));
        var context = new ValidationContext(first);
        IEnumerable<ValidationResult> results = [initial];

        // Act
        (IEnumerable<ValidationResult> Results, ValidationContext ValidationContext) actual = context.Include(
            nameof(first),
            results,
            [first, second]);

        // Assert
        _ = await Assert.That(actual.ValidationContext).IsSameReferenceAs(context);

        ValidationResult[] combined = [.. actual.Results];
        _ = await Assert.That(combined).IsEquivalentTo([initial, first.Results.Single(), second.Results.Single()]);
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GivenResultsAreNullThenArgumentNullExceptionIsThrown(bool useCollection)
    {
        // Arrange
        var validatable = new StubValidatable();
        var context = new ValidationContext(validatable);
        IEnumerable<ValidationResult>? results = default;
        string expected = IncludeResultsRequired.Format(nameof(validatable), typeof(StubValidatable));

        // Act
        Action action = useCollection
            ? () => context.Include(nameof(validatable), results!, [validatable])
            : () => context.Include(nameof(validatable), results!, validatable);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(action, nameof(results), expected);
    }

    [Test]
    public async Task GivenValidatableIsNullThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var validatable = new StubValidatable();
        var context = new ValidationContext(validatable);
        IValidatableObject? target = default;
        string expected = IncludeValidatableRequired.Format(nameof(validatable), typeof(IValidatableObject));

        // Act
        Action action = () => context.Include(nameof(validatable), target!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(action, nameof(validatable), expected);
    }

    [Test]
    public async Task GivenValidatablesAreNullThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        IValidatableObject[] validatables = [new StubValidatable()];
        var context = new ValidationContext(validatables);
        IEnumerable<IValidatableObject>? targets = default;
        string expected = IncludeValidatablesRequired.Format(nameof(validatables), typeof(IValidatableObject));

        // Act
        Action action = () => context.Include(nameof(validatables), targets!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(action, nameof(validatables), expected);
    }

    [Test]
    public async Task GivenValidatableThenValidationResultsAreReturned()
    {
        // Arrange
        var validatable = new StubValidatable(new ValidationResult(FirstMessage));
        var context = new ValidationContext(validatable);

        // Act
        (IEnumerable<ValidationResult> Results, ValidationContext ValidationContext) actual = context.Include(
            nameof(validatable),
            validatable);

        // Assert
        _ = await Assert.That(actual.ValidationContext).IsSameReferenceAs(context);

        ValidationResult[] results = [.. actual.Results];
        _ = await Assert.That(results).IsEquivalentTo([validatable.Results.Single()]);
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GivenValidationContextIsNullThenArgumentNullExceptionIsThrown(bool useCollection)
    {
        // Arrange
        ValidationContext? validationContext = default;
        var validatable = new StubValidatable();
        string expected = IncludeValidationContextRequired.Format(nameof(validatable), typeof(StubValidatable));

        // Act
        Action action = useCollection
            ? () => validationContext!.Include(nameof(validatable), [validatable])
            : () => validationContext!.Include(nameof(validatable), validatable);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(action, nameof(validationContext), expected);
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GivenNullMemberNameThenArgumentNullExceptionIsThrown(bool useCollection)
    {
        // Arrange
        var validatable = new StubValidatable();
        var context = new ValidationContext(validatable);
        string? memberName = default;
        string expected = IncludeMemberNameRequired.Format(typeof(StubValidatable));

        // Act
        Action act = useCollection
            ? () => context.Include(memberName!, [validatable])
            : () => context.Include(memberName!, validatable);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(memberName), expected);
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GivenNullPredicateThenArgumentNullExceptionIsThrown(bool useCollection)
    {
        // Arrange
        var validatable = new StubValidatable();
        var context = new ValidationContext(validatable);
        Predicate<StubValidatable>? predicate = default;
        string expected = IncludePredicateRequired.Format(nameof(validatable), typeof(StubValidatable));

        // Act
        Action act = useCollection
            ? () => context.Include(nameof(validatable), predicate!, [validatable])
            : () => context.Include(nameof(validatable), predicate!, validatable);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(predicate), expected);
    }

    [Test]
    public async Task GivenNullCollectionEntryThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var context = new ValidationContext(new StubValidatable());
        IValidatableObject? validatable = default;
        IValidatableObject[] validatables = [validatable!];
        string expected = IncludeValidatableRequired.Format(nameof(validatables), typeof(IValidatableObject));

        // Act
        Action act = () => context.Include(nameof(validatables), validatables);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(validatable), expected);
    }

    private sealed class StubValidatable : IValidatableObject
    {
        public StubValidatable(params ValidationResult[] results)
        {
            Results = [.. results.DefaultIfEmpty(new(FirstMessage))];
        }

        public IReadOnlyCollection<ValidationResult> Results { get; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return Results;
        }
    }
}