namespace MooVC.Syntax.Solution
{
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using System.Xml.Linq;
    using Fluentify;
    using Light.GuardClauses;
    using MooVC.Syntax.Validation;
    using Valuify;
    using static MooVC.Syntax.Solution.Platform_Resources;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents an MSBuild solution platform mapping entry.
    /// </summary>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Platform
        : IProduceXml,
          IValidatableObject
    {
        /// <summary>
        /// Represents an undefined <see cref="Platform"/>.
        /// </summary>
        public static readonly Platform Undefined = new Platform();

        /// <summary>
        /// Initializes a new instance of the <see cref="Platform"/> class.
        /// The project and solution platforms are initially empty.
        /// </summary>
        internal Platform()
        {
        }

        /// <summary>
        /// Gets a value indicating whether the current instance represents an undefined value.
        /// </summary>
        /// <value>
        /// A value indicating whether the current instance represents an undefined value.
        /// </value>
        [Ignore]
        public bool IsUndefined => this == Undefined;

        /// <summary>
        /// Gets the project configuration mapper (see <see cref="Configurations"/>).
        /// </summary>
        /// <value>
        /// The project configuration mapper (see <see cref="Configurations"/>).
        /// </value>
        [Descriptor("ForProject")]
        public Snippet Project { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Gets the solution configuration mapper (see <see cref="Configurations"/>).
        /// </summary>
        /// <value>
        /// The solution configuration mapper (see <see cref="Configurations"/>).
        /// </value>
        [Descriptor("ForSolution")]
        public Snippet Solution { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Performs the to fragments operation for the MSBuild build attribute.
        /// </summary>
        /// <returns>The immutable array x element.</returns>
        public ImmutableArray<XElement> ToFragments()
        {
            if (IsUndefined)
            {
                return ImmutableArray<XElement>.Empty;
            }

            return ImmutableArray.Create(new XElement(
                nameof(Platform),
                Project.ToXmlAttribute(nameof(Project), include: _ => Project.IsSingleLine),
                Solution.ToXmlAttribute(nameof(Solution), include: _ => Solution.IsSingleLine)));
        }

        /// <summary>
        /// Returns the string representation of the Build.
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
        /// Validates the current object and returns a collection of validation results that describe any validation errors.
        /// </summary>
        /// <param name="validationContext">
        /// The context information about the object being validated. Provides services and information used during validation.
        /// </param>
        /// <returns>
        /// A collection of <see cref="ValidationResult"/> objects that describe any validation errors.
        /// The collection is empty if the object is valid or undefined.
        /// </returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUndefined)
            {
                return Enumerable.Empty<ValidationResult>();
            }

            return validationContext
                .Include(nameof(Project), _ => !Project.IsMultiLine, Project)
                .And(nameof(Solution), _ => !Solution.IsMultiLine, Solution)
                .Results;
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Platform)} {{ " +
                $"{nameof(IsUndefined)} = `{DebuggerDisplayFormatter.Format(IsUndefined)}`, " +
                $"{nameof(Project)} = `{DebuggerDisplayFormatter.Format(Project)}`, " +
                $"{nameof(Solution)} = `{DebuggerDisplayFormatter.Format(Solution)}` }}";
        }
    }
}