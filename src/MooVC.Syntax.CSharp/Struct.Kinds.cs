namespace MooVC.Syntax.CSharp
{
    using System;
    using Fluentify;
    using Light.GuardClauses;
    using Monify;
    using static MooVC.Syntax.CSharp.Struct_Resources;

    public partial class Struct
    {
        /// <summary>
        /// Represents the struct shape keyword (`struct`, `readonly struct`, or `ref struct`).
        /// </summary>
        [Monify(Type = typeof(string))]
        [SkipAutoInitialization]
        public sealed partial class Kinds
        {
            /// <summary>
            /// Gets the default instance.
            /// </summary>
            public static readonly Kinds Default = string.Empty;

            /// <summary>
            /// Represents the read only for the Kind.
            /// </summary>
            public static readonly Kinds ReadOnly = "readonly";

            /// <summary>
            /// Represents the record for the Kind.
            /// </summary>
            public static readonly Kinds Record = "record";

            /// <summary>
            /// Represents the ref for the Kind.
            /// </summary>
            public static readonly Kinds Ref = "ref";

            private Kinds(string value)
            {
                _value = value;
            }

            /// <summary>
            /// Gets a value indicating whether the struct kind uses multiple modifiers.
            /// </summary>
            /// <value><see langword="true" /> when the kind combines <c>readonly</c> with <c>record</c> or <c>ref</c>.</value>
#if NETSTANDARD2_0
            public bool IsCompound => _value.IndexOf(' ') >= 0;
#else
            public bool IsCompound => _value.Contains(' ');
#endif

            /// <summary>
            /// Gets a value indicating whether the struct kind is <see cref="Default" />.
            /// </summary>
            /// <value><see langword="true" /> when the declaration has no struct kind modifiers.</value>
            public bool IsDefault => this == Default;

            /// <summary>
            /// Gets a value indicating whether the struct is read-only.
            /// </summary>
            /// <value><see langword="true" /> when the declaration includes the <c>readonly</c> modifier.</value>
            public bool IsReadOnly => _value.StartsWith("readonly", StringComparison.Ordinal);

            /// <summary>
            /// Gets a value indicating whether the declaration is a record struct.
            /// </summary>
            /// <value><see langword="true" /> when the declaration uses <c>record struct</c>.</value>
            public bool IsRecord => _value.EndsWith("record", StringComparison.Ordinal);

            /// <summary>
            /// Gets a value indicating whether the declaration is a ref struct.
            /// </summary>
            /// <value><see langword="true" /> when the declaration uses <c>ref struct</c>.</value>
            public bool IsRef => _value.EndsWith("ref", StringComparison.Ordinal);

            /// <summary>
            /// Defines the + operator for the Kind.
            /// </summary>
            /// <param name="left">The left.</param>
            /// <param name="right">The right.</param>
            /// <returns>A value that combines <paramref name="left" /> and <paramref name="right" />.</returns>
            public static Kinds operator +(Kinds left, Kinds right)
            {
                _ = left.MustNotBeNull(message: KindPlusOperatorLeftRequired.Format(nameof(Kinds), right));
                _ = right.MustNotBeNull(message: KindPlusOperatorRightRequired.Format(nameof(Kinds), left));

                if (left == ReadOnly && (right == Record || right == Ref))
                {
                    return new Kinds($"{left} {right}");
                }

                throw new InvalidOperationException(KindPlusOperatorNotSupported.Format(left, right));
            }

            /// <summary>
            /// Returns the string representation of the Kind.
            /// </summary>
            /// <param name="left">The left part of the Kind.</param>
            /// <param name="right">The right part of the Kind.</param>
            public void ToString(out string left, out string right)
            {
                left = _value;
                right = string.Empty;

                if (IsRecord)
                {
                    left = IsReadOnly ? "readonly" : string.Empty;
                    right = "record";
                }
            }
        }
    }
}