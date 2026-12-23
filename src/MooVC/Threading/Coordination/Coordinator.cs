namespace MooVC.Threading.Coordination
{
    using System;
    using System.Collections.Concurrent;
    using System.Diagnostics;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.GuardClauses;
    using MooVC;
    using MooVC.Linq;
    using static Light.GuardClauses.Range;
    using static MooVC.Threading.Coordination.Coordinator_Resources;

    /// <summary>
    /// Represents a coordinator that manages access to resources based on context specific string, provided via the GetKey method for the
    /// <see cref="ICoordinatable" /> implementation of the context instance provided, or via its hashcode.
    /// </summary>
    /// <typeparam name="T">The type to which the context applies.</typeparam>
    /// <remarks>
    /// Each resolved coordination key maps to an independent semaphore, allowing mutual exclusion per key instead of per type.
    /// </remarks>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    public sealed class Coordinator<T>
        : ICoordinator<T>
    {
        private const string NumberFormat = "X";

        private readonly ConcurrentDictionary<string, SemaphoreSlim> _contexts = new ConcurrentDictionary<string, SemaphoreSlim>();
        private readonly TimeSpan _default;
        private bool _isDisposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="Coordinator{T}" /> class.
        /// </summary>
        /// <param name="default">
        /// The duration to wait for coordination to be granted if no duration has been explicitly specified in the context of the request.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// A finite default timeout is negative or exceeds <see cref="int.MaxValue"/> milliseconds.
        /// </exception>
        public Coordinator(TimeSpan? @default = default)
        {
            ValidateTimeout(@default, nameof(@default));

            _default = @default ?? Timeout.InfiniteTimeSpan;
        }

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
        public async Task<IContext<T>> Apply(T subject, CancellationToken cancellationToken, TimeSpan? timeout = default)
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(GetType().FullName, CoordinationDisposed);
            }

            _ = subject.MustNotBeNullReference(message: ApplyAsyncContextRequired);
            ValidateTimeout(timeout, nameof(timeout));

            cancellationToken.ThrowIfCancellationRequested();

            string key = GetKey(subject);
            SemaphoreSlim semaphore = _contexts.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));

            bool isSuccessful = await semaphore.WaitAsync(timeout ?? _default, cancellationToken);

            if (!isSuccessful)
            {
                throw new TimeoutException(ApplyAsyncTimeout.Format(subject));
            }

            return new Context<T>(semaphore, subject);
        }

        /// <summary>
        /// Disposes all coordination resources for every context encountered during its lifecycle, including those that are currently being held.
        /// </summary>
        public void Dispose()
        {
            Dispose(isDisposing: true);

            GC.SuppressFinalize(this);
        }

        private static string GetKey(T context)
        {
            string key = default;

            if (context is ICoordinatable coordinatable)
            {
                key = coordinatable.GetKey();
            }

            if (string.IsNullOrWhiteSpace(key))
            {
                return context
                    .GetHashCode()
                    .ToString(NumberFormat);
            }

            return key;
        }

        private static void ValidateTimeout(TimeSpan? timeout, string parameterName)
        {
            if (timeout.HasValue && timeout.Value != Timeout.InfiniteTimeSpan)
            {
                _ = timeout.Value.MustBeIn(InclusiveBetween(TimeSpan.Zero, TimeSpan.FromMilliseconds(int.MaxValue)), parameterName, message: CoordinationTimeoutInvalid);
            }
        }

        private void Dispose(bool isDisposing)
        {
            if (!_isDisposed)
            {
                if (isDisposing)
                {
                    _contexts.Values.ForAll(semaphore => semaphore.Dispose());
                }

                _isDisposed = true;
            }
        }

        private string GetDebuggerDisplay()
        {
            return $"{GetType().Name} {{ Contexts = {_contexts.Count} }}";
        }
    }
}