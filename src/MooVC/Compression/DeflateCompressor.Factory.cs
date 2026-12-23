namespace MooVC.Compression
{
    using Light.GuardClauses;
    using Microsoft.Extensions.Configuration;
    using MooVC.Composition;
    using MooVC.Compression.Configuration;
    using static MooVC.Compression.DeflateCompressor_Resources;

    public partial class DeflateCompressor
    {
        /// <summary>
        /// Defines a factory for creating instances of <see cref="DeflateCompressor"/>.
        /// </summary>
        public sealed class Factory
            : IInstanceStrategy<ICompressor, Type>
        {
            /// <summary>
            /// Attempts to create an instance of <see cref="DeflateCompressor"/> based on the specified options and type.
            /// </summary>
            /// <param name="configuration">The configuration to use when creating the instance.</param>
            /// <param name="type">The type of the instance to create.</param>
            /// <param name="instance">The created instance, or the default value if creation fails.</param>
            /// <returns><c>true</c> if the instance was created successfully; otherwise, <c>false</c>.</returns>
            public bool TryCreate(IConfigurationSection configuration, Type type, out ICompressor instance)
            {
                if (type == Deflate)
                {
                    _ = configuration.MustNotBeNull(message: CreateConfigurationRequired);

                    Options options = configuration.Get<Options>();
                    instance = new DeflateCompressor(options);

                    return true;
                }

                instance = default;

                return false;
            }
        }
    }
}