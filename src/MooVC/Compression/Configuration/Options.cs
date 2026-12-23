namespace MooVC.Compression.Configuration
{
    using Fluentify;
    using Valuify;

    /// <summary>
    /// Represents the configuration options for compression strategies.
    /// </summary>
    [Fluentify]
    [Valuify]
    public sealed partial class Options
    {
        /// <summary>
        /// Gets or sets the type of compression strategy to use.
        /// </summary>
        /// <value>The compression strategy identifier. The default is <c>None</c>, which disables compression.</value>
        public Type Type { get; set; } = "None";

        /// <summary>
        /// Gets or sets the options for the Brotli compression strategy.
        /// </summary>
        /// <value>The buffer size and compression level to use when <see cref="Type"/> is <c>Brotli</c>.</value>
        public StreamCompressor.Options Brotli { get; set; } = new StreamCompressor.Options();

        /// <summary>
        /// Gets or sets the options for the Deflate compression strategy.
        /// </summary>
        /// <value>The buffer size and compression level to use when <see cref="Type"/> is <c>Deflate</c>.</value>
        public StreamCompressor.Options Deflate { get; set; } = new StreamCompressor.Options();

        /// <summary>
        /// Gets or sets the options for the GZip compression strategy.
        /// </summary>
        /// <value>The buffer size and compression level to use when <see cref="Type"/> is <c>GZip</c>.</value>
        public StreamCompressor.Options GZip { get; set; } = new StreamCompressor.Options();
    }
}