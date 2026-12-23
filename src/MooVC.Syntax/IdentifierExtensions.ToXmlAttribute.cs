namespace MooVC.Syntax
{
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Light.GuardClauses;
    using static MooVC.Syntax.IdentifierExtensions_Resources;

    /// <summary>
    /// Converts identifiers to XML attributes and element names.
    /// </summary>
    internal static partial class IdentifierExtensions
    {
        /// <summary>
        /// Creates XML attributes for the syntax element.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="name">The name.</param>
        /// <returns>The XML attributes.</returns>
        public static IEnumerable<XAttribute> ToXmlAttribute(this Identifier value, string name)
        {
            _ = value.MustNotBeNull(message: XmlIdentifierRequired);
            _ = name.MustNotBeNullOrWhiteSpace(message: XmlAttributeNameRequired);

            if (value.IsUnnamed)
            {
                return XAttribute.EmptySequence;
            }

            return new XAttribute[]
            {
                new XAttribute(name, value.ToSnippet(Identifier.Options.Pascal).ToString()),
            };
        }
    }
}