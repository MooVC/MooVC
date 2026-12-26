namespace MooVC.Syntax.CSharp.ReadmeTests;

using System.Collections.Immutable;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using ClrType = System.Type;

public sealed class WhenSyntaxExamplesAreRun
{
    private const string GeneratorHeading = "Use MooVC in a Roslyn source generator";
    private const string ProjectHeading = "Generate a project file";
    private const string RecordHeading = "Generate a C# record";

    [Test]
    public async Task GivenRecordThenProducesDocumentedSource()
    {
        // Arrange
        string[] examples = Readme.Examples(RecordHeading);

        // Act
        string source = await Run(examples[0]);

        // Assert
        _ = await Assert.That(source).IsEqualTo(examples[1]);
        _ = await Readme.Emit(Readme.Compile(source, OutputKind.DynamicallyLinkedLibrary));
    }

    [Test]
    public async Task GivenRecordWhenValidatedThenReturnsNoErrors()
    {
        // Arrange
        string validation = Readme.Section(RecordHeading)
            .Split('`')
            .Single(expression => expression.StartsWith("orderPlaced.", StringComparison.Ordinal));
        string program = WithRecord($"foreach (var error in {validation}) Console.WriteLine(error);");

        // Act
        string errors = await Run(program);

        // Assert
        _ = await Assert.That(errors).IsEmpty();
    }

    [Test]
    public async Task GivenRecordWhenUsingBlockOptionsThenProducesBlockScopedNamespace()
    {
        // Arrange
        string program = WithRecord(Readme.Examples(RecordHeading)[2]);
        const string Expected = """
            namespace Orders.Events
            {
                using System;

                public sealed record OrderPlaced(Guid OrderId, decimal Total);
            }
            """;

        // Act
        string source = await Run(program);

        // Assert
        _ = await Assert.That(source).IsEqualTo(Expected.ReplaceLineEndings("\n"));
    }

    [Test]
    public async Task GivenProjectThenProducesDocumentedProjectFile()
    {
        // Arrange
        string program = Readme.Examples(ProjectHeading).Single();
        string expected = Readme.Examples(ProjectHeading, "xml").Single();

        // Act
        string project = await Run(program);

        // Assert
        _ = await Assert.That(project).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenGeneratorProjectsThenShopReferencesGeneratorAsAnalyzer()
    {
        // Arrange
        string[] examples = Readme.Examples(GeneratorHeading, "xml");

        // Act
        var generator = XDocument.Parse(examples[0]);
        var shop = XDocument.Parse(examples[1]);
        string?[] packages = generator.Descendants("PackageReference")
            .Select(package => package.Attribute("Include")?.Value)
            .ToArray();
        XElement reference = shop.Descendants("ProjectReference").Single();

        // Assert
        _ = await Assert.That(packages).Contains("Microsoft.CodeAnalysis.CSharp");
        _ = await Assert.That(packages).Contains("MooVC.Syntax.CSharp");
        _ = await Assert.That(generator.Descendants("TargetFramework").Single().Value).IsEqualTo("netstandard2.0");
        _ = await Assert.That(generator.Descendants("CopyLocalLockFileAssemblies").Single().Value).IsEqualTo("true");
        _ = await Assert.That(generator.Descendants("TargetPathWithTargetPlatformMoniker").Single().Attribute("Include")?.Value)
            .IsEqualTo("@(ReferenceCopyLocalPaths)");
        _ = await Assert.That(shop.Descendants("OutputType").Single().Value).IsEqualTo("Exe");
        _ = await Assert.That(reference.Attribute("Include")?.Value).IsEqualTo("../Orders.Generator/Orders.Generator.csproj");
        _ = await Assert.That(reference.Attribute("OutputItemType")?.Value).IsEqualTo("Analyzer");
        _ = await Assert.That(reference.Attribute("ReferenceOutputAssembly")?.Value).IsEqualTo("false");
    }

    [Test]
    public async Task GivenSourceGeneratorThenShopUsesGeneratedRecord()
    {
        // Arrange
        string[] examples = Readme.Examples(GeneratorHeading);
        IIncrementalGenerator generator = await CreateGenerator(examples[0]);
        AnalyzerConfigOptionsProvider options = Substitute.For<AnalyzerConfigOptionsProvider>();
        _ = options.GlobalOptions.TryGetValue("build_property.RootNamespace", out Arg.Any<string?>())
            .Returns(call =>
            {
                call[1] = "Shop";
                return true;
            });

        GeneratorDriver driver = CSharpGeneratorDriver.Create([generator.AsSourceGenerator()], optionsProvider: options);
        CSharpCompilation shop = Readme.Compile(examples[1], OutputKind.ConsoleApplication);
        const string Expected = """
            namespace Shop.Events;

            public sealed record OrderPlaced(global::System.Guid OrderId, decimal Total);
            """;

        // Act
        driver = driver.RunGeneratorsAndUpdateCompilation(shop, out Compilation result, out ImmutableArray<Diagnostic> diagnostics);

        // Assert
        _ = await Assert.That(diagnostics).IsEmpty();
        GeneratedSourceResult generated = driver.GetRunResult().Results.Single().GeneratedSources.Single();
        _ = await Assert.That(generated.HintName).IsEqualTo("OrderPlaced.g.cs");
        _ = await Assert.That(generated.SourceText.ToString().ReplaceLineEndings("\n")).IsEqualTo(Expected.ReplaceLineEndings("\n"));
        _ = await Assert.That(await Readme.Run(result)).IsEqualTo("42");
    }

    [Test]
    public async Task GivenSourceGeneratorWhenRootNamespaceIsMissingThenUsesOrders()
    {
        // Arrange
        IIncrementalGenerator generator = await CreateGenerator(Readme.Examples(GeneratorHeading)[0]);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);
        CSharpCompilation library = Readme.Compile(string.Empty, OutputKind.DynamicallyLinkedLibrary);

        // Act
        _ = driver.RunGeneratorsAndUpdateCompilation(library, out Compilation result, out ImmutableArray<Diagnostic> diagnostics);

        // Assert
        _ = await Assert.That(diagnostics).IsEmpty();
        _ = await Assert.That(result.GetTypeByMetadataName("Orders.Events.OrderPlaced")).IsNotNull();
    }

    private static async Task<IIncrementalGenerator> CreateGenerator(string source)
    {
        CSharpCompilation compilation = Readme.Compile(
            source,
            OutputKind.DynamicallyLinkedLibrary,
            typeof(Builder).Assembly,
            typeof(Definition).Assembly,
            typeof(IIncrementalGenerator).Assembly);
        Assembly assembly = await Readme.Emit(compilation);
        ClrType type = assembly.GetExportedTypes()
            .Single(candidate => candidate.GetCustomAttribute<GeneratorAttribute>()?.Languages.Contains(LanguageNames.CSharp) == true);

        return (IIncrementalGenerator)Activator.CreateInstance(type)!;
    }

    private static Task<string> Run(string example)
    {
        return Readme.Run(example, typeof(Builder).Assembly, typeof(Definition).Assembly);
    }

    private static string WithRecord(string statement)
    {
        // The README asks readers to replace the last line of the record example.
        string program = Readme.Examples(RecordHeading)[0];
        return program[..(program.LastIndexOf('\n') + 1)] + statement;
    }
}