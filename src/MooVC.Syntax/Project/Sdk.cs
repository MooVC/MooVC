namespace MooVC.Syntax.Project
{
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using System.Xml.Linq;
    using Fluentify;
    using Light.GuardClauses;
    using MooVC.Syntax;
    using MooVC.Syntax.Validation;
    using Valuify;
    using static MooVC.Syntax.Project.Sdk_Resources;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents a MSBuild project attribute sdk.
    /// </summary>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Sdk
        : IProduceXml,
          IValidatableObject
    {
        /// <summary>
        /// Gets the unspecified instance.
        /// </summary>
        public static readonly Sdk Unspecified = new Sdk();

        /// <summary>
        /// Initializes a new instance of the Sdk class.
        /// </summary>
        internal Sdk()
        {
        }

        /// <summary>
        /// Gets a value indicating whether the Sdk is unspecified.
        /// </summary>
        /// <value>A value indicating whether the Sdk is unspecified.</value>
        [Ignore]
        public bool IsUnspecified => this == Unspecified;

        /// <summary>
        /// Gets the minimum version on the Sdk.
        /// </summary>
        /// <value>The minimum version.</value>
        public Snippet MinimumVersion { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Gets the name on the Sdk.
        /// </summary>
        /// <value>The name.</value>
        [Descriptor("Named")]
        public Qualifier Name { get; internal set; } = Qualifier.Unqualified;

        /// <summary>
        /// Gets the version on the Sdk.
        /// </summary>
        /// <value>The version.</value>
        public Snippet Version { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Performs the to fragments operation for the MSBuild project attribute.
        /// </summary>
        /// <returns>The immutable array x element.</returns>
        public ImmutableArray<XElement> ToFragments()
        {
            if (IsUnspecified)
            {
                return ImmutableArray<XElement>.Empty;
            }

            return ImmutableArray.Create(new XElement(
                nameof(Sdk),
                Name.ToXmlAttribute(nameof(Name))
                .And(Version.ToXmlAttribute(nameof(Version))
                .And(MinimumVersion.ToXmlAttribute(nameof(MinimumVersion))))));
        }

        /// <summary>
        /// Returns the string representation of the Sdk.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            if (IsUnspecified)
            {
                return string.Empty;
            }

            return ToFragments().Merge();
        }

        /// <summary>
        /// Validates the Sdk.
        /// </summary>
        /// <remarks>Required members include: MinimumVersion, Name, Version.</remarks>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUnspecified)
            {
                return Enumerable.Empty<ValidationResult>();
            }

            return validationContext
                .Include(nameof(MinimumVersion), _ => !MinimumVersion.IsMultiLine, MinimumVersion)
                .And(nameof(Name), _ => !Name.IsUnqualified, Name)
                .And(nameof(Version), _ => !Version.IsMultiLine, Version)
                .Results;
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Sdk)} {{ " +
                $"{nameof(IsUnspecified)} = `{DebuggerDisplayFormatter.Format(IsUnspecified)}`, " +
                $"{nameof(MinimumVersion)} = `{DebuggerDisplayFormatter.Format(MinimumVersion)}`, " +
                $"{nameof(Name)} = `{DebuggerDisplayFormatter.Format(Name)}`, " +
                $"{nameof(Version)} = `{DebuggerDisplayFormatter.Format(Version)}` }}";
        }
    }
}