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

        private static string AccountEmail => "ilarion.pintilie@nucilandia.ro";

        private static string AccountPassword => "P@ssw0rd!";

        private static string OtherAccountEmail => "solaire@example.org";

        private static string OtherAccountPassword => "Silver56";

        private static string Name => "gatherer-alpha";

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
                BuildAddAccountRequest(AccountEmail, AccountPassword));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), await response.Content.ReadAsStringAsync());
        }

        [Test]
        public async Task GivenAAccountLinkedToADevice_WhenGettingByName_ThenTheAccountsAreReturned()
        {
            await CreateAccountAsync(AccountEmail, AccountPassword);
            await CreateDeviceAsync(Name, AccountEmail);

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{Name}",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            GetAccountByDeviceResponse responseBody =
                await DeserialiseResponseAsync<GetAccountByDeviceResponse>(response);

            Assert.That(responseBody.Name, Is.EqualTo(Name));
            Assert.That(responseBody.AccountId, Is.Not.EqualTo(Guid.Empty));
            Assert.That(responseBody.Email, Is.EqualTo(AccountEmail));
            Assert.That(responseBody.Password, Is.EqualTo(AccountPassword));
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
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildChangeDeviceAccountRequest(OtherAccountEmail));

            Assert.That(linkResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            HttpResponseMessage response = await SendAsync(
                HttpMethod.Get,
                $"/Devices/{Name}",
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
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
                HoneygainGatherersOrchestratorFactory.GetUserApiKey(),
                null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenAMissingDevice_WhenChangingTheDeviceLink_ThenTheRequestIsNotFound()
        {
            HttpResponseMessage response = await SendAsync(
                HttpMethod.Put,
                $"/Devices/{Name}/account",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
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
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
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
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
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
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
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
            request.Headers.Add("Authorization", HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey());

            HttpResponseMessage response = await client.SendAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        private Task<HttpResponseMessage> CreateAccountAsync(
            string email,
            string password) => SendAsync(
                HttpMethod.Post,
                "/Accounts",
                HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
                BuildAddAccountRequest(email, password));

        private Task<HttpResponseMessage> CreateDeviceAsync(string name, string email) => SendAsync(
            HttpMethod.Post,
            "/Devices",
            HoneygainGatherersOrchestratorFactory.GetAdministratorApiKey(),
            BuildCreateDeviceRequest(name, email));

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

        private static CreateDeviceRequest BuildCreateDeviceRequest(
            string name,
            string email) => new()
        {
            Name = name,
            Email = email
        };

        private static ChangeDeviceAccountRequest BuildChangeDeviceAccountRequest(string email) => new()
        {
            Email = email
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
