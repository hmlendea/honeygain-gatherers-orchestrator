using System;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NuciDAL.Repositories;

using NuciLog;
using NuciLog.Configuration;
using NuciLog.Core;

using HoneygainGatherersOrchestrator.Configuration;
using HoneygainGatherersOrchestrator.DataAccess.DataObjects;
using HoneygainGatherersOrchestrator.Service;

namespace HoneygainGatherersOrchestrator
{
    /// <summary>
    /// Registers the application configurations and services.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        private static SecuritySettings securitySettings = new();
        private static DataStoreSettings dataStoreSettings = new();
        private static NuciLoggerSettings loggingSettings = new();

        /// <summary>
        /// Binds and registers the application configuration sections.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <param name="configuration">The application configuration.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddConfigurations(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            configuration.Bind(nameof(SecuritySettings), securitySettings);
            configuration.Bind(nameof(DataStoreSettings), dataStoreSettings);
            configuration.Bind(nameof(NuciLoggerSettings), loggingSettings);

            ValidateSettings(securitySettings, dataStoreSettings);

            services.AddSingleton(securitySettings);
            services.AddSingleton(dataStoreSettings);
            services.AddSingleton(loggingSettings);

            return services;
        }

        /// <summary>
        /// Registers the application services and repositories.
        /// </summary>
        /// <param name="services">The service collection.</param>
        /// <returns>The service collection for chaining.</returns>
        public static IServiceCollection AddCustomServices(this IServiceCollection services) => services
            .AddSingleton(TimeProvider.System)
            .AddSingleton<ILogger, NuciLogger>()
            .AddSingleton<IFileRepository<Guid, AccountDataObject>>(
                serviceProvider => new JsonRepository<Guid, AccountDataObject>(dataStoreSettings.AccountStorePath))
            .AddSingleton<IFileRepository<Guid, DeviceDataObject>>(
                serviceProvider => new JsonRepository<Guid, DeviceDataObject>(dataStoreSettings.DeviceStorePath))
            .AddSingleton<IAccountService, AccountService>()
            .AddSingleton<IDeviceService, DeviceService>();

        private static void ValidateSettings(
            SecuritySettings securitySettings,
            DataStoreSettings dataStoreSettings)
        {
            if (string.IsNullOrWhiteSpace(securitySettings.AdministratorApiKey))
            {
                throw new ArgumentException(
                    "The administrator API key must be configured.",
                    nameof(securitySettings.AdministratorApiKey));
            }

            if (string.IsNullOrWhiteSpace(securitySettings.UserApiKey))
            {
                throw new ArgumentException(
                    "The user API key must be configured.",
                    nameof(securitySettings.UserApiKey));
            }

            if (string.IsNullOrWhiteSpace(dataStoreSettings.AccountStorePath))
            {
                throw new ArgumentException(
                    "The account store path must be configured.",
                    nameof(dataStoreSettings.AccountStorePath));
            }

            if (string.IsNullOrWhiteSpace(dataStoreSettings.DeviceStorePath))
            {
                throw new ArgumentException(
                    "The device store path must be configured.",
                    nameof(dataStoreSettings.DeviceStorePath));
            }
        }
    }
}
