namespace MooVC.Serialization
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.GuardClauses;
    using MooVC.Compression;
    using static MooVC.Serialization.Serializer_Resources;

    /// <summary>
    /// Provides a default implementation of the <see cref="ISerializer" /> contract for serializing and deserializing objects.
    /// </summary>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    public abstract class Serializer
        : ISerializer
    {
        /// <summary>
        /// The default buffer size for stream copy operations.
        /// </summary>
        public const int DefaultBufferSize = 81920;

        private readonly int _bufferSize;
        private readonly ICompressor _compressor;

        /// <summary>
        /// Facilitates the Initialization of new instance based on the <see cref="Serializer" /> class.
        /// </summary>
        /// <param name="bufferSize">The buffer size to use when copying from one stream to another.</param>
        /// <param name="compressor">
        /// The optional <see cref="ICompressor" /> to use to compress/decompress the serialize/deserialized data.
        /// If no instance is provided, the streams will not be compressed/decompressed.
        /// </param>
        protected Serializer(int bufferSize = DefaultBufferSize, ICompressor compressor = default)
        {
            _bufferSize = bufferSize.MustBePositive(_ => CreateBufferSizeException(nameof(bufferSize)));
            _compressor = compressor;

#if NET6_0_OR_GREATER
            static
#endif
            ArgumentException CreateBufferSizeException(string parameterName)
            {
                return new ArgumentException(BufferSizeRequired, parameterName);
            }
        }

        /// <summary>
        /// Asynchronously deserializes a sequence of bytes that represent an object of the specified type.
        /// </summary>
        /// <typeparam name="T">The type of the object to deserialize.</typeparam>
        /// <param name="data">The sequence of bytes to deserialize.</param>
        /// <param name="cancellationToken">An optional <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>
        /// A <see cref="Task{TResult}" /> that represents the asynchronous serialization operation.
        /// The result of the task is the instance deserialized from the sequence of bytes that represented the object.
        /// </returns>
        public async Task<T> Deserialize<T>(IEnumerable<byte> data, CancellationToken cancellationToken)
        {
            _ = data.MustNotBeNull(message: DeserializeAsyncDataRequired);

            cancellationToken.ThrowIfCancellationRequested();

            using (var source = new MemoryStream(data.ToArray()))
            {
                return await Deserialize<T>(source, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Asynchronously decompresses a stream (if provided) and deserializes the result that represent an object of the specified type.
        /// </summary>
        /// <typeparam name="T">The type of the object to deserialize.</typeparam>
        /// <param name="source">The readable stream containing the serialized object.</param>
        /// <param name="cancellationToken">An optional <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>
        /// A <see cref="Task{TResult}" /> that represents the asynchronous serialization operation.
        /// The result of the task is the instance deserialized from the stream that represented the object.
        /// </returns>
        public async Task<T> Deserialize<T>(Stream source, CancellationToken cancellationToken)
        {
            _ = source.MustNotBeNull(message: DeserializeAsyncSourceRequired);
            _ = source.MustBeReadable(message: ReadSourceRequired);

            cancellationToken.ThrowIfCancellationRequested();

            using (var decompressed = new MemoryStream())
            {
                await Decompress(source, decompressed, cancellationToken)
                    .ConfigureAwait(false);

                decompressed.Position = 0;

                return await PerformDeserialize<T>(decompressed, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Asynchronously serializes the specified object.
        /// </summary>
        /// <typeparam name="T">The type of the object to serialize.</typeparam>
        /// <param name="instance">The object to serialize.</param>
        /// <param name="cancellationToken">An optional <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>
        /// A <see cref="Task{TResult}" /> that represents the asynchronous serialization operation.
        /// The result of the task is a sequence of bytes representing the serialized object.
        /// </returns>
        public async Task<IEnumerable<byte>> Serialize<T>(T instance, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using (var target = new MemoryStream())
            {
                await Serialize(instance, target, cancellationToken)
                    .ConfigureAwait(false);

                return target.ToArray();
            }
        }

        /// <summary>
        /// Asynchronously serializes the specified object to the specified stream and compresses the result (if provided).
        /// </summary>
        /// <typeparam name="T">The type of the object to serialize.</typeparam>
        /// <param name="instance">The object to serialize.</param>
        /// <param name="target">The writable stream to receive the serialized object.</param>
        /// <param name="cancellationToken">An optional <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>A <see cref="Task" /> that represents the asynchronous serialization operation.</returns>
        public async Task Serialize<T>(T instance, Stream target, CancellationToken cancellationToken)
        {
            _ = target.MustNotBeNull(message: SerializeAsyncTargetRequired);
            _ = target.MustBeWritable(message: WriteTargetRequired);

            cancellationToken.ThrowIfCancellationRequested();

            using (var serialized = new MemoryStream())
            {
                await PerformSerialize(instance, serialized, cancellationToken)
                    .ConfigureAwait(false);

                serialized.Position = 0;

                await Compress(serialized, target, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Asynchronously compresses the contents of the <paramref name="source" /> stream and writes the compressed data to the
        /// <paramref name="target" /> stream if a compressor has been provided on construction, otherwise the contents of the <paramref name="source" />
        /// stream are simlply copied to the <paramref name="target" /> stream.
        /// </summary>
        /// <param name="source">The stream containing the data to be compressed/copied.</param>
        /// <param name="target">The stream to which the data will be written.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>A <see cref="Task" /> that represents the asynchronous serialization operation.</returns>
        /// <exception cref="OperationCanceledException">Cancellation was requested before or during compression or copying.</exception>
        protected async Task Compress(Stream source, Stream target, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (_compressor is null)
            {
                await source
                    .CopyToAsync(target, _bufferSize, cancellationToken)
                    .ConfigureAwait(false);
            }
            else
            {
                using (Stream compressed = await _compressor
                    .Compress(source, cancellationToken)
                    .ConfigureAwait(false))
                {
                    compressed.Position = 0;

                    await compressed
                        .CopyToAsync(target, _bufferSize, cancellationToken)
                        .ConfigureAwait(false);
                }
            }
        }

        /// <summary>
        /// Asynchronously decompresses the contents of the <paramref name="source" /> stream and writes the decompressed data to the
        /// <paramref name="target" /> stream if a compressor has been provided on construction, otherwise the contents of the <paramref name="source" />
        /// stream are simlply copied to the <paramref name="target" /> stream.
        /// </summary>
        /// <param name="source">The stream containing the data to be decompressed/copied.</param>
        /// <param name="target">The stream to which the data will be written.</param>
        /// <param name="cancellationToken">A <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>A <see cref="Task" /> representing the asynchronous operation.</returns>
        /// <exception cref="OperationCanceledException">Cancellation was requested before or during decompression or copying.</exception>
        protected async Task Decompress(Stream source, Stream target, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (_compressor is null)
            {
                await source
                    .CopyToAsync(target, _bufferSize, cancellationToken)
                    .ConfigureAwait(false);
            }
            else
            {
                using (Stream decompressed = await _compressor
                    .Decompress(source, cancellationToken)
                    .ConfigureAwait(false))
                {
                    decompressed.Position = 0;

                    await decompressed
                        .CopyToAsync(target, _bufferSize, cancellationToken)
                        .ConfigureAwait(false);
                }
            }
        }

        /// <summary>
        /// Facilitates asynchronously implementation of the deserialization of the result that represent an object of the specified type.
        /// </summary>
        /// <typeparam name="T">The type of the object to deserialize.</typeparam>
        /// <param name="source">The readable stream containing the serialized object.</param>
        /// <param name="cancellationToken">An optional <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>
        /// A <see cref="Task{TResult}" /> that represents the asynchronous deserialization operation.
        /// The result of the task is the instance deserialized from the stream that represented the object.
        /// </returns>
        protected abstract Task<T> PerformDeserialize<T>(Stream source, CancellationToken cancellationToken);

        /// <summary>
        /// Facilitates asynchronously implementation of the serialization of the specified object to the specified stream.
        /// </summary>
        /// <typeparam name="T">The type of the object to serialize.</typeparam>
        /// <param name="instance">The object to serialize.</param>
        /// <param name="target">The writable stream to receive the serialized object.</param>
        /// <param name="cancellationToken">An optional <see cref="CancellationToken" /> that can be used to cancel the operation.</param>
        /// <returns>A <see cref="Task" /> that represents the asynchronous serialization operation.</returns>
        protected abstract Task PerformSerialize<T>(T instance, Stream target, CancellationToken cancellationToken);

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Serializer)} {{ {GetHashCode()} }}";
        }
    }
}