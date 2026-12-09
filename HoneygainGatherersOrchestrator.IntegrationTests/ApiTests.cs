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
    public sealed class ApiTests
    {
        private static JsonSerializerOptions JsonOptions => new(JsonSerializerDefaults.Web);

        private static readonly Guid AccountIdentifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private static readonly Guid OtherAccountIdentifier = Guid.Parse("b58f0e2d-8c1c-4f7d-9a4e-2e6f3c5d1a7b");

        private static string AccountEmail => "ilarion.pintilie@nucilandia.ro";

        private static string AccountPassword => "P@ssw0rd!";

        private static string OtherAccountEmail => "solaire@example.org";

        private static string OtherAccountPassword => "Silver56";

        private static string DeviceName => "gatherer-alpha";

        private static string ClientIpAddress => "203.0.113.10";

        private HoneygainGatherersOrchestratorFactory factory;
        private HttpClient client;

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
        public async Task GivenANewAccount_WhenCreatingIt_ThenTheRequestSucceeds()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Accounts",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildAddAccountRequest(AccountIdentifier, AccountEmail, AccountPassword));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        }

        [Test]
        public async Task GivenAAccountLinkedToADevice_WhenGettingByDeviceName_ThenTheAccountsAreReturned()
        {
            await CreateAccountAsync(AccountIdentifier, AccountEmail, AccountPassword);
            await LinkDeviceAsync(DeviceName, AccountIdentifier);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{DeviceName}",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            GetAccountByDeviceResponse responseBody =
                await DeserialiseResponseAsync<GetAccountByDeviceResponse>(response);

            Assert.That(responseBody.DeviceName, Is.EqualTo(DeviceName));
            Assert.That(responseBody.AccountId, Is.EqualTo(AccountIdentifier));
            Assert.That(responseBody.Email, Is.EqualTo(AccountEmail));
            Assert.That(responseBody.Password, Is.EqualTo(AccountPassword));
        }

        [Test]
        public async Task GivenADeviceLinkedToAAccount_WhenChangingTheLink_ThenTheAccountsReflectTheNewLink()
        {
            await CreateAccountAsync(AccountIdentifier, AccountEmail, AccountPassword);
            await CreateAccountAsync(OtherAccountIdentifier, OtherAccountEmail, OtherAccountPassword);
            await LinkDeviceAsync(DeviceName, AccountIdentifier);

            HttpResponseMessage linkResponse = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{DeviceName}/account",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildChangeDeviceAccountRequest(OtherAccountIdentifier));

            Assert.That(linkResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{DeviceName}",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                null);

            GetAccountByDeviceResponse responseBody =
                await DeserialiseResponseAsync<GetAccountByDeviceResponse>(response);

            Assert.That(responseBody.AccountId, Is.EqualTo(OtherAccountIdentifier));
            Assert.That(responseBody.Email, Is.EqualTo(OtherAccountEmail));
        }

        [Test]
        public async Task GivenAMissingDevice_WhenGettingByDeviceName_ThenTheRequestIsNotFound()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{DeviceName}",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenAMissingAccount_WhenChangingTheDeviceLink_ThenTheRequestIsNotFound()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{DeviceName}/account",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildChangeDeviceAccountRequest(AccountIdentifier));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenAnIncorrectApiKey_WhenCreatingAAccount_ThenTheRequestIsRejected()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Post,
                "/Accounts",
                "incorrect-api-key",
                BuildAddAccountRequest(AccountIdentifier, AccountEmail, AccountPassword));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task GivenMissingSecurityHeaders_WhenCreatingAAccount_ThenTheRequestIsRejected()
        {
            HttpRequestMessage request = new(HttpMethod.Post, "/Accounts")
            {
                Content = CreateJsonContent(BuildAddAccountRequest(AccountIdentifier, AccountEmail, AccountPassword))
            };
            request.Headers.Add("Authorization", HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey());

            HttpResponseMessage response = await client.SendAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        private Task<HttpResponseMessage> CreateAccountAsync(
            Guid accountId,
            string email,
            string password) => SendAsync(
                HttpMethod.Post,
                "/Accounts",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildAddAccountRequest(accountId, email, password));

        private Task<HttpResponseMessage> LinkDeviceAsync(string deviceName, Guid accountId) => SendAsync(
            HttpMethod.Put,
            $"/Devices/{deviceName}/account",
            HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
            BuildChangeDeviceAccountRequest(accountId));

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
            Guid accountId,
            string email,
            string password) => new()
        {
            AccountId = accountId,
            Email = email,
            Password = password
        };

        private static ChangeDeviceAccountRequest BuildChangeDeviceAccountRequest(Guid accountId) => new()
        {
            AccountId = accountId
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
