namespace MooVC
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Formats values as short text or element counts for debugger displays.
    /// </summary>
    public static class DebuggerDisplayFormatter
    {
        private const int MaximumStringLength = 16;

        /// <summary>
        /// Limits the length of a string shown in the debugger.
        /// </summary>
        /// <param name="value">The string to display.</param>
        /// <returns>Up to the first 16 UTF-16 code units of <paramref name="value" />, or the text <c>null</c> for a null string.</returns>
        [SuppressMessage("Style", "IDE0057:Use range operator", Justification = "Range operator is not available.")]
        public static object Format(string value)
        {
            if (value is null)
            {
                return "null";
            }

            return value.Length > MaximumStringLength
                ? value.Substring(0, MaximumStringLength)
                : value;
        }

        /// <summary>
        /// Displays the size of a collection in the debugger.
        /// </summary>
        /// <param name="value">The collection to inspect.</param>
        /// <returns>The number of elements, or zero when <paramref name="value" /> is <see langword="null" />.</returns>
        public static object Format(ICollection value)
        {
            return value?.Count ?? 0;
        }

        /// <summary>
        /// Displays the size of a collection in the debugger.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection.</typeparam>
        /// <param name="value">The collection to inspect.</param>
        /// <returns>The number of elements, or zero when <paramref name="value" /> is <see langword="null" />.</returns>
        public static object Format<T>(ICollection<T> value)
        {
            return value?.Count ?? 0;
        }

        /// <summary>
        /// Displays the length of an immutable array in the debugger.
        /// </summary>
        /// <typeparam name="T">The type of elements in the array.</typeparam>
        /// <param name="value">The array to inspect.</param>
        /// <returns>The number of elements, or zero for a default or empty array.</returns>
        public static object Format<T>(in ImmutableArray<T> value)
        {
            return value.IsDefaultOrEmpty ? 0 : value.Length;
        }

        /// <summary>
        /// Displays the size of a read-only collection in the debugger.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection.</typeparam>
        /// <param name="value">The collection to inspect.</param>
        /// <returns>The number of elements, or zero when <paramref name="value" /> is <see langword="null" />.</returns>
        public static object Format<T>(IReadOnlyCollection<T> value)
        {
            return value?.Count ?? 0;
        }

        /// <summary>
        /// Converts a value to a short string for the debugger.
        /// </summary>
        /// <typeparam name="T">The type of the value to display.</typeparam>
        /// <param name="value">The value to format.</param>
        /// <returns>
        /// The string representation of <paramref name="value" /> truncated to at most 16 UTF-16 code units,
        /// or the text <c>null</c> when the value or its string representation is <see langword="null" />.
        /// </returns>
        public static object Format<T>(T value)
        {
            return Format(value?.ToString());
        }
    }
}