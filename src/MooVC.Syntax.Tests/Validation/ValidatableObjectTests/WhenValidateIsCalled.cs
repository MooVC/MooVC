namespace MooVC.Syntax.Validation.ValidatableObjectTests;

using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Resources;

public sealed class WhenValidateIsCalled
{
    public static IEnumerable<(Type Type, string ExpectedMessage)> Validators()
    {
        Assembly[] assemblies = [typeof(Snippet).Assembly, typeof(CSharp.Definition).Assembly];

        foreach (Assembly assembly in assemblies)
        {
            IEnumerable<Type> validators = assembly.GetExportedTypes()
                .Where(type => !type.IsAbstract && type.IsAssignableTo(typeof(IValidatableObject)));

            foreach (Type validator in validators)
            {
                yield return (validator, GetExpectedMessage(validator));
            }
        }
    }

    [Test]
    [MethodDataSource(nameof(Validators))]
    public async Task GivenANullContextThenValidationFailsBeforeEnumeration(Type type, string expectedMessage)
    {
        // Arrange
        FieldInfo field = type.GetFields(BindingFlags.Static | BindingFlags.Public)
            .First(candidate => candidate.FieldType == type && candidate.IsInitOnly);
        var subject = (IValidatableObject)field.GetValue(null)!;
        ValidationContext? validationContext = default;

        // Act
        Action act = () => subject.Validate(validationContext!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(validationContext), expectedMessage);
    }

    private static string GetExpectedMessage(Type validator)
    {
        // Class delegates its context check to Reference.Validate.
        Type owner = validator == typeof(CSharp.Class)
            ? typeof(CSharp.Reference)
            : validator.GetInterfaceMap(typeof(IValidatableObject)).TargetMethods.Single().DeclaringType!;

        while (owner.DeclaringType is Type outer)
        {
            owner = outer;
        }

        var resources = new ResourceManager($"{owner.FullName}.Resources", owner.Assembly);

        return resources.GetString(nameof(Snippet_Resources.ValidateContextRequired), CultureInfo.CurrentUICulture)!;
    }
}