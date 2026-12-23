namespace MooVC.Modelling
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Registers file system and ZIP archive writers with the service collection.
    /// </summary>
    public static partial class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds modelling services with default configuration sources.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddWriters(this IServiceCollection services)
        {
            return services
                .AddFileSystemWriter()
                .AddZipWriter();
        }

        /// <summary>
        /// Adds modelling services using the provided configuration.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        /// <param name="configuration">The configuration to bind options from.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddWriters(this IServiceCollection services, IConfiguration configuration)
        {
            return services
                .AddFileSystemWriter(configuration)
                .AddZipWriter(configuration);
        }
    }
}