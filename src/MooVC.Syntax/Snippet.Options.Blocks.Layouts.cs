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
                /// Represents a syntax element style type.
                /// </summary>
                [Monify(Type = typeof(string))]
                [SkipAutoInitialization]
                public sealed partial class Layouts
                {
                    /// <summary>
                    /// Represents the allman for the StyleType.
                    /// </summary>
                    public static readonly Layouts Allman = "Allman";

                    /// <summary>
                    /// Represents the k and r for the StyleType.
                    /// </summary>
                    public static readonly Layouts KAndR = "KAndR";

                    private Layouts(string value)
                    {
                        _value = value;
                    }

                    /// <summary>
                    /// Gets a value indicating whether the StyleType is allman.
                    /// </summary>
                    /// <value>A value indicating whether the StyleType is allman.</value>
                    public bool IsAllman => this == Allman;

                    /// <summary>
                    /// Gets a value indicating whether the StyleType is k and r.
                    /// </summary>
                    /// <value>A value indicating whether the StyleType is k and r.</value>
                    public bool IsKAndR => this == KAndR;
                }
            }
        }
    }
}