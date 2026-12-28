namespace MooVC.Syntax.CSharp
{
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.Linq;

    /// <summary>
    /// Provides snippet conversion helpers for <see cref="Attribute"/> values.
    /// </summary>
    public static partial class AttributeExtensions
    {
        private const string Separator = ", ";

        /// <summary>
        /// Creates a snippet representation of the C# member syntax.
        /// </summary>
        /// <param name="attributes">The attributes.</param>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        internal static Snippet ToSnippet(this ImmutableArray<Attribute> attributes, Attribute.Options options)
        {
            if (attributes.IsDefaultOrEmpty)
            {
                return Snippet.Empty;
            }

            IEnumerable<Attribute> ordered = attributes.OrderBy(attribute => attribute.Name);

            if (options.Format.IsInline && attributes.All(attribute => attribute.Condition.IsEmpty))
            {
                string content = string.Join(Separator, ordered.Select(attribute => attribute.ToSnippet(options).ToString()));

                return Snippet.From(options, $"[{content}]");
            }

            Snippet[] declarations = ordered
                .Select(attribute => RenderDeclaration(attribute, options))
                .ToArray();

            return Snippet.Empty.Combine(options, declarations);
        }

        private static Snippet RenderDeclaration(Attribute attribute, Attribute.Options options)
        {
            string declaration = $"[{attribute.ToSnippet(options)}]";

            return attribute.Condition.IsEmpty
                ? Snippet.From(options, declaration)
                : Snippet.From(options, $"#if {attribute.Condition}", declaration, "#endif");
        }
    }
}