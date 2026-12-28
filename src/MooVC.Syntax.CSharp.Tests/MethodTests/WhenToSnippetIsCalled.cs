namespace MooVC.Syntax.CSharp.MethodTests;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenAttributesAndNoBodyThenAttributesAreRendered()
    {
        // Arrange
        Method subject = MethodTestsData.Create(body: Snippet.Empty);

        subject.Attributes =
        [
            new Attribute { Name = new Symbol { Name = "MarkerAttribute" } },
        ];

        // Act
        string representation = subject.ToSnippet(Method.Options.Default);

        // Assert
        string expected = """
            [Marker]
            public string Perform(int value);
            """;

        _ = await Assert.That(representation).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenBodyWhenAsynchronousThenBlockIsRendered()
    {
        // Arrange
        Method subject = MethodTestsData
            .Create(body: Snippet.From("return await value;"))
            .Returns(result => result
                .As(typeof(Task))
                .WithMode(Result.Modes.Asynchronous));

        // Act
        string representation = subject.ToSnippet(Method.Options.Default);

        // Assert
        string expected = """
            public async Task<string> Perform(int value)
            {
                return await value;
            }
            """;

        _ = await Assert.That(representation).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenBodyWhenSynchronousThenBlockIsRendered()
    {
        // Arrange
        Method subject = MethodTestsData.Create(body: Snippet.From("return value;"));

        // Act
        string representation = subject.ToSnippet(Method.Options.Default);

        // Assert
        string expected = """
            public string Perform(int value)
            {
                return value;
            }
            """;

        _ = await Assert.That(representation).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenExplicitInterfaceThenQualifiedMethodHasNoAccessibilityModifier()
    {
        // Arrange
        Method subject = MethodTestsData.Create(body: Snippet.From("return value;"))
            .WithExplicitInterface(Symbol.Undefined.Named(("IContract", "Example")));

        Method.Options options = Method.Options.Default
            .WithQualifications(qualifications => qualifications.WithFormat(Qualification.Options.Formats.Global));

        // Act
        string representation = subject.ToSnippet(options);

        // Assert
        const string expected = """
            string global::Example.IContract.Perform(int value)
            {
                return value;
            }
            """;

        _ = await Assert.That(representation).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenConditionalAndUnconditionalAttributesThenOnlyTheConditionalAttributeIsGuarded()
    {
        // Arrange
        Attribute marker = Symbol.Undefined.Named("MarkerAttribute");
        Method subject = MethodTestsData.Create(body: Snippet.Empty)
            .AttributedWith(typeof(ObsoleteAttribute), marker.WithCondition("DEBUG && TRACE"));

        // Act
        string result = subject.ToSnippet(Method.Options.Default);

        // Assert
        const string Expected = """
            #if DEBUG && TRACE
            [Marker]
            #endif
            [Obsolete]
            public string Perform(int value);
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenConditionalParameterAttributeThenDirectivesStartOnSeparateLines()
    {
        // Arrange
        Attribute marker = Symbol.Undefined.Named("MarkerAttribute");
        Parameter parameter = Parameter.Undefined.Named("Value").OfType(typeof(int))
            .AttributedWith(marker.WithCondition("DEBUG"));
        Method subject = MethodTestsData.Create(parameters: [parameter], body: Snippet.Empty);

        // Act
        string result = subject.ToSnippet(Method.Options.Default);

        // Assert
        const string Expected = """
            public string Perform(
            #if DEBUG
            [Marker]
            #endif
            int value);
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenConstrainedAndUnconstrainedParametersThenEachWhereClauseIsOnItsOwnLine()
    {
        // Arrange
        Declaration declaration = ((Declaration)MethodTestsData.DefaultName).WithArguments(
            Generic.Undefined.Named("TInput").WithConstraints(Constraint.Unspecified.WithNature(Natures.Class).WithNew(New.Required)),
            Generic.Undefined.Named("TContext"),
            Generic.Undefined.Named("TResult").WithConstraints(Constraint.Unspecified.WithNature(Natures.Struct)));
        Method subject = MethodTestsData.Create(name: declaration, body: Snippet.From("return value.ToString();"));

        // Act
        string representation = subject.ToSnippet(Method.Options.Default);

        // Assert
        const string Expected = """
            public string Perform<TInput, TContext, TResult>(int value)
                where TInput : class, new()
                where TResult : struct
            {
                return value.ToString();
            }
            """;

        _ = await Assert.That(representation).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenGenericConstraintsThenWhereClauseIsIncluded()
    {
        // Arrange
        var constraints = new Constraint
        {
            Nature = Natures.Class,
            New = New.Required,
        };

        var generic = new Generic
        {
            Name = "T",
            Constraints = [constraints],
        };

        var declaration = new Declaration
        {
            Name = "Perform",
            Arguments = [generic],
        };

        Method subject = MethodTestsData.Create(name: declaration, body: Snippet.Empty);

        // Act
        string representation = subject.ToSnippet(Method.Options.Default);

        // Assert
        _ = await Assert.That(representation).Contains("Perform<T>");
        _ = await Assert.That(representation).Contains("where T : class, new()");
    }

    [Test]
    public async Task GivenStructConstraintThenWhereClauseIncludesGenericParameter()
    {
        // Arrange
        var constraints = new Constraint
        {
            Nature = Natures.Struct,
        };

        var generic = new Generic
        {
            Name = "T",
            Constraints = [constraints],
        };

        var declaration = new Declaration
        {
            Name = "Perform",
            Arguments = [generic],
        };

        Method subject = MethodTestsData.Create(name: declaration, body: Snippet.Empty);

        // Act
        string representation = subject.ToSnippet(Method.Options.Default);

        // Assert
        _ = await Assert.That(representation).Contains("where T : struct");
    }

    [Test]
    public async Task GivenLambdaInlineThenBodyIsRenderedInline()
    {
        // Arrange
        Method subject = MethodTestsData.Create(body: Snippet.From("return value;"));

        Method.Options options = Method.Options.Default
            .WithSnippets(snippets => snippets
                .WithBlock(block => block
                    .WithInline(Snippet.Options.Blocks.Styles.Lambda)));

        // Act
        string representation = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(representation).IsEqualTo("public string Perform(int value) => return value;");
    }

    [Test]
    public async Task GivenSingleLineBracesThenBodyIsRenderedInline()
    {
        // Arrange
        Method subject = MethodTestsData.Create(body: Snippet.From("return value;"));

        Method.Options options = Method.Options.Default
            .WithSnippets(snippets => snippets
                .WithBlock(block => block
                    .WithInline(Snippet.Options.Blocks.Styles.SingleLine)));

        // Act
        string representation = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(representation).IsEqualTo("public string Perform(int value) { return value; }");
    }
}