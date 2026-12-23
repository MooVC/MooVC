namespace MooVC.Syntax.CSharp.AttributeTests;

using System.Globalization;
using System.Resources;
using static MooVC.Syntax.CSharp.Attribute_Resources;
using Type = System.Type;

public sealed class WhenImplicitOperatorFromTypeIsCalled
{
    [Test]
    public async Task GivenANonAttributeTypeThenArgumentExceptionIsThrown()
    {
        // Arrange
        Type type = typeof(string);

        // Act
        Action act = () => _ = (Attribute)type;

        // Assert
        await GuardAssert.Throws<ArgumentException>(act, nameof(type), AttributeTypeInvalid.Format(type));
    }

    [Test]
    public async Task GivenANullTypeThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        const string ParameterName = "from";
        Type? type = default;
        var resources = new ResourceManager("MooVC.Syntax.Validation.ObjectExtensions.Resources", typeof(Snippet).Assembly);
        string template = resources.GetString("ConversionSourceRequired", CultureInfo.CurrentUICulture)!;
        string expectedMessage = template.Format(typeof(Type), typeof(Attribute));

        // Act
        Action act = () => _ = (Attribute)type!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, ParameterName, expectedMessage);
    }
}