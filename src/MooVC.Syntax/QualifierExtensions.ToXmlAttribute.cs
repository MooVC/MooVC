namespace MooVC.Syntax
{
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Light.GuardClauses;
    using static MooVC.Syntax.QualifierExtensions_Resources;

    internal static partial class QualifierExtensions
    {
        /// <summary>
        /// Creates XML attributes for the syntax element.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="name">The name.</param>
        /// <returns>The XML attributes.</returns>
        public static IEnumerable<XAttribute> ToXmlAttribute(this Qualifier value, string name)
        {
            _ = value.MustNotBeNull(message: XmlQualifierRequired);
            _ = name.MustNotBeNullOrWhiteSpace(message: XmlAttributeNameRequired);

            if (value.IsUnqualified)
            {
                return XAttribute.EmptySequence;
            }

            return new XAttribute[]
            {
                new XAttribute(name, value.ToString()),
            };
        }
    }
}