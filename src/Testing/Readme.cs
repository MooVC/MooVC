namespace MooVC;

using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using static System.IO.Path;

internal static class Readme
{
    // Each example gets only its declared dependencies and the framework assemblies.
    private static readonly MetadataReference[] _framework = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(PathSeparator)
        .Where(path => GetFileName(path).StartsWith("System.", StringComparison.Ordinal) || GetFileName(path) == "netstandard.dll")
        .Select(path => MetadataReference.CreateFromFile(path))
        .ToArray();

    internal static CSharpCompilation Compile(string source, OutputKind kind, params Assembly[] dependencies)
    {
        return CSharpCompilation.Create(
            "ReadmeExample",
            [CSharpSyntaxTree.ParseText(source)],
            _framework.Concat(dependencies.Select(assembly => MetadataReference.CreateFromFile(assembly.Location))),
            new CSharpCompilationOptions(kind));
    }

    internal static async Task<Assembly> Emit(Compilation compilation)
    {
        using var stream = new MemoryStream();
        EmitResult result = compilation.Emit(stream);

        IEnumerable<Diagnostic> errors = result.Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
        _ = await Assert.That(string.Join(Environment.NewLine, errors)).IsEmpty();

        return Assembly.Load(stream.ToArray());
    }

    internal static string[] Examples(string heading, string language = "csharp", int level = 4)
    {
        return Section(heading, level)
            .Split($"```{language}\n")
            .Skip(1)
            .Select(block => block[..block.IndexOf("\n```", StringComparison.Ordinal)])
            .ToArray();
    }

    internal static Task<string> Run(string example, params Assembly[] dependencies)
    {
        return Run(Compile(example, OutputKind.ConsoleApplication, dependencies));
    }

    internal static async Task<string> Run(Compilation compilation)
    {
        Assembly program = await Emit(compilation);
        _ = program.EntryPoint!.Invoke(null, [Array.Empty<string>()]);

        return TestContext.Current!.Output.GetStandardOutput().ReplaceLineEndings("\n").TrimEnd('\n');
    }

    internal static string Section(string heading, int level = 4)
    {
        string prefix = new('#', level);
        using var reader = new StreamReader(typeof(Readme).Assembly.GetManifestResourceStream("README.md")!);

        return reader.ReadToEnd()
            .ReplaceLineEndings("\n")
            .Split($"\n{prefix} ")
            .Single(text => text.StartsWith(heading + "\n", StringComparison.Ordinal))
            .Split($"\n{prefix[1..]} ")[0];
    }
}