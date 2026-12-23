namespace MooVC.Syntax
{
    using System;
    using Light.GuardClauses;
    using static MooVC.Syntax.IdentifierExtensions_Resources;

    internal static partial class IdentifierExtensions
    {
        /// <summary>
        /// Creates an XML element name for the syntax element.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The XML element name.</returns>
        public static string ToXmlElementName(this Identifier value)
        {
            _ = value.MustNotBeNull(message: XmlIdentifierRequired);

            if (value.IsUnnamed)
            {
                throw new NotSupportedException(XmlElementNameUnnamed);
            }

            return value.ToSnippet(Identifier.Options.Pascal).ToString();
        }
    }
}