namespace MooVC.Syntax.CSharp.ConstructorTests;

using MooVC.Syntax.CSharp.ParameterTests;
using static MooVC.Syntax.CSharp.Constructor_Resources;
using ClrType = System.Type;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenArgumentsThenTheInitializerDefaultsToBase()
    {
        // Arrange
        Constructor subject = ConstructorTestsData.Create().WithArguments("1", "2");
        Type type = ConstructorTestsData.CreateType();

        // Act
        string result = subject.ToSnippet(Type.Options.Default, type);

        // Assert
        const string Expected = """
            public Widget()
                : base(1, 2)
            {
                Initialize();
            }
            """;

        _ = await Assert.That(subject.Initializer.IsAutomatic).IsTrue();
        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenBodyThenBlockIsRendered()
    {
        // Arrange
        Parameter[] parameters =
        [
            ParameterTestsData.Create(),
        ];

        Constructor subject = ConstructorTestsData.Create(
            body: Snippet.From("Initialize();"),
            parameters: [.. parameters]);

        Type type = ConstructorTestsData.CreateType();

        // Act
        string representation = subject.ToSnippet(Type.Options.Default, type);

        // Assert
        string expected = """
            public Widget(Version value)
            {
                Initialize();
            }
            """;

        _ = await Assert.That(representation).IsEqualTo(expected);
    }

    [Test]
    [Arguments(false, "base")]
    [Arguments(true, "this")]
    public async Task GivenAnExplicitInitializerWithoutArgumentsThenEmptyParenthesesAreRendered(bool useThis, string keyword)
    {
        // Arrange
        Constructor.Initializers initializer = useThis ? Constructor.Initializers.This : Constructor.Initializers.Base;
        Constructor subject = ConstructorTestsData.Create(parameters: [ParameterTestsData.Create()])
            .WithInitializer(initializer);
        Type type = ConstructorTestsData.CreateType();

        // Act
        string result = subject.ToSnippet(Type.Options.Default, type);

        // Assert
        string expected = $$"""
            public Widget(Version value)
                : {{keyword}}()
            {
                Initialize();
            }
            """;

        _ = await Assert.That(subject.Initializer.IsBase).IsEqualTo(!useThis);
        _ = await Assert.That(subject.Arguments).IsEmpty();
        _ = await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenAnExplicitThisInitializerThenLiteralArgumentTextIsPreserved()
    {
        // Arrange
        Constructor subject = Constructor.Undefined
            .WithInitializer(Constructor.Initializers.This)
            .WithArguments("\"text : base(value)\"", "default(int)");
        Type type = ConstructorTestsData.CreateType();

        // Act
        string result = subject.ToSnippet(Type.Options.Default, type);

        // Assert
        const string Expected = """
            public Widget()
                : this("text : base(value)", default(int))
            {
            }
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenAnEmptyWarningIdentifierThenNoWarningsAreDisabled()
    {
        // Arrange
        Constructor original = ConstructorTestsData.Create();
        Constructor subject = original.SuppressWarnings(Snippet.Empty);
        Type type = ConstructorTestsData.CreateType();

        // Act
        string result = subject.ToSnippet(Type.Options.Default, type);

        // Assert
        string expected = original.ToSnippet(Type.Options.Default, type);

        _ = await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenGlobalQualificationThenADelegatingConstructorQualifiesTheDeclaringType()
    {
        // Arrange
        Constructor subject = ConstructorTestsData.Create(
            parameters:
            [
                ParameterTestsData.Create(name: "Name", type: typeof(string)),
                ParameterTestsData.Create(name: "DeclaringType", type: typeof(ClrType)),
            ])
            .WithInitializer(Constructor.Initializers.This)
            .WithArguments("name");
        Type type = ConstructorTestsData.CreateType();
        Type.Options options = Type.Options.Default
            .WithQualifications(qualifications => qualifications.WithFormat(Qualification.Options.Formats.Global));

        // Act
        string result = subject.ToSnippet(options, type);

        // Assert
        const string Expected = """
            public Widget(string name, global::System.Type declaringType)
                : this(name)
            {
                Initialize();
            }
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenFullQualificationThenGenericArgumentsAndArrayTypesAreQualified()
    {
        // Arrange
        Parameter parameter = ParameterTestsData.Create(name: "SupportedVersions", type: typeof(List<Version>[]));
        Constructor subject = ConstructorTestsData.Create(parameters: [parameter]);
        Type type = ConstructorTestsData.CreateType();
        Type.Options options = Type.Options.Default
            .WithQualifications(qualifications => qualifications.WithFormat(Qualification.Options.Formats.Full));

        // Act
        string result = subject.ToSnippet(options, type);

        // Assert
        const string Expected = """
            public Widget(System.Collections.Generic.List<System.Version>[] supportedVersions)
            {
                Initialize();
            }
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenNoneThenTheInitializerIsOmittedEvenWithArguments()
    {
        // Arrange
        Constructor original = ConstructorTestsData.Create().WithArguments("1");
        Constructor subject = original.WithInitializer(Constructor.Initializers.None);
        Type type = ConstructorTestsData.CreateType();

        // Act
        string result = subject.ToSnippet(Type.Options.Default, type);

        // Assert
        const string Expected = """
            public Widget()
            {
                Initialize();
            }
            """;

        _ = await Assert.That(original.Initializer.IsAutomatic).IsTrue();
        _ = await Assert.That(subject.Arguments).IsEqualTo(original.Arguments);
        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenNullConstructThenThrows()
    {
        // Arrange
        Constructor subject = ConstructorTestsData.Create();
        Type? type = default;

        // Act
        Action act = () => _ = subject.ToSnippet(Type.Options.Default, type!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(type),
            ToStringTypeRequired.Format(nameof(Type), nameof(Constructor)));
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Constructor subject = ConstructorTestsData.Create();
        Type type = ConstructorTestsData.CreateType();
        Type.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!, type);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Constructor)));
    }

    [Test]
    public async Task GivenUndefinedConstructorThenEmptyReturned()
    {
        // Arrange
        Constructor subject = Constructor.Undefined;
        Type type = ConstructorTestsData.CreateType();

        // Act
        string result = subject.ToSnippet(Type.Options.Default, type);

        // Assert
        _ = await Assert.That(result).IsEmpty();
    }
}