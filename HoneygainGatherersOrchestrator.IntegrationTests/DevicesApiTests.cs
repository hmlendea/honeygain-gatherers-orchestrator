using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc.Testing;

using NUnit.Framework;

using HoneygainGatherersOrchestrator.Api.Requests;
using HoneygainGatherersOrchestrator.Api.Responses;

namespace HoneygainGatherersOrchestrator.IntegrationTests
{
    [TestFixture]
    [NonParallelizable]
    public sealed class DevicesApiTests
    {
        private static readonly JsonSerializerOptions jsonOptions = new(JsonSerializerDefaults.Web);

        private static string AccountEmail => "dummyuser@example.com";

        private static string AccountPassword => "DummyPassword!";

        private static string OtherAccountEmail => "zezima@example.org";

        private static string OtherAccountPassword => "AnotherPassword!";

        private static string DeviceName => "gatherer-beta";

        private static string ClientIpAddress => "192.0.2.42";

        private HoneygainGatherersOrchestratorFactory factory = null!;

        private HttpClient client = null!;

        [SetUp]
        public void SetUp()
        {
            factory = new HoneygainGatherersOrchestratorFactory();
            client = factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });
        }

        [TearDown]
        public void TearDown()
        {
            client.Dispose();
            factory.Dispose();
        }

        [Test]
        public async Task GivenARequestWithoutAnApiKey_WhenCreatingAnAccount_ThenTheRequestIsRejected()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Accounts",
                string.Empty,
                new AddAccountRequest { Email = AccountEmail, Password = AccountPassword });

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GivenAMissingClientIdentifierHeader_WhenGettingDeviceSettings_ThenTheRequestIsRejected()
        {
            HttpRequestMessage request = new(HttpMethod.Get, $"/Devices/{DeviceName}/settings");
            request.Headers.Add("Authorization", HoneygainGatherersOrchestratorFactory.GetUserApiKey());
            request.Headers.Add("X-Request-ID", Guid.NewGuid().ToString().ToUpperInvariant());
            request.Headers.Add("X-Timestamp", DateTimeOffset.UtcNow.ToString("O"));

            HttpResponseMessage response = await client.SendAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GivenTheUserApiKey_WhenCreatingAnAccount_ThenTheRequestIsRejected()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Accounts",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                new AddAccountRequest { Email = AccountEmail, Password = AccountPassword });

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GivenAnEmptyAccountRequest_WhenCreatingAnAccount_ThenTheRequestIsRejected()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Accounts",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                new AddAccountRequest());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GivenTheUserApiKey_WhenCreatingADevice_ThenTheRequestIsRejected()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Devices",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                BuildCreateDeviceRequest());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GivenAnEmptyDeviceRequest_WhenCreatingADevice_ThenTheRequestIsRejected()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Devices",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                new CreateDeviceRequest());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GivenAnUnknownAccount_WhenCreatingADevice_ThenTheRequestIsNotFound()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Devices",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildCreateDeviceRequest());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenAnAccountWithDifferentEmailCase_WhenCreatingADevice_ThenTheRequestSucceeds()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Devices",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildCreateDeviceRequest(AccountEmail.ToUpperInvariant()));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task GivenAnExistingDeviceWithDifferentNameCase_WhenGettingItsAccount_ThenTheAccountIsReturned()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync();

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{DeviceName.ToUpperInvariant()}",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            GetAccountByDeviceResponse body = await DeserialiseResponseAsync<GetAccountByDeviceResponse>(response);
            Assert.That(body.Name, Is.EqualTo(DeviceName));
            Assert.That(body.Email, Is.EqualTo(AccountEmail));
        }

        [Test]
        public async Task GivenTheAdministratorApiKey_WhenGettingADeviceAccount_ThenTheRequestIsRejected()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{DeviceName}",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GivenTheUserApiKey_WhenChangingADeviceAccount_ThenTheRequestIsRejected()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{DeviceName}/account",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                new ChangeDeviceAccountRequest { Email = AccountEmail });

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GivenTheAdministratorApiKey_WhenGettingDeviceSettings_ThenTheRequestIsRejected()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{DeviceName}/settings",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GivenADeviceWithSettings_WhenChangingNoSettings_ThenTheExistingSettingsArePreserved()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(BuildSettings());

            HttpResponseMessage changeResponse = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{DeviceName}/settings",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                new DeviceSettingsRequest());

            Assert.That(changeResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            GetDeviceSettingsResponse body = await GetSettingsAsync();
            Assert.That(body.RetryIntervalMinutes, Is.EqualTo(15));
            Assert.That(body.BatteryLevelLimit, Is.EqualTo(80));
            Assert.That(body.WifiSsidBlacklist, Is.EqualTo(new[] { "Walnut WiFi", "Solar WiFi" }));
        }

        [Test]
        public async Task GivenADeviceWithSettings_WhenChangingOneSetting_ThenTheOtherSettingsArePreserved()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(BuildSettings());

            HttpResponseMessage changeResponse = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{DeviceName}/settings",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                new DeviceSettingsRequest { BatteryLevelLimit = 16 });

            Assert.That(changeResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            GetDeviceSettingsResponse body = await GetSettingsAsync();
            Assert.That(body.BatteryLevelLimit, Is.EqualTo(16));
            Assert.That(body.RetryIntervalMinutes, Is.EqualTo(15));
            Assert.That(body.CollectingNetwork, Is.EqualTo("Wifi"));
        }

        [Test]
        public async Task GivenADeviceWithABlacklist_WhenReplacingItWithAnEmptyList_ThenTheBlacklistIsEmpty()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(BuildSettings());

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{DeviceName}/settings",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                new DeviceSettingsRequest { WifiSsidBlacklist = [] });

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            GetDeviceSettingsResponse body = await GetSettingsAsync();
            Assert.That(body.WifiSsidBlacklist, Is.Empty);
        }

        [TestCase(1)]
        [TestCase(100)]
        public async Task GivenAnAcceptedBatteryBoundary_WhenCreatingADevice_ThenTheRequestSucceeds(int limit)
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Devices",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildCreateDeviceRequest(new DeviceSettingsRequest { BatteryLevelLimit = limit }));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(101)]
        public async Task GivenAnInvalidBatteryBoundary_WhenCreatingADevice_ThenTheRequestIsRejected(int limit)
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Devices",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildCreateDeviceRequest(new DeviceSettingsRequest { BatteryLevelLimit = limit }));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GivenABlankWifiSsid_WhenCreatingADevice_ThenTheRequestIsRejected()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Devices",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildCreateDeviceRequest(new DeviceSettingsRequest { WifiSsidBlacklist = [" "] }));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GivenAnUnsupportedCollectingNetwork_WhenCreatingADevice_ThenTheRequestIsRejected()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Devices",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildCreateDeviceRequest(new DeviceSettingsRequest { CollectingNetwork = "Satellite" }));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GivenAnUnknownDevice_WhenChangingItsSettings_ThenTheRequestIsNotFound()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{DeviceName}/settings",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildSettings());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenTheUserApiKey_WhenChangingDeviceSettings_ThenTheRequestIsRejected()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync();

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{DeviceName}/settings",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                BuildSettings());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GivenTwoAccounts_WhenChangingADeviceAccount_ThenTheNewAccountIsReturned()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateAccountAsync(OtherAccountEmail, OtherAccountPassword);
            await CreateDeviceAsync();

            HttpResponseMessage changeResponse = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{DeviceName}/account",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                new ChangeDeviceAccountRequest { Email = OtherAccountEmail });

            Assert.That(changeResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{DeviceName}",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                null);
            GetAccountByDeviceResponse body = await DeserialiseResponseAsync<GetAccountByDeviceResponse>(response);
            Assert.That(body.Email, Is.EqualTo(OtherAccountEmail));
            Assert.That(body.Password, Is.EqualTo(OtherAccountPassword));
        }

        [Test]
        public async Task GivenAnUnknownAccount_WhenChangingADeviceAccount_ThenTheRequestIsNotFound()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync();

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{DeviceName}/account",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                new ChangeDeviceAccountRequest { Email = OtherAccountEmail });

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        private async Task<GetDeviceSettingsResponse> GetSettingsAsync()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{DeviceName}/settings",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return await DeserialiseResponseAsync<GetDeviceSettingsResponse>(response);
        }

        private Task<HttpResponseMessage> CreateAccountAsync(string email, string password) => SendAsync(
            HttpMethod.Post,
            "/Accounts",
            HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
            new AddAccountRequest { Email = email, Password = password });

        private Task<HttpResponseMessage> CreateDeviceAsync() => CreateDeviceAsync(null);

        private Task<HttpResponseMessage> CreateDeviceAsync(DeviceSettingsRequest? settings) => SendAsync(
            HttpMethod.Post,
            "/Devices",
            HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
            BuildCreateDeviceRequest(settings));

        private static CreateDeviceRequest BuildCreateDeviceRequest() => BuildCreateDeviceRequest(null, AccountEmail);

        private static CreateDeviceRequest BuildCreateDeviceRequest(string email) => BuildCreateDeviceRequest(null, email);

        private static CreateDeviceRequest BuildCreateDeviceRequest(DeviceSettingsRequest settings) =>
            BuildCreateDeviceRequest(settings, AccountEmail);

        private static CreateDeviceRequest BuildCreateDeviceRequest(DeviceSettingsRequest? settings, string email) => new()
        {
            Name = DeviceName,
            Email = email,
            Settings = settings
        };

        private static DeviceSettingsRequest BuildSettings() => new()
        {
            RetryIntervalMinutes = 15,
            CollectingNetwork = "Wifi",
            BatteryLevelLimit = 80,
            AllowCollectingOnMobileDataWhileRoaming = true,
            WifiSsidBlacklist = ["Walnut WiFi", "Solar WiFi"]
        };

        private async Task<HttpResponseMessage> SendAsync(
            HttpMethod method,
            string requestUri,
            string apiKey,
            object? body)
        {
            HttpRequestMessage request = new(method, requestUri);

            if (!string.IsNullOrEmpty(apiKey))
            {
                request.Headers.Add("Authorization", apiKey);
            }

            request.Headers.Add("X-Client-ID", "integration-test-client");
            request.Headers.Add("X-Request-ID", Guid.NewGuid().ToString().ToUpperInvariant());
            request.Headers.Add("X-Timestamp", DateTimeOffset.UtcNow.ToString("O"));
            request.Headers.Add("X-Forwarded-For", ClientIpAddress);

            if (body is not null)
            {
                request.Content = new StringContent(
                    JsonSerializer.Serialize(body, jsonOptions),
                    Encoding.UTF8,
                    "application/json");
            }

            return await client.SendAsync(request);
        }

        private static async Task<TResponse> DeserialiseResponseAsync<TResponse>(HttpResponseMessage response)
        {
            string content = await response.Content.ReadAsStringAsync();
            TResponse? result = JsonSerializer.Deserialize<TResponse>(content, jsonOptions);
            return result!;
        }
    }
}
