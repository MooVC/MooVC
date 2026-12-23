namespace MooVC.Paging.Serialization.PageConverterTests;

using System.Reflection;
using System.Text.Json;
using static MooVC.Paging.Serialization.PageConverter_Resources;

public sealed class WhenGetValueIsCalled
{
    [Test]
    public async Task GivenAMissingPropertyThenTheExceptionIdentifiesThePropertyAndPageType()
    {
        // Arrange
        const string Key = "MissingProperty";
        var page = new Page<int>(default, []);
        Type type = page.GetType();

        // Write only requests properties known to exist on a sealed page type.
        MethodInfo method = typeof(PageConverter).GetMethod("GetValue", BindingFlags.Static | BindingFlags.NonPublic)!;
        var getValue = method.MakeGenericMethod(typeof(Directive)).CreateDelegate<Func<string, Type, object, Directive>>();

        // Act
        Action act = () => _ = getValue(Key, type, page);

        // Assert
        JsonException exception = await Assert.That(act).ThrowsExactly<JsonException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(GetValueFailure.Format(Key, type));
    }
}