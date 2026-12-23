namespace MooVC.Syntax
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using Fluentify;
    using Light.GuardClauses;
    using Monify;
    using MooVC.Syntax.Formatting;
    using MooVC.Syntax.Validation;
    using static MooVC.Syntax.Qualifier_Resources;

    /// <summary>
    /// Represents a syntax element qualifier.
    /// </summary>
    /// <remarks>
    /// Implicit conversions create an instance from CLR type metadata (<see cref="Type" />), a dot-separated qualifier
    /// path (<see langword="string" />), or an ordered array of <see cref="Name" /> segments. CLR metadata contributes
    /// the type namespace, and an empty segment array becomes <see cref="Unqualified" />.
    /// </remarks>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Monify(Type = typeof(ImmutableArray<Name>))]
    [SkipAutoInitialization]
    public partial class Qualifier
        : IComparable<Qualifier>,
          IEnumerable<Name>,
          IValidatableObject
    {
        /// <summary>
        /// Represents the unqualified for the Qualifier.
        /// </summary>
        public static readonly Qualifier Unqualified = ImmutableArray<Name>.Empty;

        private const string Separator = ".";

        /// <summary>
        /// Gets a value indicating whether the Qualifier is unqualified.
        /// </summary>
        /// <value>A value indicating whether the Qualifier is unqualified.</value>
        public bool IsUnqualified => this == Unqualified;

        /// <summary>
        /// Gets the length on the Qualifier.
        /// </summary>
        /// <value>The length.</value>
        public int Length => _value.Length;

        /// <summary>
        /// Gets the index on the Qualifier.
        /// </summary>
        /// <param name="index">The element to retrieve from the Qualifier.</param>
        /// <value>The index.</value>
        public Name this[int index]
        {
            get
            {
                if (_value.Length <= index)
                {
                    return Name.Unnamed;
                }

                return _value[index];
            }
        }

        /// <summary>
        /// Defines the Qualifier operator for the Qualifier.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>The qualifier.</returns>
        public static implicit operator Qualifier(Type type)
        {
            _ = type.MustNotBeNullForConversionTo(typeof(Qualifier));

            return type.Namespace;
        }

        /// <summary>
        /// Defines the Qualifier operator for the Qualifier.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The qualifier.</returns>
        public static implicit operator Qualifier(string value)
        {
            _ = value.MustNotBeNullForConversionTo(typeof(Qualifier));

            return value
                .Split(new[] { Separator }, StringSplitOptions.RemoveEmptyEntries)
                .Select(segment => new Name(segment))
                .ToImmutableArray();
        }

        /// <summary>
        /// Defines the Qualifier operator for the Qualifier.
        /// </summary>
        /// <param name="values">The values.</param>
        /// <returns>The qualifier.</returns>
        public static implicit operator Qualifier(Name[] values)
        {
            _ = values.MustNotBeNullForConversionTo(typeof(Qualifier));

            if (values.Length == 0)
            {
                return Unqualified;
            }

            return ImmutableArray.Create(values);
        }

        /// <summary>
        /// Defines the Segment[] operator for the Qualifier.
        /// </summary>
        /// <param name="qualifier">The qualifier.</param>
        /// <returns>The segment.</returns>
        public static implicit operator Name[](Qualifier qualifier)
        {
            _ = qualifier.MustNotBeNullForConversionTo(typeof(Name[]));

            return qualifier._value.ToArray();
        }

        /// <summary>
        /// Defines the string operator for the Qualifier.
        /// </summary>
        /// <param name="qualifier">The qualifier.</param>
        /// <returns>The string.</returns>
        public static implicit operator string(Qualifier qualifier)
        {
            _ = qualifier.MustNotBeNullForConversionTo(typeof(string));

            return qualifier.ToString();
        }

        /// <summary>
        /// Defines the Snippet operator for the Qualifier.
        /// </summary>
        /// <param name="qualifier">The qualifier.</param>
        /// <returns>The snippet.</returns>
        public static implicit operator Snippet(Qualifier qualifier)
        {
            _ = qualifier.MustNotBeNullForConversionTo(typeof(Snippet));

            return Snippet.From(qualifier);
        }

        /// <summary>
        /// Defines the less than operator for the Qualifier.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>The .</returns>
        public static bool operator <(Qualifier left, Qualifier right)
        {
            if (left is null)
            {
                return right is object;
            }

            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Defines the greater than operator for the Qualifier.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>The .</returns>
        public static bool operator >(Qualifier left, Qualifier right)
        {
            if (left is null)
            {
                return false;
            }

            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Defines the less than or equal to operator for the Qualifier.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>The .</returns>
        public static bool operator <=(Qualifier left, Qualifier right)
        {
            return !(left > right);
        }

        /// <summary>
        /// Defines the greater than or equal to operator for the Qualifier.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>The .</returns>
        public static bool operator >=(Qualifier left, Qualifier right)
        {
            return !(left < right);
        }

        /// <summary>
        /// Returns a new qualifier with the specified segment appended to the current sequence.
        /// </summary>
        /// <param name="segment">The segment to append to the qualifier sequence. Cannot be <see langword="null" />.</param>
        /// <returns>A new qualifier that includes the specified segment appended to the end of the current sequence.</returns>
        public Qualifier Append(Name segment)
        {
            ValidateSegment(segment, AppendSegmentRequired.Format(typeof(Name)));

            return _value
                .Append(segment)
                .ToImmutableArray();
        }

        /// <summary>
        /// Compares this Qualifier to another instance.
        /// </summary>
        /// <param name="other">The other.</param>
        /// <returns>A signed integer indicating relative order.</returns>
        public int CompareTo(Qualifier other)
        {
            if (other is null)
            {
                return 1;
            }

            int unqualified = CompareUnqualified(other);

            if (unqualified != 0)
            {
                return unqualified;
            }

            int system = CompareSystemFirst(other);

            if (system != 0)
            {
                return system;
            }

            return CompareSegments(other);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the qualifier segments.
        /// </summary>
        /// <returns>An enumerator for the qualifier segments.</returns>
        public IEnumerator<Name> GetEnumerator()
        {
            return ((IEnumerable<Name>)_value).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Returns a new qualifier with the specified segment prepended to the current sequence.
        /// </summary>
        /// <param name="segment">The segment to append to the qualifier sequence. Cannot be <see langword="null" />.</param>
        /// <returns>A new qualifier that includes the specified segment prepended to the end of the current sequence.</returns>
        public Qualifier Prepend(Name segment)
        {
            ValidateSegment(segment, PrependSegmentRequired.Format(typeof(Name)));

            return _value
                .Prepend(segment)
                .ToImmutableArray();
        }

        /// <summary>
        /// Determines whether the current qualifier starts with the specified qualifier.
        /// </summary>
        /// <param name="other">The qualifier to compare against the start of the current qualifier.</param>
        /// <returns>
        /// <see langword="true" /> when the current qualifier starts with <paramref name="other" />; otherwise,
        /// <see langword="false" />.
        /// </returns>
        public bool StartsWith(Qualifier other)
        {
            _ = other.MustNotBeNull(message: StartsWithOtherRequired.Format(typeof(Qualifier)));

            if (other._value.Length > _value.Length)
            {
                return false;
            }

            for (int index = 0; index < other._value.Length; index++)
            {
                if (!EqualityComparer<Name>.Default.Equals(_value[index], other._value[index]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Returns the string representation of the Qualifier.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            if (IsUnqualified)
            {
                return string.Empty;
            }

            string[] segments = _value
                .Where(segment => !segment.IsUnnamed)
                .Select(segment => segment.ToString())
                .ToArray();

            return Separator.Combine(segments);
        }

        /// <summary>
        /// Creates a snippet representation of the syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        public Snippet ToSnippet(Snippet.Options options)
        {
            _ = options.MustNotBeNull(message: ToSnippetOptionsRequired.Format(typeof(Qualifier)));

            if (IsUnqualified)
            {
                return Snippet.Empty;
            }

            return Snippet.From(options, ToString());
        }

        /// <summary>
        /// Validates the Qualifier.
        /// </summary>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUnqualified)
            {
                return Enumerable.Empty<ValidationResult>();
            }

            if (_value.IsDefaultOrEmpty)
            {
                return new[]
                {
                    new ValidationResult(
                        ValidateValueRequired.Format(nameof(Qualifier), nameof(Name)),
                        new[] { nameof(Qualifier) }),
                };
            }

            return Validate(_value, validationContext);
        }

        private static bool IsSystemFirst(ImmutableArray<Name> value)
        {
            return !value.IsDefaultOrEmpty && value.Length > 0 && value[0].ToString() == "System";
        }

        private static List<ValidationResult> Validate(ImmutableArray<Name> segments, ValidationContext validationContext)
        {
            var processed = new List<Name>();
            var results = new List<ValidationResult>();

            for (int index = 0; index < segments.Length; index++)
            {
                Name value = segments[index];

                if (value is null || value.IsUnnamed)
                {
                    string preceding = string.Join(Separator, processed);

                    results.Add(new ValidationResult(
                        ValidateSegmentRequired.Format(index, nameof(Name), nameof(Qualifier), preceding),
                        new[] { $"{nameof(Qualifier)}[{index}]" }));

                    value = "{Undefined}";
                }
                else
                {
                    validationContext.MemberName = $"{nameof(Qualifier)}[{index}]";

                    results.AddRange(value.Validate(validationContext));
                }

                processed.Add(value);
            }

            return results;
        }

        private static void ValidateSegment(Name segment, string message)
        {
            _ = segment.MustNotBeNull(message: message);

            if (segment.IsUnnamed)
            {
                throw new ArgumentException(message, nameof(segment));
            }
        }

        private int CompareUnqualified(Qualifier other)
        {
            if (IsUnqualified)
            {
                return other.IsUnqualified ? 0 : -1;
            }

            return other.IsUnqualified ? 1 : 0;
        }

        private int CompareSystemFirst(Qualifier other)
        {
            bool left = IsSystemFirst(_value);
            bool right = IsSystemFirst(other._value);

            if (left == right)
            {
                return 0;
            }

            return left ? -1 : 1;
        }

        private int CompareSegments(Qualifier other)
        {
            int length = _value.Length.CompareTo(other._value.Length);

            if (length != 0)
            {
                return length;
            }

            for (int index = 0; index < _value.Length; index++)
            {
                int segment = _value[index].CompareTo(other._value[index]);

                if (segment != 0)
                {
                    return segment;
                }
            }

            return 0;
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Qualifier)} {{ " +
                $"{nameof(IsUnqualified)} = `{DebuggerDisplayFormatter.Format(IsUnqualified)}`, " +
                $"{nameof(Length)} = `{DebuggerDisplayFormatter.Format(Length)}` }}";
        }
    }
}