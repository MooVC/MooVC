namespace MooVC
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Provides methods to select the earlier or later of two <see cref="DateTimeOffset" /> values.
    /// </summary>
    public static partial class DateTimeOffsetExtensions
    {
        /// <summary>
        /// Returns the later of two <see cref="DateTimeOffset" /> values.
        /// </summary>
        /// <param name="first">The first date to compare.</param>
        /// <param name="second">The second date to compare.</param>
        /// <returns>The later of the two dates.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset Max(this DateTimeOffset first, DateTimeOffset second)
        {
            return first.Ticks > second.Ticks
                ? first
                : second;
        }
    }
}