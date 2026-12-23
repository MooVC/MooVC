namespace MooVC.Syntax.CSharp.UnionTests;

using static MooVC.Syntax.CSharp.Type_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenAttributedUnionNestedInAClassThenAttributesPrecedeTheDeclaration()
    {
        // Arrange
        Union pet = Type
            .New<Union>()
            .Named("Pet")
            .AttributedWith(typeof(ObsoleteAttribute))
            .WithCases(Symbol.Undefined.Named("Cat"), Symbol.Undefined.Named("Dog"));

        Class subject = Type.New<Class>().Named("Shelter").Containing(pet);

        // Act
        string result = subject.ToSnippet(Type.Options.Default);

        // Assert
        const string Expected = """
            public sealed partial class Shelter
            {
                [Obsolete]
                public partial union Pet(Cat, Dog);
            }
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenConstrainedGenericUnionThenConstraintsFollowImplementedInterfaces()
    {
        // Arrange
        Generic parameter = Generic.Undefined.Named("T").WithConstraints(Constraint.Unspecified.WithNature(Natures.Class));
        Symbol success = Symbol.Undefined.Named("Success").WithArguments(Symbol.Undefined.Named("T"));

        Union subject = Type
            .New<Union>()
            .Named(declaration => declaration.Named("Outcome").WithArguments(parameter))
            .WithCases(success, Symbol.Undefined.Named("Failure"))
            .Implements(Symbol.Undefined.Named("IOutcome"))
            .WithScope(Scopes.Internal)
            .IsReadOnly(true)
            .IsPartial(false);

        // Act
        string result = subject.ToSnippet(Type.Options.Default);

        // Assert
        const string Expected = """
            internal readonly union Outcome<T>(Success<T>, Failure)
                : IOutcome
                where T : class;
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenGlobalQualificationThenCasesTypeArgumentsAndInterfacesAreQualified()
    {
        // Arrange
        Symbol box = Symbol.Undefined.Named("Containers.Box").WithArguments(Symbol.Undefined.Named("Animals.Cat"));

        Union subject = Type
            .New<Union>()
            .Named("Package")
            .WithCases(box, typeof(int))
            .Implements(Symbol.Undefined.Named("Contracts.IPackage"));

        var options = Type.Options.Default
            .WithQualifications(qualifications => qualifications.WithFormat(Qualification.Options.Formats.Global));

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        const string Expected = """
            public partial union Package(global::Containers.Box<global::Animals.Cat>, int)
                : global::Contracts.IPackage;
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenIndirectDelegationThenBothConstructorsUseThisInitializers()
    {
        // Arrange
        Union subject = Type.New<Union>()
            .Named("Choice")
            .WithCases(typeof(int), typeof(string))
            .WithConstructors(constructor => constructor
                .WithArguments("1", "2")
                .WithBody("return;"))
            .WithConstructors(constructor => constructor
                .WithParameters((Name: "First", Type: typeof(int)), (Name: "Second", Type: typeof(int)))
                .WithArguments("first + second")
                .WithBody("return;"));

        // Act
        string result = subject.ToSnippet(Type.Options.Default);

        // Assert
        const string Expected = """
            public partial union Choice(int, string)
            {
                public Choice()
                    : this(1, 2)
                {
                    return;
                }

                public Choice(int first, int second)
                    : this(first + second)
                {
                    return;
                }
            }
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenOptionsNotProvidedThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Union subject = Union.Undefined;
        Type.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Type)));
    }

    [Test]
    public async Task GivenStaticConstructorThenItHasNoAccessModifierOrInitializer()
    {
        // Arrange
        Union subject = Type.New<Union>()
            .Named("Choice")
            .WithCases(typeof(int), typeof(string))
            .WithConstructors(constructor => constructor
                .WithScope(Scopes.Unspecified)
                .WithExtensibility(Modifiers.Static)
                .WithBody("return;"));

        // Act
        string result = subject.ToSnippet(Type.Options.Default);

        // Assert
        const string Expected = """
            public partial union Choice(int, string)
            {
                static Choice()
                {
                    return;
                }
            }
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }
}