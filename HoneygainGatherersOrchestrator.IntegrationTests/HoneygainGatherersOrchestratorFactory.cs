using System;
using System.Collections.Generic;
using System.IO;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace HoneygainGatherersOrchestrator.IntegrationTests
{
    /// <summary>
    /// Hosts the application under test with an isolated temporary data directory.
    /// </summary>
    public sealed class HoneygainGatherersOrchestratorFactory : WebApplicationFactory<Program>
    {
        private static string AdministratorApiKey => "integration-administrator-api-key";

        private static string UserApiKey => "integration-user-api-key";

        private static string LogFileName => "integration-tests.log";

        private readonly string dataDirectoryPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        /// <summary>
        /// Gets the temporary data directory used by the hosted application.
        /// </summary>
        public string DataDirectoryPath => dataDirectoryPath;

        /// <summary>
        /// Gets the administrator API key used by the hosted application.
        /// </summary>
        /// <returns>The administrator API key.</returns>
        public static string GetAdministratorApiKey() => AdministratorApiKey;

        /// <summary>
        /// Gets the user API key used by the hosted application.
        /// </summary>
        /// <returns>The user API key.</returns>
        public static string GetUserApiKey() => UserApiKey;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("IntegrationTests");
            builder.ConfigureAppConfiguration((_, configurationBuilder) =>
            {
                Dictionary<string, string?> settings = new()
                {
                    ["securitySettings:administratorApiKey"] = AdministratorApiKey,
                    ["securitySettings:userApiKey"] = UserApiKey,
                    ["dataStoreSettings:accountStorePath"] = Path.Combine(dataDirectoryPath, "accounts.json"),
                    ["dataStoreSettings:deviceStorePath"] = Path.Combine(dataDirectoryPath, "devices.json"),
                    ["nuciLoggerSettings:logFilePath"] = Path.Combine(dataDirectoryPath, LogFileName),
                    ["nuciLoggerSettings:isFileOutputEnabled"] = "false"
                };

                configurationBuilder.AddInMemoryCollection(settings);
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing && Directory.Exists(dataDirectoryPath))
            {
                Directory.Delete(dataDirectoryPath, true);
            }
        }
    }
}
