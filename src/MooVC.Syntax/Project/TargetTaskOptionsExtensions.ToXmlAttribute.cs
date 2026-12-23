namespace MooVC.Syntax.Project
{
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Light.GuardClauses;
    using static MooVC.Syntax.Project.TargetTaskOptionsExtensions_Resources;

    /// <summary>
    /// Represents a MSBuild project attribute target task options extensions.
    /// </summary>
    internal static class TargetTaskOptionsExtensions
    {
        /// <summary>
        /// Creates XML attributes for the MSBuild project attribute.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The XML attributes.</returns>
        public static IEnumerable<XAttribute> ToXmlAttribute(this TargetTask.Options value)
        {
            _ = value.MustNotBeNull(message: XmlTaskOptionsRequired);

            if (value == TargetTask.Options.ErrorAndStop)
            {
                return XAttribute.EmptySequence;
            }

            return new XAttribute[]
            {
                new XAttribute("ContinueOnError", value.ToString()),
            };
        }
    }
}