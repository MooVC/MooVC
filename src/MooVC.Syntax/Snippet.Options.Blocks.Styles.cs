namespace MooVC.Syntax
{
    using Fluentify;
    using Monify;

    public partial class Snippet
    {
        public partial class Options
        {
            public partial class Blocks
            {
                /// <summary>
                /// Represents a syntax element inline style.
                /// </summary>
                [Monify(Type = typeof(string))]
                [SkipAutoInitialization]
                public partial class Styles
                {
                    /// <summary>
                    /// Represents the lambda for the InlineStyle.
                    /// </summary>
                    public static readonly Styles Lambda = "Lambda";

                    /// <summary>
                    /// Represents the single line braces for the InlineStyle.
                    /// </summary>
                    public static readonly Styles SingleLine = "SingleLine";

                    /// <summary>
                    /// Represents the multi line braces for the InlineStyle.
                    /// </summary>
                    public static readonly Styles MultiLine = "MultiLine";

                    private Styles(string value)
                    {
                        _value = value;
                    }

                    /// <summary>
                    /// Gets a value indicating whether the InlineStyle is lambda.
                    /// </summary>
                    /// <value>A value indicating whether the InlineStyle is lambda.</value>
                    public bool IsLambda => this == Lambda;

                    /// <summary>
                    /// Gets a value indicating whether the InlineStyle is single line braces.
                    /// </summary>
                    /// <value>A value indicating whether the InlineStyle is single line braces.</value>
                    public bool IsSingleLine => this == SingleLine;

                    /// <summary>
                    /// Gets a value indicating whether the InlineStyle is multi line braces.
                    /// </summary>
                    /// <value>A value indicating whether the InlineStyle is multi line braces.</value>
                    public bool IsMultiLine => this == MultiLine;
                }
            }
        }
    }
}