namespace MooVC.Syntax
{
    using System.Collections.Immutable;
    using Light.GuardClauses;
    using static MooVC.Syntax.SnippetExtensions_Resources;

    /// <summary>
    /// Provides methods for stacking snippets and converting them to XML attributes.
    /// </summary>
    public static partial class SnippetExtensions
    {
        /// <summary>
        /// Performs the stack operation for the syntax element.
        /// </summary>
        /// <param name="snippets">The snippets.</param>
        /// <param name="options">The options.</param>
        /// <returns>The snippet.</returns>
        public static Snippet Stack(this ImmutableArray<Snippet> snippets, Snippet.Options options)
        {
            _ = options.MustNotBeNull(message: OptionsRequired.Format(nameof(Snippet.Options), nameof(snippets)));
            _ = snippets.MustNotContainNull(message: StackSnippetsRequired);

            if (snippets.IsDefaultOrEmpty)
            {
                return Snippet.Empty;
            }

            if (snippets.Length == 1)
            {
                return snippets[0];
            }

            Snippet stacked = snippets[0];

            for (int index = 1; index < snippets.Length; index++)
            {
                stacked = snippets[index].Prepend(options, stacked);
            }

            return stacked;
        }
    }
}