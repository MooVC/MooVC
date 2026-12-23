namespace MooVC.Syntax
{
    using System;
    using System.Buffers;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using System.Text;
    using Fluentify;
    using Light.GuardClauses;
    using Monify;
    using MooVC.Syntax.Validation;
    using static MooVC.Syntax.Snippet_Resources;
    using static MooVC.Syntax.Snippet.Options;

    /// <summary>
    /// Represents a syntax element snippet.
    /// </summary>
    /// <remarks>
    /// Implicit conversions create an instance from raw syntax text (<see langword="string" />). Empty text becomes
    /// <see cref="Empty" />, a single newline becomes <see cref="Blank" />, and other text is split on CRLF, LF, or CR.
    /// </remarks>
    [AutoInitializeWith(nameof(Empty))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Monify(Type = typeof(ImmutableArray<string>))]
    public sealed partial class Snippet
        : IValidatableObject
    {
        /// <summary>
        /// Represents the blank for the Snippet.
        /// </summary>
        public static readonly Snippet Blank = new Snippet(ImmutableArray.Create(string.Empty));

        /// <summary>
        /// Gets the empty instance.
        /// </summary>
        public static readonly Snippet Empty = new Snippet(ImmutableArray<string>.Empty);

        private const int SingleLine = 1;

        private static readonly string[] _lineSeparators = new[] { "\r\n", "\n", "\r" };

        /// <summary>
        /// Initializes a new instance of the Snippet class.
        /// </summary>
        /// <param name="value">The value.</param>
        internal Snippet(ImmutableArray<string> value)
        {
            if (value.IsDefault)
            {
                value = ImmutableArray<string>.Empty;
            }

            _value = value;
        }

        /// <summary>
        /// Gets a value indicating whether the Snippet is empty.
        /// </summary>
        /// <value>A value indicating whether the Snippet is empty.</value>
        public bool IsEmpty => this == Empty;

        /// <summary>
        /// Gets a value indicating whether the Snippet is multi line.
        /// </summary>
        /// <value>A value indicating whether the Snippet is multi line.</value>
        public bool IsMultiLine => !_value.IsDefaultOrEmpty && Lines > SingleLine;

        /// <summary>
        /// Gets a value indicating whether the Snippet is single line.
        /// </summary>
        /// <value>A value indicating whether the Snippet is single line.</value>
        public bool IsSingleLine => !_value.IsDefaultOrEmpty && Lines == SingleLine;

        /// <summary>
        /// Gets the lines on the Snippet.
        /// </summary>
        /// <value>The lines.</value>
        public int Lines => _value.IsDefaultOrEmpty ? 0 : _value.Length;

        /// <summary>
        /// Gets the character at the specified zero-based index.
        /// </summary>
        /// <param name="index">The zero-based index of the character to retrieve.</param>
        /// <returns>The character at the specified index position.</returns>
        public string this[int index] => _value[index];

        /// <summary>
        /// Defines the Snippet operator for the Snippet.
        /// </summary>
        /// <param name="snippet">The snippet.</param>
        /// <returns>The snippet instance.</returns>
        public static implicit operator Snippet(string snippet)
        {
            _ = snippet.MustNotBeNullForConversionTo(typeof(Snippet));

            return From(snippet);
        }

        /// <summary>
        /// Defines the string operator for the Snippet.
        /// </summary>
        /// <param name="snippet">The snippet.</param>
        /// <returns>The string.</returns>
        public static implicit operator string(Snippet snippet)
        {
            _ = snippet.MustNotBeNullForConversionTo(typeof(string));

            return snippet.ToString();
        }

        /// <summary>
        /// Performs the from operation for the syntax element.
        /// </summary>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public static Snippet From(params string[] values)
        {
            return From(Options.Default, values);
        }

        /// <summary>
        /// Performs the from operation for the syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public static Snippet From(Options options, params string[] values)
        {
            _ = options.MustNotBeNull(message: FromOptionsRequired.Format(nameof(Options), nameof(values)));
            _ = values.MustNotBeNull(message: FromValueRequired.Format(nameof(values)));

            if (values.Length == 0 || (values.Length == 1 && string.IsNullOrEmpty(values[0])))
            {
                return Empty;
            }

            if (values.Length == 1 && _lineSeparators.Contains(values[0]))
            {
                return Blank;
            }

            _ = values.MustNotContainNull(message: SnippetLinesRequired);

            ImmutableArray<string>.Builder builder = ImmutableArray.CreateBuilder<string>(values.Length);

            foreach (string value in values)
            {
                builder.AddRange(value.Split(_lineSeparators, StringSplitOptions.None));
            }

            return builder.ToImmutable();
        }

        /// <summary>
        /// Performs the append operation for the syntax element.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The snippet.</returns>
        public Snippet Append(char value)
        {
            if (IsEmpty)
            {
                return From(value.ToString());
            }

            ImmutableArray<string>.Builder builder = ImmutableArray.CreateBuilder<string>();
            int last = Lines - 1;

            for (int index = 0; index < last; index++)
            {
                builder.Add(_value[index]);
            }

            builder.Add(string.Concat(_value[last], value));

            return builder.ToImmutable();
        }

        /// <summary>
        /// Performs the append operation for the syntax element.
        /// </summary>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public Snippet Append(params string[] values)
        {
            return Append(Options.Default, values);
        }

        /// <summary>
        /// Performs the append operation for the syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public Snippet Append(Options options, params string[] values)
        {
            _ = options.MustNotBeNull(message: CombineOptionsRequired);
            _ = values.MustNotBeNull(message: FromValueRequired.Format(nameof(values)));

            IEnumerable<string> lines = Combine(options, _value, values, (original, appended) => original.Concat(appended));

            return From(options, lines.ToArray());
        }

        /// <summary>
        /// Performs the append operation for the syntax element.
        /// </summary>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public Snippet Append(params Snippet[] values)
        {
            return Append(Default, values);
        }

        /// <summary>
        /// Performs the append operation for the syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public Snippet Append(Options options, params Snippet[] values)
        {
            _ = options.MustNotBeNull(message: CombineOptionsRequired);
            _ = values.MustNotContainNull(message: CombineSnippetsRequired);

            IEnumerable<string> lines = Combine(_value, values, (original, appended) => original.Concat(appended));

            return From(options, lines.ToArray());
        }

        /// <summary>
        /// Performs the block operation for the syntax element.
        /// </summary>
        /// <returns>The snippet.</returns>
        public Snippet Block()
        {
            return Block(Default, Empty);
        }

        /// <summary>
        /// Performs the block operation for the syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The snippet.</returns>
        public Snippet Block(Options options)
        {
            return Block(options, Empty);
        }

        /// <summary>
        /// Performs the block operation for the syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="opening">The opening.</param>
        /// <returns>The snippet.</returns>
        public Snippet Block(Options options, Snippet opening)
        {
            _ = options.MustNotBeNull(message: BlockOptionsRequired);
            _ = opening.MustNotBeNull(message: BlockOpeningRequired);

            const int MaximumAdditionalLinesRequiredForBlock = 2;

            int openingLines = opening.Lines;
            int totalLines = Lines + openingLines + MaximumAdditionalLinesRequiredForBlock;
            string[] blocked = ArrayPool<string>.Shared.Rent(totalLines);

            try
            {
                FormatBlockOpening(opening, openingLines, blocked);

                if (IsSingleLine && !options.Block.Inline.IsMultiLine)
                {
                    return FormatSingleLineBlock(options, blocked, openingLines);
                }

                return FormatMultipleLineBlock(options, openingLines, blocked, openingLines);
            }
            finally
            {
                ArrayPool<string>.Shared.Return(blocked);
            }
        }

        /// <summary>
        /// Applies configured chaining strategies to the current snippet.
        /// </summary>
        /// <param name="options">The snippet options controlling chain formatting.</param>
        /// <returns>A chained snippet when chaining is applicable; otherwise the original snippet.</returns>
        public Snippet Chain(Options options)
        {
            _ = options.MustNotBeNull(message: ChainOptionsRequired);

            if (IsEmpty || options.Chaining.IsDefault || (_value.Length == 1 && _value[0].Length < options.MaxLineLength))
            {
                return this;
            }

            return Chain(options, options.Chaining, _value);
        }

        /// <summary>
        /// Performs the combine operation for the syntax element.
        /// </summary>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public Snippet Combine(params Snippet[] values)
        {
            return Combine(Options.Default, values);
        }

        /// <summary>
        /// Performs the combine operation for the syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public Snippet Combine(Options options, params Snippet[] values)
        {
            _ = options.MustNotBeNull(message: CombineOptionsRequired);
            _ = values.MustNotContainNull(message: CombineSnippetsRequired);

            values = StripEmptySnippets(values);

            if (values.Length == 0)
            {
                return Empty;
            }

            if (values.Length == 1)
            {
                return values[0];
            }

            string[] combined = AllocateWorkingMemoryForCombine(values);

            return Combine(combined, values);
        }

        /// <summary>
        /// Performs the prepend operation for the syntax element.
        /// </summary>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public Snippet Prepend(params string[] values)
        {
            return Prepend(Options.Default, values);
        }

        /// <summary>
        /// Performs the prepend operation for the syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public Snippet Prepend(Options options, params string[] values)
        {
            _ = options.MustNotBeNull(message: CombineOptionsRequired);
            _ = values.MustNotBeNull(message: FromValueRequired.Format(nameof(values)));

            IEnumerable<string> lines = Combine(options, _value, values, (original, prepended) => prepended.Concat(original));

            return From(options, lines.ToArray());
        }

        /// <summary>
        /// Performs the prepend operation for the syntax element.
        /// </summary>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public Snippet Prepend(params Snippet[] values)
        {
            return Prepend(Default, values);
        }

        /// <summary>
        /// Performs the prepend operation for the syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="values">The values.</param>
        /// <returns>The snippet.</returns>
        public Snippet Prepend(Options options, params Snippet[] values)
        {
            _ = options.MustNotBeNull(message: CombineOptionsRequired);
            _ = values.MustNotContainNull(message: CombineSnippetsRequired);

            IEnumerable<string> lines = Combine(_value, values, (original, prepended) => prepended.Concat(original));

            return From(options, lines.ToArray());
        }

        /// <summary>
        /// Performs the shift operation for the syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The snippet.</returns>
        public Snippet Shift(Options options)
        {
            _ = options.MustNotBeNull(message: ShiftOptionsRequired);

            string[] shifted = ArrayPool<string>.Shared.Rent(Lines);

            try
            {
                string whitespace = options.Whitespace;

                for (int index = 0; index < Lines; index++)
                {
                    string current = _value[index];

                    if (!string.IsNullOrEmpty(current))
                    {
                        current = string.Concat(whitespace, _value[index]);
                    }

                    shifted[index] = current;
                }

                return new Snippet(ImmutableArray.Create(shifted, 0, Lines));
            }
            finally
            {
                ArrayPool<string>.Shared.Return(shifted);
            }
        }

        /// <summary>
        /// Returns the string representation of the Snippet.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            if (Lines == 0)
            {
                return string.Empty;
            }

            if (Lines == 1)
            {
                return _value[0];
            }

            var builder = new StringBuilder();
            int last = Lines - 1;

            for (int index = 0; index < last; index++)
            {
                builder = builder.AppendLine(_value[index]);
            }

            builder = builder.Append(_value[last]);

            return builder.ToString();
        }

        /// <summary>
        /// Validates the Snippet.
        /// </summary>
        /// <remarks>Required members include: Lines.</remarks>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            return Validate();

            IEnumerable<ValidationResult> Validate()
            {
                if (validationContext.Items.TryGetValue(nameof(Lines), out object value)
                 && value is int lines
                 && Lines != lines)
                {
                    yield return new ValidationResult(ValidateLinesMismatch.Format(nameof(Lines), Lines, lines), new[] { nameof(Lines) });
                }
            }
        }

        private static ImmutableArray<string> Chain(Options options, in ImmutableArray<IChain> strategies, IReadOnlyList<string> values)
        {
            var lines = new List<string>(values.Count);

            foreach (string line in values)
            {
                if (string.IsNullOrEmpty(line) || line.Length < options.MaxLineLength)
                {
                    lines.Add(line);

                    continue;
                }

                if (!IsChained(line, lines, options, strategies))
                {
                    lines.Add(line);
                }
            }

            return lines.ToImmutableArray();
        }

        private static bool IsChained(string line, List<string> lines, Options options, ImmutableArray<IChain> strategies)
        {
            foreach (IChain strategy in strategies)
            {
                ImmutableArray<string> chained = strategy.Chain(line, options);

                if (chained.Length > 1)
                {
                    lines.AddRange(Chain(options, strategies, chained));

                    return true;
                }
            }

            return false;
        }

        private static void Combine(string[] combined, ref int index, Snippet snippet)
        {
            for (int line = 0; line < snippet.Lines; line++)
            {
                combined[index++] = snippet._value[line];
            }
        }

        private static IEnumerable<string> Combine(
            Options options,
            Snippet original,
            string[] values,
            Func<IEnumerable<string>, IEnumerable<string>, IEnumerable<string>> combine)
        {
            Snippet[] snippets = ArrayPool<Snippet>.Shared.Rent(values.Length);

            try
            {
                for (int index = 0; index < values.Length; index++)
                {
                    snippets[index] = From(options, values[index]);
                }

                return Combine(original, snippets.Take(values.Length), combine);
            }
            finally
            {
                ArrayPool<Snippet>.Shared.Return(snippets);
            }
        }

        private static IEnumerable<string> Combine(
            Snippet original,
            IEnumerable<Snippet> values,
            Func<IEnumerable<string>, IEnumerable<string>, IEnumerable<string>> combine)
        {
            IEnumerable<string> first = original._value.Select(value => value);
            IEnumerable<string> second = values.SelectMany(snippet => snippet._value.Select(value => value));

            return combine(first, second);
        }

        private static void FormatBlockOpening(Snippet opening, int openingLines, string[] blocked)
        {
            for (int index = 0; index < openingLines; index++)
            {
                blocked[index] = opening._value[index];
            }
        }

        private static Snippet[] StripEmptySnippets(Snippet[] values)
        {
            return values
                .Where(snippet => !snippet.IsEmpty)
                .ToArray();
        }

        private string[] AllocateWorkingMemoryForCombine(Snippet[] values)
        {
            int separators = (values.Length - 1) * Lines;
            int length = values.Sum(snippet => snippet.Lines) + separators;
            string[] combined = ArrayPool<string>.Shared.Rent(length);

            return combined;
        }

        private Snippet Combine(string[] combined, Snippet[] values)
        {
            try
            {
                int index = 0;
                int last = values.Length - 1;

                for (int current = 0; current < values.Length; current++)
                {
                    Snippet snippet = values[current];

                    if (snippet.IsEmpty)
                    {
                        continue;
                    }

                    Combine(combined, ref index, snippet);

                    if (current != last)
                    {
                        Combine(combined, ref index, this);
                    }
                }

                return combined
                    .Take(index)
                    .ToImmutableArray();
            }
            finally
            {
                ArrayPool<string>.Shared.Return(combined);
            }
        }

        private Snippet FormatMultipleLineBlock(Options options, int openingLines, string[] blocked, int index)
        {
            if (options.Block.Layout.IsKAndR && openingLines > 0)
            {
                blocked[index - 1] = string.Concat(blocked[index - 1], $" {options.Block.Markers.Opening}");
            }
            else
            {
                blocked[index++] = options.Block.Markers.Opening;
            }

            string whitespace = options.Whitespace;

            for (int line = 0; line < Lines; line++)
            {
                string current = _value[line];

                if (!string.IsNullOrEmpty(current))
                {
                    current = string.Concat(whitespace, _value[line]);
                }

                blocked[index++] = current;
            }

            blocked[index] = options.Block.Markers.Closing;

            return new Snippet(ImmutableArray.Create(blocked, 0, index + 1));
        }

        private Snippet FormatSingleLineBlock(Options options, string[] blocked, int index)
        {
            if (options.Block.Inline.IsLambda)
            {
                blocked[index - 1] = string.Concat(blocked[index - 1], $" => {_value[0]}");
            }
            else if (options.Block.Inline.IsSingleLine)
            {
                blocked[index - 1] = string.Concat(
                    blocked[index - 1],
                    $" {options.Block.Markers.Opening} {_value[0]} {options.Block.Markers.Closing}");
            }

            return new Snippet(ImmutableArray.Create(blocked, 0, index));
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Snippet)} {{ " +
                $"{nameof(IsEmpty)} = `{DebuggerDisplayFormatter.Format(IsEmpty)}`, " +
                $"{nameof(IsMultiLine)} = `{DebuggerDisplayFormatter.Format(IsMultiLine)}`, " +
                $"{nameof(IsSingleLine)} = `{DebuggerDisplayFormatter.Format(IsSingleLine)}`, " +
                $"{nameof(Lines)} = `{DebuggerDisplayFormatter.Format(Lines)}` }}";
        }
    }
}