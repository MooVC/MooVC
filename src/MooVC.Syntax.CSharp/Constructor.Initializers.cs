namespace MooVC.Syntax.CSharp
{
    using Fluentify;
    using Monify;

    public partial class Constructor
    {
        /// <summary>
        /// Specifies which constructor to invoke before the body runs.
        /// </summary>
        [Monify(Type = typeof(string))]
        [SkipAutoInitialization]
        public sealed partial class Initializers
        {
            /// <summary>
            /// Omits the initializer without arguments. With arguments, delegates to a union case or the base constructor.
            /// </summary>
            public static readonly Initializers Automatic = "automatic";

            /// <summary>
            /// Calls the base constructor, even when no arguments are supplied.
            /// </summary>
            public static readonly Initializers Base = "base";

            /// <summary>
            /// Omits the initializer even when arguments are supplied.
            /// </summary>
            public static readonly Initializers None = string.Empty;

            /// <summary>
            /// Calls another constructor on the same type, even when no arguments are supplied.
            /// </summary>
            public static readonly Initializers This = "this";

            private Initializers(string value)
            {
                _value = value;
            }

            /// <summary>
            /// Gets a value indicating whether the type and arguments determine the initializer.
            /// </summary>
            public bool IsAutomatic => this == Automatic;

            /// <summary>
            /// Gets a value indicating whether the initializer calls the base constructor.
            /// </summary>
            public bool IsBase => this == Base;

            /// <summary>
            /// Gets a value indicating whether the initializer is omitted.
            /// </summary>
            public bool IsNone => this == None;

            /// <summary>
            /// Gets a value indicating whether the initializer calls another constructor on the same type.
            /// </summary>
            public bool IsThis => this == This;
        }
    }
}