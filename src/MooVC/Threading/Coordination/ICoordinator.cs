namespace MooVC.Threading.Coordination
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Represents a coordinator, which is a component that is responsible for managing access to resources based on context specific metadata.
    /// Coordination reduces contention by ensuring mutual exclusivity is only applied by type specific context metadata, rather than by type.
    /// It is essentially the difference between locking a database table or locking a single row.
    /// </summary>
    /// <typeparam name="T">The type to which the context applies.</typeparam>
    /// <remarks>
    /// Callers should dispose the returned <see cref="IContext{T}" /> when protected work is complete to avoid starvation.
    /// </remarks>
    public interface ICoordinator<T>
        : IDisposable
    {
        /// <summary>
        /// Asynchronously applies coordination in the specified context.
        /// </summary>
        /// <param name="subject">The context in which coordination is to be applied.</param>
        /// <param name="cancellationToken">An optional <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <param name="timeout">
        /// The wait duration, or <see langword="null"/> to use the coordinator's default.
        /// Use <see cref="Timeout.InfiniteTimeSpan"/> to wait indefinitely.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// A finite timeout is negative or exceeds <see cref="int.MaxValue"/> milliseconds.
        /// </exception>
        /// <returns>
        /// A <see cref="Task{TResult}" /> that represents the asynchronous operation.
        /// The result of the task is metadata relating to the mutual exclusive access granted by the coordinator in the specified context.
        /// </returns>
        Task<IContext<T>> Apply(T subject, CancellationToken cancellationToken, TimeSpan? timeout = default);
    }
}