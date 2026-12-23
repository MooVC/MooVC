namespace MooVC.Syntax.Resource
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
    using static MooVC.Syntax.Resource.Data_Resources;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents a resource file attribute data.
    /// </summary>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Data
        : IProduceXml,
          IValidatableObject
    {
        /// <summary>
        /// Gets the undefined instance.
        /// </summary>
        public static readonly Data Undefined = new Data();

        /// <summary>
        /// Initializes a new instance of the Data class.
        /// </summary>
        internal Data()
        {
        }

        /// <summary>
        /// Gets the comment on the Data.
        /// </summary>
        /// <value>The comment.</value>
        public Snippet Comment { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Gets a value indicating whether the Data is undefined.
        /// </summary>
        /// <value>A value indicating whether the Data is undefined.</value>
        [Ignore]
        public bool IsUndefined => this == Undefined;

        /// <summary>
        /// Gets the mime type on the Data.
        /// </summary>
        /// <value>The mime type.</value>
        public Snippet MimeType { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Gets the name on the Data.
        /// </summary>
        /// <value>The name.</value>
        [Descriptor("Named")]
        public Snippet Name { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Gets the type on the Data.
        /// </summary>
        /// <value>The type.</value>
        [Descriptor("OfType")]
        public Snippet Type { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Gets the value on the Data.
        /// </summary>
        /// <value>The value.</value>
        public Snippet Value { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Performs the to fragments operation for the resource file attribute.
        /// </summary>
        /// <returns>The immutable array x element.</returns>
        public ImmutableArray<XElement> ToFragments()
        {
            if (IsUndefined)
            {
                return ImmutableArray<XElement>.Empty;
            }

            var element = new XElement(
                nameof(Data).ToLowerInvariant(),
                Name.ToXmlAttribute(nameof(Name), toLower: true)
                .And(Type.ToXmlAttribute(nameof(Type), toLower: true))
                .And(MimeType.ToXmlAttribute(nameof(MimeType), toLower: true))
                .And(new XElement(nameof(Value).ToLowerInvariant(), Value.ToString())));

            if (!Comment.IsEmpty)
            {
                element.Add(new XElement(nameof(Comment).ToLowerInvariant(), Comment.ToString()));
            }

            return ImmutableArray.Create(element);
        }

        /// <summary>
        /// Returns the string representation of the Data.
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
        /// Validates the Data.
        /// </summary>
        /// <remarks>Required members include: MimeType, Name, Type.</remarks>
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
                .Include(nameof(MimeType), _ => !MimeType.IsMultiLine, MimeType)
                .And(nameof(Name), _ => !Name.IsMultiLine, Name)
                .And(nameof(Type), _ => !Type.IsMultiLine, Type)
                .Results;
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Data)} {{ " +
                $"{nameof(Comment)} = `{DebuggerDisplayFormatter.Format(Comment)}`, " +
                $"{nameof(IsUndefined)} = `{DebuggerDisplayFormatter.Format(IsUndefined)}`, " +
                $"{nameof(MimeType)} = `{DebuggerDisplayFormatter.Format(MimeType)}`, " +
                $"{nameof(Name)} = `{DebuggerDisplayFormatter.Format(Name)}`, " +
                $"{nameof(Type)} = `{DebuggerDisplayFormatter.Format(Type)}`, " +
                $"{nameof(Value)} = `{DebuggerDisplayFormatter.Format(Value)}` }}";
        }
    }
}