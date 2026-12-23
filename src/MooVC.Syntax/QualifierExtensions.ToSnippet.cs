namespace MooVC.Syntax
{
    using System.Collections.Immutable;
    using System.Linq;
    using Light.GuardClauses;
    using static MooVC.Syntax.QualifierExtensions_Resources;

    /// <summary>
    /// Renders qualifiers as snippets and XML attributes.
    /// </summary>
    internal static partial class QualifierExtensions
    {
        /// <summary>
        /// Creates a snippet representation of the syntax element.
        /// </summary>
        /// <param name="usings">The usings.</param>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        public static Snippet ToSnippet(this ImmutableArray<Qualifier> usings, Snippet.Options options)
        {
            _ = options.MustNotBeNull(message: RenderOptionsRequired);
            _ = usings.MustNotContainNull(message: RenderUsingsRequired);

            if (usings.IsDefaultOrEmpty)
            {
                return Snippet.Empty;
            }

            return usings
                .OrderBy(@using => @using)
                .Select(@using => @using.ToSnippet(options))
                .ToImmutableArray()
                .Stack(options);
        }
    }
}