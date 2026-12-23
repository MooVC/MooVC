namespace MooVC.Threading
{
    using System;
    using System.Diagnostics;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.GuardClauses;
    using static MooVC.Threading.Initializer_Resources;

    /// <summary>
    /// Provides support for asynchronous lazy initialization of a resource.
    /// </summary>
    /// <typeparam name="T">The type of the resource to be initialized.</typeparam>
    /// <remarks>
    /// Concurrent callers are coordinated so that only one initializer execution can populate the resource instance.
    /// </remarks>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    public sealed class Initializer<T>
    {
        private readonly Func<CancellationToken, Task<T>> _initializer;
        private readonly Lazy<SemaphoreSlim> _mutex = new Lazy<SemaphoreSlim>(() => new SemaphoreSlim(1, 1));
        private T _resource;
        private int _waiting;

        /// <summary>
        /// Initializes a new instance of the <see cref="Initializer{T}" /> class.
        /// </summary>
        /// <param name="initializer">A function that initializes the resource.</param>
        public Initializer(Func<CancellationToken, Task<T>> initializer)
        {
            _initializer = initializer.MustNotBeNull(message: InitializerRequired);
        }

        /// <summary>
        /// Gets a value indicating whether the resource has been initialized.
        /// </summary>
        /// <value>
        /// <see langword="true" /> if the resource has been initialized; otherwise, <see langword="false" />.
        /// </value>
        public bool IsInitialized { get; private set; }

        private SemaphoreSlim Mutex => _mutex.Value;

        /// <summary>
        /// Asynchronously initializes the resource and coordinates access to it.
        /// </summary>
        /// <param name="cancellationToken">An optional <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>
        /// A <see cref="Task{TResult}" /> that represents the asynchronous operation.
        /// The result of the task is the initialized resource.
        /// </returns>
        /// <exception cref="OperationCanceledException">Cancellation was requested, even if the resource has already been initialized.</exception>
        public async Task<T> Initialize(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!IsInitialized)
            {
                bool acquired = false;
                int remaining;

                _ = Interlocked.Increment(ref _waiting);

                try
                {
                    await Mutex.WaitAsync(cancellationToken);
                    acquired = true;
                    await PerformInitialize(cancellationToken);
                }
                finally
                {
                    remaining = Interlocked.Decrement(ref _waiting);

                    if (acquired)
                    {
                        _ = Mutex.Release();
                    }
                }

                if (remaining == 0)
                {
                    Mutex.Dispose();
                }
            }

            return _resource;
        }

        private async Task PerformInitialize(CancellationToken cancellationToken)
        {
            if (!IsInitialized)
            {
                _resource = await _initializer(cancellationToken)
                    .ConfigureAwait(false);

                if (ReferenceEquals(_resource, null))
                {
                    throw new InvalidOperationException(InitializeAsyncResourceRequired);
                }

                IsInitialized = true;
            }
        }

        private string GetDebuggerDisplay()
        {
            return $"{GetType().Name} {{ {nameof(IsInitialized)} = `{DebuggerDisplayFormatter.Format(IsInitialized)}` }}";
        }
    }
}