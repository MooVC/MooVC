namespace MooVC.Compression
{
    using System.IO.Compression;
    using Fluentify;
    using Valuify;

    public partial class StreamCompressor
    {
        /// <summary>
        /// Represents the options for configuring a <see cref="StreamCompressor" /> instance.
        /// </summary>
        [Fluentify]
        [Valuify]
        public sealed partial class Options
        {
            /// <summary>
            /// The default buffer size for stream copy operations.
            /// </summary>
            public const int DefaultBufferSize = 81920;

            /// <summary>
            /// Gets or sets the buffer size to use when copying from one stream to another.
            /// </summary>
            /// <value>The number of bytes in the copy buffer. The default is <see cref="DefaultBufferSize"/>.</value>
            public int BufferSize { get; set; } = DefaultBufferSize;

            /// <summary>
            /// Gets or sets the <see cref="CompressionLevel" /> to use for compression and decompression.
            /// </summary>
            /// <value>The compression level. The default is <see cref="CompressionLevel.Optimal"/>.</value>
            public CompressionLevel Level { get; set; } = CompressionLevel.Optimal;
        }
    }
}