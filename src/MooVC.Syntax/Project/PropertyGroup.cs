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
    using static MooVC.Syntax.Project.PropertyGroup_Resources;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents a MSBuild project attribute property group.
    /// </summary>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class PropertyGroup
        : IValidatableObject
    {
        /// <summary>
        /// Gets the undefined instance.
        /// </summary>
        public static readonly PropertyGroup Undefined = new PropertyGroup();

        /// <summary>
        /// Initializes a new instance of the PropertyGroup class.
        /// </summary>
        internal PropertyGroup()
        {
        }

        /// <summary>
        /// Gets the condition on the PropertyGroup.
        /// </summary>
        /// <value>The condition.</value>
        [Descriptor("OnCondition")]
        public Snippet Condition { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Gets a value indicating whether the PropertyGroup is undefined.
        /// </summary>
        /// <value>A value indicating whether the PropertyGroup is undefined.</value>
        [Ignore]
        public bool IsUndefined => this == Undefined;

        /// <summary>
        /// Gets the label on the PropertyGroup.
        /// </summary>
        /// <value>The label.</value>
        [Descriptor("KnownAs")]
        public Snippet Label { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Gets the properties on the PropertyGroup.
        /// </summary>
        /// <value>The properties.</value>
        public ImmutableArray<Property> Properties { get; internal set; } = ImmutableArray<Property>.Empty;

        /// <summary>
        /// Performs the to fragments operation for the MSBuild project attribute.
        /// </summary>
        /// <returns>The immutable array x element.</returns>
        public ImmutableArray<XElement> ToFragments()
        {
            if (IsUndefined)
            {
                return ImmutableArray<XElement>.Empty;
            }

            ImmutableArray<XElement> properties = Properties.Get(property => !property.IsUndefined);

            return ImmutableArray.Create(new XElement(
                nameof(PropertyGroup),
                Condition.ToXmlAttribute(nameof(Condition))
                .And(Label.ToXmlAttribute(nameof(Label))
                .And(properties))));
        }

        /// <summary>
        /// Returns the string representation of the PropertyGroup.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            if (IsUndefined)
            {
                return string.Empty;
            }

            return ToFragments().Merge();
        }

        /// <summary>
        /// Validates the PropertyGroup.
        /// </summary>
        /// <remarks>Required members include: Condition, Properties, Label.</remarks>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUndefined)
            {
                return Enumerable.Empty<ValidationResult>();
            }

            return validationContext
                .Include(nameof(Condition), _ => !Condition.IsMultiLine, Condition)
                .AndIf(!Properties.IsDefaultOrEmpty, nameof(Properties), property => !property.IsUndefined, Properties)
                .And(nameof(Label), _ => !Label.IsMultiLine, Label)
                .Results;
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(PropertyGroup)} {{ " +
                $"{nameof(Condition)} = `{DebuggerDisplayFormatter.Format(Condition)}`, " +
                $"{nameof(IsUndefined)} = `{DebuggerDisplayFormatter.Format(IsUndefined)}`, " +
                $"{nameof(Label)} = `{DebuggerDisplayFormatter.Format(Label)}`, " +
                $"{nameof(Properties)} = `{DebuggerDisplayFormatter.Format(Properties)}` }}";
        }
    }
}