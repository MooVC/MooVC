namespace MooVC.Infrastructure.Serialization.MessagePack
{
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;
    using global::MessagePack;
    using MooVC.Compression;
    using static System.String;
    using static MooVC.Infrastructure.Serialization.MessagePack.Serializer_Resources;
    using Base = MooVC.Serialization.Serializer;
    using Type = MooVC.Serialization.Configuration.Type;

    /// <summary>
    /// Provides MessagePack serialization.
    /// </summary>
    /// <remarks>
    /// Delegates serialization to <see cref="MessagePackSerializer" /> using configured <see cref="MessagePackSerializerOptions" /> and optional stream compression.
    /// </remarks>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    public sealed partial class Serializer
        : Base
    {
        /// <summary>
        /// MessagePack serialization format identifier.
        /// </summary>
        public static readonly Type MessagePack = "MessagePack";

        /// <summary>
        /// Initializes a new instance of the <see cref="Serializer"/> class.
        /// </summary>
        /// <param name="compressor">The optional stream compressor.</param>
        /// <param name="options">The MessagePack serializer options.</param>
        public Serializer(ICompressor compressor = default, MessagePackSerializerOptions options = default)
            : base(compressor: compressor)
        {
            Options = options ?? MessagePackSerializerOptions.Standard;
        }

        /// <summary>
        /// Gets the MessagePack serializer options used for serialization operations.
        /// </summary>
        /// <value>The supplied options or <see cref="MessagePackSerializerOptions.Standard"/> if none were provided.</value>
        public MessagePackSerializerOptions Options { get; }

        /// <inheritdoc/>
        protected override async Task<T> PerformDeserialize<T>(Stream source, CancellationToken cancellationToken)
        {
            T result = await MessagePackSerializer
                .DeserializeAsync<T>(source, options: Options, cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            if (ReferenceEquals(result, null))
            {
                throw new MessagePackSerializationException(Format(CultureInfo.InvariantCulture, SerializerPerformDeserializeAsyncFailure, typeof(T)));
            }

            return result;
        }

        /// <inheritdoc/>
        protected override Task PerformSerialize<T>(T instance, Stream target, CancellationToken cancellationToken)
        {
            return MessagePackSerializer.SerializeAsync(
                target,
                instance,
                options: Options,
                cancellationToken: cancellationToken);
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Serializer)} {{ {nameof(Options)} = `{DebuggerDisplayFormatter.Format(Options)}` }}";
        }
    }
}