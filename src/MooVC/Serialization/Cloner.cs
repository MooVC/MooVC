namespace MooVC.Serialization
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.GuardClauses;
    using static MooVC.Serialization.Cloner_Resources;

    /// <summary>
    /// Defines a default implementation of the <see cref="ICloner" /> interface, supporting object cloning via <see cref="ISerializer" />.
    /// </summary>
    /// <remarks>
    /// This implementation performs clone operations by serializing and then deserializing the source instance.
    /// </remarks>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    public sealed class Cloner
        : ICloner
    {
        private readonly ISerializer _serializer;

        /// <summary>
        /// Initializes a new instance of the <see cref="Cloner" /> class with the specified <see cref="ISerializer" />.
        /// </summary>
        /// <param name="serializer">The serializer to use for cloning objects.</param>
        /// <exception cref="ArgumentNullException">The <paramref name="serializer" /> is <see langword="null" />.</exception>
        public Cloner(ISerializer serializer)
        {
            _serializer = serializer.MustNotBeNull(message: SerializerRequired);
        }

        /// <summary>
        /// Asynchronously clones the specified object.
        /// </summary>
        /// <typeparam name="T">The type of the object to clone.</typeparam>
        /// <param name="original">The original object to clone.</param>
        /// <param name="cancellationToken">An optional <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>
        /// A <see cref="Task{TResult}" /> that represents the asynchronous clone operation.
        /// The task result contains the cloned object.
        /// </returns>
        /// <exception cref="OperationCanceledException">Cancellation was requested before or during cloning.</exception>
        public async Task<T> Clone<T>(T original, CancellationToken cancellationToken)
        {
            _ = original.MustNotBeNullReference(message: CloneAsyncOriginalRequired);

            cancellationToken.ThrowIfCancellationRequested();

            IEnumerable<byte> data = await _serializer
                .Serialize(original, cancellationToken)
                .ConfigureAwait(false);

            cancellationToken.ThrowIfCancellationRequested();

            return await _serializer
                .Deserialize<T>(data, cancellationToken)
                .ConfigureAwait(false);
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Cloner)} {{ {GetHashCode()} }}";
        }
    }
}