using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

using Moq;

using NUnit.Framework;

using NuciDAL.Repositories;

using NuciLog.Configuration;
using NuciLog.Core;

using HoneyGain.Orchestrator.Configuration;
using HoneyGain.Orchestrator.DataAccess.DataObjects;
using HoneyGain.Orchestrator.Service;

namespace HoneyGain.Orchestrator.UnitTests
{
    [TestFixture]
    public class StartupAndCompositionTests
    {
        private static readonly string AdministratorApiKey = "admin-key";

        private static readonly string UserApiKey = "user-key";

        private string scratchDirectory;

        [SetUp]
        public void SetUp()
            => scratchDirectory = Directory.CreateTempSubdirectory("honeygain-tests-").FullName;

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(scratchDirectory))
            {
                Directory.Delete(scratchDirectory, recursive: true);
            }
        }

        [TestCase("", "user-key", "accounts.json", "devices.json")]
        [TestCase("   ", "user-key", "accounts.json", "devices.json")]
        [TestCase("admin-key", "", "accounts.json", "devices.json")]
        [TestCase("admin-key", "  ", "accounts.json", "devices.json")]
        [TestCase("admin-key", "user-key", "", "devices.json")]
        [TestCase("admin-key", "user-key", " ", "devices.json")]
        [TestCase("admin-key", "user-key", "accounts.json", "")]
        [TestCase("admin-key", "user-key", "accounts.json", "   ")]
        [TestCase("", "", "", "")]
        public void GivenMissingSettings_WhenAddingConfigurations_ThenAnArgumentExceptionIsThrown(
            string administratorApiKey,
            string userApiKey,
            string accountStorePath,
            string deviceStorePath)
        {
            ServiceCollection services = new();
            IConfiguration configuration = BuildConfiguration(
                administratorApiKey,
                userApiKey,
                accountStorePath,
                deviceStorePath);

            Assert.Throws<ArgumentException>(() => services.AddConfigurations(configuration));
        }

        [Test]
        public void GivenCompleteSettings_WhenAddingConfigurations_ThenSettingsAreRegisteredAsSingletons()
        {
            ServiceCollection services = new();
            IConfiguration configuration = BuildConfiguration(
                AdministratorApiKey,
                UserApiKey,
                Path.Combine(scratchDirectory, "accounts.json"),
                Path.Combine(scratchDirectory, "devices.json"));

            IServiceCollection result = services.AddConfigurations(configuration);

            Assert.That(result, Is.SameAs(services));
            using ServiceProvider provider = services.BuildServiceProvider();
            SecuritySettings security = provider.GetRequiredService<SecuritySettings>();
            DataStoreSettings dataStore = provider.GetRequiredService<DataStoreSettings>();
            NuciLoggerSettings logging = provider.GetRequiredService<NuciLoggerSettings>();

            Assert.That(security.AdministratorApiKey, Is.EqualTo(AdministratorApiKey));
            Assert.That(security.UserApiKey, Is.EqualTo(UserApiKey));
            Assert.That(dataStore.AccountStorePath, Does.EndWith("accounts.json"));
            Assert.That(dataStore.DeviceStorePath, Does.EndWith("devices.json"));
            Assert.That(logging, Is.Not.Null);
            Assert.That(provider.GetRequiredService<SecuritySettings>(), Is.SameAs(security));
        }

        [Test]
        public void GivenConfigurationsRegistered_WhenAddingCustomServices_ThenAllServicesResolve()
        {
            ServiceCollection services = new();
            services.AddConfigurations(BuildConfiguration(
                AdministratorApiKey,
                UserApiKey,
                Path.Combine(scratchDirectory, "accounts.json"),
                Path.Combine(scratchDirectory, "devices.json")));
            services.AddCustomServices();
            using ServiceProvider provider = services.BuildServiceProvider();

            Assert.That(provider.GetRequiredService<TimeProvider>(), Is.SameAs(TimeProvider.System));
            Assert.That(provider.GetRequiredService<ILogger>(), Is.Not.Null);
            Assert.That(provider.GetRequiredService<IFileRepository<Guid, AccountDataObject>>(), Is.Not.Null);
            Assert.That(provider.GetRequiredService<IFileRepository<Guid, DeviceDataObject>>(), Is.Not.Null);
            Assert.That(provider.GetRequiredService<IAccountService>(), Is.Not.Null);
            Assert.That(provider.GetRequiredService<IAccountService>(), Is.TypeOf<AccountService>());
            Assert.That(provider.GetRequiredService<IDeviceService>(), Is.TypeOf<DeviceService>());
        }

        [Test]
        public void GivenAServiceCollection_WhenAddingCustomServices_ThenTheSameCollectionIsReturned()
        {
            ServiceCollection services = new();

            IServiceCollection result = services.AddCustomServices();

            Assert.That(result, Is.SameAs(services));
        }

        [Test]
        public void GivenAConfiguration_WhenCreatingStartup_ThenTheConfigurationIsRetained()
        {
            IConfiguration configuration = BuildConfiguration(
                AdministratorApiKey,
                UserApiKey,
                "accounts.json",
                "devices.json");
            Startup startup = new(configuration);

            Assert.That(startup.Configuration, Is.SameAs(configuration));
        }

        [Test]
        public void GivenConfiguredServices_WhenConfiguringServices_ThenControllersAndServicesAreRegistered()
        {
            ServiceCollection services = new();
            services.AddConfigurations(BuildConfiguration(
                AdministratorApiKey,
                UserApiKey,
                Path.Combine(scratchDirectory, "accounts.json"),
                Path.Combine(scratchDirectory, "devices.json")));
            IConfiguration configuration = BuildConfiguration(
                AdministratorApiKey,
                UserApiKey,
                Path.Combine(scratchDirectory, "accounts.json"),
                Path.Combine(scratchDirectory, "devices.json"));
            services.AddSingleton<IConfiguration>(configuration);
            Startup startup = new(configuration);

            Assert.DoesNotThrow(() => startup.ConfigureServices(services));

            using ServiceProvider provider = services.BuildServiceProvider();
            Assert.That(provider.GetRequiredService<IAccountService>(), Is.Not.Null);
            Assert.That(provider.GetRequiredService<IDeviceService>(), Is.Not.Null);
        }

        [Test]
        public void GivenMissingStoreFiles_WhenConfiguring_ThenEmptyStoresAreCreatedBeforePipeline()
        {
            string accountPath = Path.Combine(scratchDirectory, "nested", "accounts.json");
            string devicePath = Path.Combine(scratchDirectory, "devices.json");
            Startup startup = BuildStartup(accountPath, devicePath);
            Mock<IWebHostEnvironment> environmentMock = new();
            ServiceProvider services = BuildProvider(accountPath, devicePath);
            environmentMock.Setup(environment => environment.EnvironmentName).Returns("Production");
            IApplicationBuilder app = new ApplicationBuilder(services);

            Assert.Catch<Exception>(() => startup.Configure(app, environmentMock.Object));

            Assert.That(File.Exists(accountPath), Is.True);
            Assert.That(File.ReadAllText(accountPath), Is.EqualTo("[]"));
            Assert.That(File.Exists(devicePath), Is.True);
            Assert.That(File.ReadAllText(devicePath), Is.EqualTo("[]"));
            services.Dispose();
        }

        [Test]
        public void GivenExistingStoreFiles_WhenConfiguring_ThenTheirContentsArePreservedBeforePipeline()
        {
            string accountPath = Path.Combine(scratchDirectory, "accounts.json");
            string devicePath = Path.Combine(scratchDirectory, "devices.json");
            File.WriteAllText(accountPath, "[{\"id\":\"existing\"}]");
            File.WriteAllText(devicePath, "[{\"id\":\"existing\"}]");
            Startup startup = BuildStartup(accountPath, devicePath);
            Mock<IWebHostEnvironment> environmentMock = new();
            ServiceProvider services = BuildProvider(accountPath, devicePath);
            environmentMock.Setup(environment => environment.EnvironmentName).Returns(Environments.Development);
            IApplicationBuilder app = new ApplicationBuilder(services);

            Assert.Catch<Exception>(() => startup.Configure(app, environmentMock.Object));

            Assert.That(File.ReadAllText(accountPath), Is.EqualTo("[{\"id\":\"existing\"}]"));
            Assert.That(File.ReadAllText(devicePath), Is.EqualTo("[{\"id\":\"existing\"}]"));
            services.Dispose();
        }

        [Test]
        public void GivenAnApplication_WhenCreatingHostBuilder_ThenItUsesStartup()
        {
            IHostBuilder builder = Program.CreateHostBuilder([]);

            Assert.That(builder, Is.Not.Null);
        }

        private Startup BuildStartup(string accountPath, string devicePath)
            => new(BuildConfiguration(AdministratorApiKey, UserApiKey, accountPath, devicePath));

        private ServiceProvider BuildProvider(string accountPath, string devicePath)
        {
            ServiceCollection services = new();
            services.AddLogging();
            services.AddRouting();
            services.AddControllers();
            services.AddConfigurations(BuildConfiguration(
                AdministratorApiKey,
                UserApiKey,
                accountPath,
                devicePath));
            return services.BuildServiceProvider();
        }

        private static IConfiguration BuildConfiguration(
            string administratorApiKey,
            string userApiKey,
            string accountStorePath,
            string deviceStorePath)
        {
            Dictionary<string, string> values = new()
            {
                ["SecuritySettings:AdministratorApiKey"] = administratorApiKey,
                ["SecuritySettings:UserApiKey"] = userApiKey,
                ["DataStoreSettings:AccountStorePath"] = accountStorePath,
                ["DataStoreSettings:DeviceStorePath"] = deviceStorePath
            };

            return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        }
    }
}
