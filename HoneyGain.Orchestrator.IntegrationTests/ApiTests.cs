using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc.Testing;

using NUnit.Framework;

using HoneyGain.Orchestrator.Api.Requests;
using HoneyGain.Orchestrator.Api.Responses;

namespace HoneyGain.Orchestrator.IntegrationTests
{
    [TestFixture]
    [NonParallelizable]
    public sealed class ApiTests
    {
        private static JsonSerializerOptions JsonOptions => new(JsonSerializerDefaults.Web);

        private static string AccountEmail => "ilarion.pintilie@nucilandia.ro";

        private static string AccountPassword => "P@ssw0rd!";

        private static DateTimeOffset PotLastOpenedAt =>
            DateTimeOffset.Parse("2023-02-14T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static DateTimeOffset NewPotLastOpenedAt =>
            DateTimeOffset.Parse("2020-05-21T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static DateTimeOffset PotOpenedToday =>
            new(DateTime.UtcNow.Date.AddHours(1), TimeSpan.Zero);

        private static string OtherAccountEmail => "solaire@example.org";

        private static string OtherAccountPassword => "Silver56";

        private static string Name => "collector-alpha";

        private static int RetryIntervalMinutes => 15;

        private static string CollectingNetwork => "Wifi";

        private static int BatteryLevelLimit => 80;

        private static string BlacklistedNetwork => "HomeNetwork";

        private static string OtherBlacklistedNetwork => "CafeNetwork";

        private static string ClientIpAddress => "203.0.113.10";

        private HoneyGainOrchestratorFactory factory;
        private HttpClient client;

        [SetUp]
        public void SetUp()
        {
            factory = new HoneyGainOrchestratorFactory();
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
        public async Task GivenANewAccount_WhenCreatingIt_ThenTheRequestSucceeds()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Accounts",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildAddAccountRequest(AccountEmail, AccountPassword));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        }

        [Test]
        public async Task GivenAAccountLinkedToADevice_WhenGettingByName_ThenTheAccountsAreReturned()
        {
            await SendAsync(
                HttpMethod.Post,
                "/Accounts",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildAddAccountRequest(AccountEmail, AccountPassword, PotLastOpenedAt));
            await CreateDeviceAsync(Name, AccountEmail);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{Name}",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            GetAccountByDeviceResponse responseBody =
                await DeserialiseResponseAsync<GetAccountByDeviceResponse>(response);

            Assert.That(responseBody.Name, Is.EqualTo(Name));
            Assert.That(responseBody.AccountId, Is.Not.EqualTo(Guid.Empty));
            Assert.That(responseBody.Email, Is.EqualTo(AccountEmail));
            Assert.That(responseBody.Password, Is.EqualTo(AccountPassword));
            Assert.That(responseBody.PotLastOpenedAt, Is.EqualTo(PotLastOpenedAt));
        }

        [Test]
        public async Task GivenADeviceLinkedToAAccount_WhenChangingTheLink_ThenTheAccountsReflectTheNewLink()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateAccountAsync(OtherAccountEmail, OtherAccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            HttpResponseMessage linkResponse = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{Name}/account",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildChangeDeviceAccountRequest(OtherAccountEmail));

            Assert.That(linkResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{Name}",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                null);

            GetAccountByDeviceResponse responseBody =
                await DeserialiseResponseAsync<GetAccountByDeviceResponse>(response);

            Assert.That(responseBody.AccountId, Is.Not.EqualTo(Guid.Empty));
            Assert.That(responseBody.Email, Is.EqualTo(OtherAccountEmail));
        }

        [Test]
        public async Task GivenAMissingDevice_WhenGettingByName_ThenTheRequestIsNotFound()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{Name}",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenAMissingDevice_WhenChangingTheDeviceLink_ThenTheRequestIsNotFound()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{Name}/account",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildChangeDeviceAccountRequest(AccountEmail));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenAMissingAccount_WhenChangingTheDeviceLink_ThenTheRequestIsNotFound()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{Name}/account",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildChangeDeviceAccountRequest(OtherAccountEmail));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenANewDevice_WhenCreatingIt_ThenTheRequestSucceeds()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Devices",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildCreateDeviceRequest(Name, AccountEmail));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        }

        [Test]
        public async Task GivenAnExistingDevice_WhenCreatingItAgain_ThenTheRequestIsRejected()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Devices",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildCreateDeviceRequest(Name, AccountEmail));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GivenAnIncorrectApiKey_WhenCreatingAAccount_ThenTheRequestIsRejected()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Accounts",
                "incorrect-api-key",
                BuildAddAccountRequest(AccountEmail, AccountPassword));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GivenMissingSecurityHeaders_WhenCreatingAAccount_ThenTheRequestIsRejected()
        {
            HttpRequestMessage request = new(HttpMethod.Post, "/Accounts")
            {
                Content = CreateJsonContent(BuildAddAccountRequest(AccountEmail, AccountPassword))
            };
            request.Headers.Add("Authorization", HoneyGainOrchestratorFactory.GetAdministratorApiKey());

            HttpResponseMessage response = await client.SendAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GivenANewDeviceWithoutSettings_WhenGettingItsSettings_ThenTheDefaultSettingsAreReturned()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{Name}/settings",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            GetDeviceSettingsResponse responseBody =
                await DeserialiseResponseAsync<GetDeviceSettingsResponse>(response);

            Assert.That(responseBody.RetryIntervalMinutes, Is.EqualTo(10));
            Assert.That(responseBody.CollectingNetwork, Is.EqualTo("Any"));
            Assert.That(responseBody.BatteryLevelLimit, Is.EqualTo(50));
            Assert.That(responseBody.AllowCollectingOnMobileDataWhileRoaming, Is.False);
            Assert.That(responseBody.WifiSsidBlacklist, Is.Empty);
        }

        [Test]
        public async Task GivenANewDeviceWithSettings_WhenGettingItsSettings_ThenTheProvidedSettingsAreReturned()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail, BuildDeviceSettingsRequest());

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{Name}/settings",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            GetDeviceSettingsResponse responseBody =
                await DeserialiseResponseAsync<GetDeviceSettingsResponse>(response);

            Assert.That(responseBody.RetryIntervalMinutes, Is.EqualTo(RetryIntervalMinutes));
            Assert.That(responseBody.CollectingNetwork, Is.EqualTo(CollectingNetwork));
            Assert.That(responseBody.BatteryLevelLimit, Is.EqualTo(BatteryLevelLimit));
            Assert.That(responseBody.AllowCollectingOnMobileDataWhileRoaming, Is.True);
            Assert.That(
                responseBody.WifiSsidBlacklist,
                Is.EqualTo(new[] { BlacklistedNetwork, OtherBlacklistedNetwork }));
        }

        [Test]
        public async Task GivenAnExistingDevice_WhenChangingItsSettings_ThenTheSettingsReflectTheRequest()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            HttpResponseMessage changeResponse = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{Name}/settings",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildDeviceSettingsRequest());

            Assert.That(changeResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{Name}/settings",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                null);

            GetDeviceSettingsResponse responseBody =
                await DeserialiseResponseAsync<GetDeviceSettingsResponse>(response);

            Assert.That(responseBody.RetryIntervalMinutes, Is.EqualTo(RetryIntervalMinutes));
            Assert.That(responseBody.CollectingNetwork, Is.EqualTo(CollectingNetwork));
            Assert.That(responseBody.BatteryLevelLimit, Is.EqualTo(BatteryLevelLimit));
            Assert.That(responseBody.AllowCollectingOnMobileDataWhileRoaming, Is.True);
            Assert.That(
                responseBody.WifiSsidBlacklist,
                Is.EqualTo(new[] { BlacklistedNetwork, OtherBlacklistedNetwork }));
        }

        [Test]
        public async Task GivenAMissingDevice_WhenGettingItsSettings_ThenTheRequestIsNotFound()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{Name}/settings",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenAMissingDevice_WhenChangingItsSettings_ThenTheRequestIsNotFound()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{Name}/settings",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildDeviceSettingsRequest());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenTheUserApiKey_WhenChangingTheSettings_ThenTheRequestIsRejected()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{Name}/settings",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                BuildDeviceSettingsRequest());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GivenANonPositiveRetryInterval_WhenChangingTheSettings_ThenTheRequestIsRejected()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            DeviceSettingsRequest settings = BuildDeviceSettingsRequest();
            settings.RetryIntervalMinutes = 0;

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{Name}/settings",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                settings);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GivenABatteryLevelLimitOutsideTheAcceptedRange_WhenChangingTheSettings_ThenTheRequestIsRejected()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            DeviceSettingsRequest settings = BuildDeviceSettingsRequest();
            settings.BatteryLevelLimit = 101;

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{Name}/settings",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                settings);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GivenAnUnsupportedCollectingNetwork_WhenChangingTheSettings_ThenTheRequestIsRejected()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            DeviceSettingsRequest settings = BuildDeviceSettingsRequest();
            settings.CollectingNetwork = "Satellite";

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{Name}/settings",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                settings);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task GivenAnAccount_WhenUpdatingThePotLastOpenedAt_ThenTheTimestampIsReflected()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            HttpResponseMessage updateResponse = await SendAsync(
                HttpMethod.Put,
                $"/Accounts/{AccountEmail}/pot-last-opened-at",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                BuildUpdatePotLastOpenedAtRequest());

            Assert.That(updateResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{Name}",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                null);

            GetAccountByDeviceResponse responseBody =
                await DeserialiseResponseAsync<GetAccountByDeviceResponse>(response);

            Assert.That(responseBody.PotLastOpenedAt, Is.EqualTo(NewPotLastOpenedAt));
        }

        [Test]
        public async Task GivenAMissingAccount_WhenUpdatingThePotLastOpenedAt_ThenTheRequestIsNotFound()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Accounts/{AccountEmail}/pot-last-opened-at",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                BuildUpdatePotLastOpenedAtRequest());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenTheAdministratorApiKey_WhenUpdatingThePotLastOpenedAt_ThenTheRequestIsRejected()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Accounts/{AccountEmail}/pot-last-opened-at",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildUpdatePotLastOpenedAtRequest());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GivenAnAccountWhosePotWasNotOpenedToday_WhenGettingTheNextPot_ThenTheAccountIsReturned()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await SendAsync(
                HttpMethod.Put,
                $"/Accounts/{AccountEmail}/pot-last-opened-at",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                BuildUpdatePotLastOpenedAtRequest());

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                "/Accounts/next-pot",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            GetNextPotResponse responseBody =
                await DeserialiseResponseAsync<GetNextPotResponse>(response);

            Assert.That(responseBody.AccountId, Is.Not.EqualTo(Guid.Empty));
            Assert.That(responseBody.Email, Is.EqualTo(AccountEmail));
            Assert.That(responseBody.Password, Is.EqualTo(AccountPassword));
            Assert.That(responseBody.PotLastOpenedAt, Is.EqualTo(NewPotLastOpenedAt));
        }

        [Test]
        public async Task GivenAllAccountsHavingTheirPotOpenedToday_WhenGettingTheNextPot_ThenTheRequestIsNotFound()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateAccountAsync(OtherAccountEmail, OtherAccountPassword);
            await SetPotLastOpenedAtAsync(AccountEmail, PotOpenedToday);
            await SetPotLastOpenedAtAsync(OtherAccountEmail, PotOpenedToday);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                "/Accounts/next-pot",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenTheAdministratorApiKey_WhenGettingTheNextPot_ThenTheRequestIsRejected()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                "/Accounts/next-pot",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        private Task<HttpResponseMessage> SetPotLastOpenedAtAsync(
            string email,
            DateTimeOffset? potLastOpenedAt) => SendAsync(
                HttpMethod.Put,
                $"/Accounts/{email}/pot-last-opened-at",
                HoneyGainOrchestratorFactory.GetUserApiKey(),
                BuildUpdatePotLastOpenedAtRequest(potLastOpenedAt));

        private Task<HttpResponseMessage> CreateAccountAsync(
            string email,
            string password) => SendAsync(
                HttpMethod.Post,
                "/Accounts",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildAddAccountRequest(email, password));

        private Task<HttpResponseMessage> CreateDeviceAsync(string name, string email) => SendAsync(
            HttpMethod.Post,
            "/Devices",
            HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
            BuildCreateDeviceRequest(name, email));

        private Task<HttpResponseMessage> CreateDeviceAsync(
            string name,
            string email,
            DeviceSettingsRequest settings) => SendAsync(
                HttpMethod.Post,
                "/Devices",
                HoneyGainOrchestratorFactory.GetAdministratorApiKey(),
                BuildCreateDeviceRequest(name, email, settings));

        private async Task<HttpResponseMessage> SendAsync(
            HttpMethod method,
            string requestUri,
            string apiKey,
            object? body)
        {
            HttpRequestMessage request = new(method, requestUri);
            request.Headers.Add("Authorization", apiKey);
            request.Headers.Add("X-Client-ID", "integration-test-client");
            request.Headers.Add("X-Request-ID", Guid.NewGuid().ToString().ToUpperInvariant());
            request.Headers.Add("X-Timestamp", DateTimeOffset.UtcNow.ToString("O"));
            request.Headers.Add("X-Forwarded-For", ClientIpAddress);

            if (body is not null)
            {
                request.Content = CreateJsonContent(body);
            }

            return await client.SendAsync(request);
        }

        private static AddAccountRequest BuildAddAccountRequest(
            string email,
            string password) => new()
        {
            Email = email,
            Password = password
        };

        private static AddAccountRequest BuildAddAccountRequest(
            string email,
            string password,
            DateTimeOffset? potLastOpenedAt) => new()
        {
            Email = email,
            Password = password,
            PotLastOpenedAt = potLastOpenedAt
        };

        private static CreateDeviceRequest BuildCreateDeviceRequest(
            string name,
            string email) => new()
        {
            Name = name,
            Email = email
        };

        private static CreateDeviceRequest BuildCreateDeviceRequest(
            string name,
            string email,
            DeviceSettingsRequest settings) => new()
        {
            Name = name,
            Email = email,
            Settings = settings
        };

        private static DeviceSettingsRequest BuildDeviceSettingsRequest() => new()
        {
            RetryIntervalMinutes = RetryIntervalMinutes,
            CollectingNetwork = CollectingNetwork,
            BatteryLevelLimit = BatteryLevelLimit,
            AllowCollectingOnMobileDataWhileRoaming = true,
            WifiSsidBlacklist = [BlacklistedNetwork, OtherBlacklistedNetwork]
        };

        private static ChangeDeviceAccountRequest BuildChangeDeviceAccountRequest(string email) => new()
        {
            Email = email
        };

        private static UpdatePotLastOpenedAtRequest BuildUpdatePotLastOpenedAtRequest() => new()
        {
            PotLastOpenedAt = NewPotLastOpenedAt
        };

        private static UpdatePotLastOpenedAtRequest BuildUpdatePotLastOpenedAtRequest(
            DateTimeOffset? potLastOpenedAt) => new()
        {
            PotLastOpenedAt = potLastOpenedAt
        };

        private static StringContent CreateJsonContent(object value) => new(
            JsonSerializer.Serialize(value, JsonOptions),
            Encoding.UTF8,
            "application/json");

        private static async Task<TResponse> DeserialiseResponseAsync<TResponse>(HttpResponseMessage response)
        {
            string content = await response.Content.ReadAsStringAsync();
            TResponse? deserialisedResponse = JsonSerializer.Deserialize<TResponse>(content, JsonOptions);

            return deserialisedResponse!;
        }
    }
}
