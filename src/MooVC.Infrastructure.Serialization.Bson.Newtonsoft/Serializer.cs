namespace MooVC.Infrastructure.Serialization.Bson.Newtonsoft
{
    using System;
    using System.Collections;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Text;
    using global::Newtonsoft.Json;
    using global::Newtonsoft.Json.Bson;
    using Light.GuardClauses;
    using MooVC.Compression;
    using MooVC.Serialization;
    using static System.String;
    using static MooVC.Infrastructure.Serialization.Bson.Newtonsoft.Serializer_Resources;
    using Serialization = MooVC.Serialization.Configuration.Type;

    /// <summary>
    /// Provides BSON serialization using Newtonsoft.Json.
    /// </summary>
    /// <remarks>
    /// Serializes through <see cref="BsonDataWriter" /> and deserializes through <see cref="BsonDataReader" />, while honoring configured encoding and date/time kind handling.
    /// </remarks>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    public sealed partial class Serializer
        : SynchronousSerializer
    {
        /// <summary>
        /// Gets the type identifier for the Newtonsoft BSON serializer.
        /// </summary>
        public static readonly Serialization NewtonsoftBson = "Newtonsoft.Bson";

        /// <summary>
        /// Gets the default text encoding used by the serializer.
        /// </summary>
        public static readonly Encoding DefaultEncoding = Encoding.UTF8;

        /// <summary>
        /// Initializes a new instance of the <see cref="Serializer"/> class.
        /// </summary>
        /// <param name="compressor">The optional stream compressor.</param>
        /// <param name="encoding">The optional text encoding.</param>
        /// <param name="kind">The date time handling mode for BSON data.</param>
        /// <param name="settings">The optional JSON serializer settings.</param>
        public Serializer(
            ICompressor compressor = default,
            Encoding encoding = default,
            DateTimeKind kind = DateTimeKind.Unspecified,
            JsonSerializerSettings settings = default)
            : base(compressor: compressor)
        {
            Encoding = encoding ?? DefaultEncoding;
            Kind = kind.MustBeValidEnumValue(message: SerializerKindInvalid);
            Json = JsonSerializer.CreateDefault(settings);
        }

        /// <summary>
        /// Gets the configured text encoding.
        /// </summary>
        /// <value>The encoding for the binary reader and writer. The default is <see cref="DefaultEncoding"/>.</value>
        public Encoding Encoding { get; }

        /// <summary>
        /// Gets the configured date time kind handling.
        /// </summary>
        /// <value>The date and time kind used when reading and writing BSON. The default is <see cref="DateTimeKind.Unspecified"/>.</value>
        public DateTimeKind Kind { get; }

        /// <summary>
        /// Gets the underlying Newtonsoft JSON serializer instance.
        /// </summary>
        /// <value>The serializer that maps objects to and from BSON using the configured JSON settings.</value>
        public JsonSerializer Json { get; }

        /// <inheritdoc/>
        protected override T PerformDeserialize<T>(Stream source)
        {
            Type type = typeof(T);
            bool readRootValueAsArray = typeof(IEnumerable).IsAssignableFrom(type) || type.IsArray;

            using (var binary = new BinaryReader(source, Encoding, true))
            using (var reader = new BsonDataReader(source, readRootValueAsArray, Kind))
            {
                T result = Json.Deserialize<T>(reader);

                if (ReferenceEquals(result, null))
                {
                    throw new JsonSerializationException(Format(CultureInfo.InvariantCulture, SerializerDeserializeFailure, typeof(T)));
                }

                return result;
            }
        }

        /// <inheritdoc/>
        protected override void PerformSerialize<T>(T instance, Stream target)
        {
            using (var binary = new BinaryWriter(target, Encoding, true))
            using (var writer = new BsonDataWriter(binary)
            {
                DateTimeKindHandling = Kind,
            })
            {
                Json.Serialize(writer, instance);

                writer.Flush();
                binary.Flush();
            }
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Serializer)} {{ " +
                $"{nameof(Encoding)} = `{DebuggerDisplayFormatter.Format(Encoding)}`, " +
                $"{nameof(Json)} = `{DebuggerDisplayFormatter.Format(Json)}`, " +
                $"{nameof(Kind)} = `{DebuggerDisplayFormatter.Format(Kind)}` }}";
        }
    }
}