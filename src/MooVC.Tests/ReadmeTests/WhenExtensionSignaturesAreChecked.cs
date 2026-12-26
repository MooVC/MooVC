namespace MooVC.ReadmeTests;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using MooVC.Collections.Generic;
using MooVC.Linq;

public sealed class WhenExtensionSignaturesAreChecked
{
    private const SymbolDisplayMemberOptions Members = SymbolDisplayMemberOptions.IncludeAccessibility
        | SymbolDisplayMemberOptions.IncludeModifiers
        | SymbolDisplayMemberOptions.IncludeType
        | SymbolDisplayMemberOptions.IncludeParameters;

    private const SymbolDisplayParameterOptions Parameters = SymbolDisplayParameterOptions.IncludeExtensionThis
        | SymbolDisplayParameterOptions.IncludeName
        | SymbolDisplayParameterOptions.IncludeType;

    private static readonly SymbolDisplayFormat _signature = new(
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
        memberOptions: Members,
        parameterOptions: Parameters,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes);

    [Test]
    [Arguments(typeof(IEnumerableExtensions), nameof(IEnumerableExtensions.WhereIf))]
    [Arguments(typeof(IEnumerableExtensions), nameof(IEnumerableExtensions.ForAll))]
    [Arguments(typeof(IEnumerableExtensions), nameof(IEnumerableExtensions.Combine))]
    [Arguments(typeof(IEnumerableExtensions), nameof(IEnumerableExtensions.ToIndex))]
    [Arguments(typeof(ICollectionExtensions), nameof(ICollectionExtensions.AddRange))]
    [Arguments(typeof(ICollectionExtensions), nameof(ICollectionExtensions.Replace))]
    public async Task GivenSignatureThenMatchesPublicOverloads(Type extensions, string method)
    {
        // Arrange
        // The README annotates nullable sequences even where the library has nullable annotations disabled.
        string[] expected = Readme.Examples(method)[0]
            .Replace(">?", ">", StringComparison.Ordinal)
            .Split("\n\n")
            .Select(signature => SyntaxFactory.ParseMemberDeclaration(signature + ";")!.NormalizeWhitespace().ToString())
            .Order(StringComparer.Ordinal)
            .ToArray();
        CSharpCompilation compilation = Readme.Compile(string.Empty, OutputKind.DynamicallyLinkedLibrary, extensions.Assembly);
        INamedTypeSymbol type = compilation.GetTypeByMetadataName(extensions.FullName!)!;

        // Act
        string[] actual = type.GetMembers(method)
            .OfType<IMethodSymbol>()
            .Where(member => member.DeclaredAccessibility == Accessibility.Public)
            .Select(member => member.ToDisplayString(_signature) + ";")
            .Order(StringComparer.Ordinal)
            .ToArray();

        // Assert
        _ = await Assert.That(actual).IsEquivalentTo(expected);
    }
}