namespace MooVC.Modelling
{
    using Light.GuardClauses;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using static MooVC.Modelling.ServiceCollectionExtensions_Resources;

    public static partial class ServiceCollectionExtensions
    {
        private const string ZipServiceKey = "Zip";

        /// <summary>
        /// Adds the zip writer services with default options.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddZipWriter(this IServiceCollection services)
        {
            _ = services.MustNotBeNull(message: ServiceCollectionRequired);

            return services.PerformAddZipWriter(default(IConfiguration));
        }

        /// <summary>
        /// Adds the zip writer services using the provided configuration.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        /// <param name="configuration">The configuration to bind options from.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddZipWriter(this IServiceCollection services, IConfiguration configuration)
        {
            _ = services.MustNotBeNull(message: ServiceCollectionRequired);
            _ = configuration.MustNotBeNull(message: ConfigurationRequired);

            return services.PerformAddZipWriter(configuration);
        }

        private static IServiceCollection PerformAddZipWriter(this IServiceCollection services, IConfiguration configuration)
        {
            var optionsBuilder = services.AddOptions<ZipWriter.Options>();

            if (configuration is object)
            {
                _ = optionsBuilder.Bind(configuration.GetSection(ZipWriter.Options.SectionName));
            }

            return optionsBuilder
                .Services
                .AddKeyedTransient<IWriter, ZipWriter>(ZipServiceKey);
        }
    }
}