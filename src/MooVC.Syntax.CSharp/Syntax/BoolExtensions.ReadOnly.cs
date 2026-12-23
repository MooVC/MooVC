namespace MooVC.Syntax.CSharp.Syntax
{
    internal static partial class BoolExtensions
    {
        /// <summary>
        /// Performs the read only operation for the C# keyword syntax.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The string.</returns>
        public static string ReadOnly(this bool value)
        {
            return value
                ? "readonly"
                : string.Empty;
        }
    }
}