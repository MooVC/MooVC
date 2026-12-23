namespace MooVC.Syntax.CSharp.UnionTests;

public sealed class WhenToStringIsCalled
{
    [Test]
    public async Task GivenNamedCasesThenDeclarationPreservesTheirOrder()
    {
        // Arrange
        Union subject = Type
            .New<Union>()
            .Named("Pet")
            .WithCases(Symbol.Undefined.Named("Dog"), Symbol.Undefined.Named("Cat"));

        // Act
        string result = subject.ToString();

        // Assert
        _ = await Assert.That(result).IsEqualTo("public partial union Pet(Dog, Cat);");
    }

    [Test]
    public async Task GivenNullableAndGenericCasesThenDeclarationPreservesTheirTypes()
    {
        // Arrange
        Union subject = Type.New<Union>().Named("Result").WithCases(typeof(int?), typeof(List<string>));

        // Act
        string result = subject.ToString();

        // Assert
        _ = await Assert.That(result).IsEqualTo("public partial union Result(int?, List<string>);");
    }

    [Test]
    public async Task GivenPartialUnionThatOnlyAddsMembersThenCaseListIsOmitted()
    {
        // Arrange
        Union subject = Type.New<Union>().Named("Result").Containing(Type.New<Record>().Named("Detail"));

        // Act
        string result = subject.ToString();

        // Assert
        const string Expected = """
            public partial union Result
            {
                public sealed partial record Detail;
            }
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenUndefinedUnionThenReturnsEmpty()
    {
        // Arrange
        Union subject = Union.Undefined;

        // Act
        string result = subject.ToString();

        // Assert
        _ = await Assert.That(result).IsEmpty();
    }
}