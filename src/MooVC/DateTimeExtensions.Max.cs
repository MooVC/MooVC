namespace MooVC
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Provides methods to select the earlier or later of two <see cref="DateTime" /> values.
    /// </summary>
    public static partial class DateTimeExtensions
    {
        /// <summary>
        /// Returns the later of two <see cref="DateTime" /> values.
        /// </summary>
        /// <param name="first">The first date to compare.</param>
        /// <param name="second">The second date to compare.</param>
        /// <returns>The later of the two dates.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime Max(this DateTime first, DateTime second)
        {
            return first.Ticks > second.Ticks
                ? first
                : second;
        }
    }
}