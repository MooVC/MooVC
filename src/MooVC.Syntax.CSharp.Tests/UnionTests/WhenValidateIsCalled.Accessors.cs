namespace MooVC.Syntax.CSharp.UnionTests;

using System.ComponentModel.DataAnnotations;
using static MooVC.Syntax.CSharp.Union_Resources;

public sealed partial class WhenValidateIsCalled
{
    [Test]
    public async Task GivenExplicitInterfaceMembersNamedValueThenNoValidationErrorsAreReturned()
    {
        // Arrange
        const string Reserved = "Value";
        Symbol provider = Symbol.Undefined.Named("IValueProvider");
        Symbol source = Symbol.Undefined.Named("IValueSource");

        Union subject = Create()
            .Implements(provider, source)
            .WithMethods(method => method
                .Named(Reserved)
                .WithExplicitInterface(provider)
                .Returns(Result.Void.OfType(typeof(object)))
                .WithBody("return Value;"))
            .WithProperties(property => property
                .Named(Reserved)
                .WithExplicitInterface(source)
                .OfType(typeof(object))
                .WithBehaviours(behaviours => behaviours
                    .WithGet("Value;")
                    .WithSet(setter => setter.WithMode(Property.Methods.Setter.Modes.ReadOnly))));

        // Act
        IEnumerable<ValidationResult> results = subject.Validate(new(subject));

        // Assert
        _ = await Assert.That(results).IsEmpty();
    }

    [Test]
    [Arguments(nameof(Event.Methods.Add))]
    [Arguments(nameof(Event.Methods.Remove))]
    public async Task GivenInstanceEventMissingOneAccessorBodyThenValidationErrorIsReturned(string missingAccessor)
    {
        // Arrange
        Event.Methods behaviours = missingAccessor == nameof(Event.Methods.Add)
            ? Event.Methods.Default.WithRemove("Notifications.Changed -= value;")
            : Event.Methods.Default.WithAdd("Notifications.Changed += value;");

        Union subject = Create().WithEvents(@event => @event
            .Named("Changed")
            .WithHandler(typeof(EventHandler))
            .WithBehaviours(behaviours));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Events), ValidateEventsInvalid);
    }

    [Test]
    [Arguments(nameof(Property.Methods.Get))]
    [Arguments(nameof(Property.Methods.Set))]
    public async Task GivenInstancePropertyMissingOneAccessorBodyThenValidationErrorIsReturned(string missingAccessor)
    {
        // Arrange
        Property.Methods behaviours = missingAccessor == nameof(Property.Methods.Get)
            ? Property.Methods.Default.WithSet(setter => setter.WithMode(Property.Methods.Setter.Modes.ReadOnly))
            : Property.Methods.Default
                .WithGet("Settings.Limit;")
                .WithSet(setter => setter.WithMode(Property.Methods.Setter.Modes.Set));

        Union subject = Create().WithProperties(property => property
            .Named("Limit")
            .OfType(typeof(int))
            .WithBehaviours(behaviours));

        // Act
        ValidationResult[] results = [.. subject.Validate(new(subject))];

        // Assert
        await AssertError(results, nameof(Union.Properties), ValidatePropertiesInvalid);
    }

    [Test]
    public async Task GivenWriteOnlyInstancePropertyWithSetterBodyThenNoValidationErrorsAreReturned()
    {
        // Arrange
        Union subject = Create().WithProperties(property => property
            .Named("Limit")
            .OfType(typeof(int))
            .WithBehaviours(behaviours => behaviours
                .HasGetter(false)
                .WithSet(setter => setter
                    .WithMode(Property.Methods.Setter.Modes.Set)
                    .WithBehaviour("Settings.Limit = value;"))));

        // Act
        IEnumerable<ValidationResult> results = subject.Validate(new(subject));

        // Assert
        _ = await Assert.That(results).IsEmpty();
    }
}