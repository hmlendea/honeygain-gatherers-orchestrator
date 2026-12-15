using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Authentication;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Moq;

using NUnit.Framework;

using NuciAPI.Responses;

using HoneyGain.Orchestrator.Api.Controllers;
using HoneyGain.Orchestrator.Api.Requests;
using HoneyGain.Orchestrator.Api.Responses;
using HoneyGain.Orchestrator.Configuration;
using HoneyGain.Orchestrator.Service;

namespace HoneyGain.Orchestrator.UnitTests.Api
{
    [TestFixture]
    public class AccountsControllerTests
    {
        private static readonly string AdministratorApiKey = "admin-key";

        private static readonly string UserApiKey = "user-key";

        private static readonly string AccountEmail = "ilarion.pintilie@nucilandia.ro";

        private static readonly string AccountPassword = "P@ssw0rd!";

        private static readonly DateTimeOffset PotLastOpenedAt =
            DateTimeOffset.Parse("2023-02-14T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly Guid AccountIdentifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private Mock<IAccountService> accountServiceMock;

        private AccountsController controller;

        [SetUp]
        public void SetUp()
        {
            accountServiceMock = new Mock<IAccountService>();
            controller = new AccountsController(
                accountServiceMock.Object,
                new SecuritySettings
                {
                    AdministratorApiKey = AdministratorApiKey,
                    UserApiKey = UserApiKey
                });
        }

        [Test]
        public void GivenAnAdministratorKey_WhenPostingAccount_ThenTheServiceIsCalledAndOkIsReturned()
        {
            SetAuthorisationHeader(AdministratorApiKey);
            AddAccountRequest request = BuildAddAccountRequest();

            ActionResult result = controller.Post(request);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
            accountServiceMock.Verify(service => service.AddAccount(request), Times.Once);
        }

        [Test]
        public void GivenABearerAdministratorKey_WhenPostingAccount_ThenTheServiceIsCalled()
        {
            SetAuthorisationHeader("Bearer " + AdministratorApiKey);

            ActionResult result = controller.Post(BuildAddAccountRequest());

            Assert.That(result, Is.TypeOf<OkObjectResult>());
        }

        [Test]
        public void GivenAUserKey_WhenPostingAccount_ThenAuthenticationFailsAndServiceIsNotCalled()
        {
            SetAuthorisationHeader(UserApiKey);

            Assert.Throws<AuthenticationException>(() => controller.Post(BuildAddAccountRequest()));

            accountServiceMock.Verify(service => service.AddAccount(It.IsAny<AddAccountRequest>()), Times.Never);
        }

        [Test]
        public void GivenNoAuthorisationHeader_WhenPostingAccount_ThenAuthenticationFails()
        {
            SetAuthorisationHeader(null);

            Assert.Throws<AuthenticationException>(() => controller.Post(BuildAddAccountRequest()));

            accountServiceMock.Verify(service => service.AddAccount(It.IsAny<AddAccountRequest>()), Times.Never);
        }

        [Test]
        public void GivenNullRequest_WhenPostingAccount_ThenBadRequestIsReturnedWithoutAuthorisation()
        {
            ActionResult result = controller.Post(null);

            BadRequestObjectResult badRequest = result as BadRequestObjectResult;
            Assert.That(badRequest, Is.Not.Null);
            Assert.That(badRequest.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            Assert.That(badRequest.Value, Is.TypeOf<NuciApiErrorResponse>());
            accountServiceMock.Verify(static service => service.AddAccount(It.IsAny<AddAccountRequest>()), Times.Never);
        }

        [Test]
        public void GivenAHmacHeader_WhenPostingAccount_ThenTheTokenIsDecodedOntoTheRequest()
        {
            SetAuthorisationHeader(AdministratorApiKey);
            HttpContext context = controller.ControllerContext.HttpContext;
            context.Request.Headers["X-HMAC"] = "a%20b%2Bc";
            AddAccountRequest request = BuildAddAccountRequest();

            controller.Post(request);

            Assert.That(request.HmacToken, Is.EqualTo("a b+c"));
        }

        [Test]
        public void GivenNoHmacHeader_WhenPostingAccount_ThenTheTokenRemainsNull()
        {
            SetAuthorisationHeader(AdministratorApiKey);
            AddAccountRequest request = BuildAddAccountRequest();

            controller.Post(request);

            Assert.That(request.HmacToken, Is.Null);
        }

        [Test]
        public void GivenAServiceFailure_WhenPostingAccount_ThenTheExceptionPropagates()
        {
            SetAuthorisationHeader(AdministratorApiKey);
            InvalidOperationException failure = new("Add failed.");
            accountServiceMock
                .Setup(service => service.AddAccount(It.IsAny<AddAccountRequest>()))
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => controller.Post(BuildAddAccountRequest()));

            Assert.That(exception, Is.SameAs(failure));
        }

        [Test]
        public void GivenAUserKey_WhenGettingNextPot_ThenTheServiceResultIsReturned()
        {
            SetAuthorisationHeader(UserApiKey);
            GetNextPotResponse expected = new()
            {
                AccountId = AccountIdentifier,
                Email = AccountEmail,
                Password = AccountPassword,
                PotLastOpenedAt = PotLastOpenedAt
            };
            accountServiceMock.Setup(static service => service.GetNextPot()).Returns(expected);

            ActionResult result = controller.GetNextPot();

            OkObjectResult ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok.Value, Is.SameAs(expected));
            accountServiceMock.Verify(static service => service.GetNextPot(), Times.Once);
        }

        [Test]
        public void GivenAnAdministratorKey_WhenGettingNextPot_ThenAuthenticationFails()
        {
            SetAuthorisationHeader(AdministratorApiKey);

            Assert.Throws<AuthenticationException>(() => controller.GetNextPot());

            accountServiceMock.Verify(service => service.GetNextPot(), Times.Never);
        }

        [Test]
        public void GivenAServiceFailure_WhenGettingNextPot_ThenTheExceptionPropagates()
        {
            SetAuthorisationHeader(UserApiKey);
            accountServiceMock
                .Setup(service => service.GetNextPot())
                .Throws(new KeyNotFoundException("No account."));

            Assert.Throws<KeyNotFoundException>(() => controller.GetNextPot());
        }

        [Test]
        public void GivenAUserKey_WhenUpdatingPotLastOpenedAt_ThenTheServiceIsCalledWithRouteEmail()
        {
            SetAuthorisationHeader(UserApiKey);
            UpdatePotLastOpenedAtRequest request = new() { PotLastOpenedAt = PotLastOpenedAt };

            ActionResult result = controller.PutPotLastOpenedAt(AccountEmail, request);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
            accountServiceMock.Verify(service => service.UpdatePotLastOpenedAt(AccountEmail, request), Times.Once);
        }

        [Test]
        public void GivenNullRequest_WhenUpdatingPotLastOpenedAt_ThenBadRequestIsReturned()
        {
            ActionResult result = controller.PutPotLastOpenedAt(AccountEmail, null);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            accountServiceMock.Verify(
                static service => service.UpdatePotLastOpenedAt(It.IsAny<string>(), It.IsAny<UpdatePotLastOpenedAtRequest>()),
                Times.Never);
        }

        [Test]
        public void GivenAnAdministratorKey_WhenUpdatingPotLastOpenedAt_ThenAuthenticationFails()
        {
            SetAuthorisationHeader(AdministratorApiKey);

            Assert.Throws<AuthenticationException>(
                () => controller.PutPotLastOpenedAt(
                    AccountEmail,
                    new UpdatePotLastOpenedAtRequest { PotLastOpenedAt = PotLastOpenedAt }));

            accountServiceMock.Verify(
                service => service.UpdatePotLastOpenedAt(It.IsAny<string>(), It.IsAny<UpdatePotLastOpenedAtRequest>()),
                Times.Never);
        }

        [Test]
        public void GivenAServiceFailure_WhenUpdatingPotLastOpenedAt_ThenTheExceptionPropagates()
        {
            SetAuthorisationHeader(UserApiKey);
            accountServiceMock
                .Setup(service => service.UpdatePotLastOpenedAt(It.IsAny<string>(), It.IsAny<UpdatePotLastOpenedAtRequest>()))
                .Throws(new KeyNotFoundException("No account."));

            Assert.Throws<KeyNotFoundException>(
                () => controller.PutPotLastOpenedAt(
                    AccountEmail,
                    new UpdatePotLastOpenedAtRequest { PotLastOpenedAt = PotLastOpenedAt }));
        }

        private void SetAuthorisationHeader(string apiKey)
        {
            DefaultHttpContext context = new();
            if (apiKey is not null)
            {
                context.Request.Headers["Authorization"] = apiKey;
            }

            controller.ControllerContext = new ControllerContext { HttpContext = context };
        }

        private static AddAccountRequest BuildAddAccountRequest() => new()
        {
            Email = AccountEmail,
            Password = AccountPassword,
            PotLastOpenedAt = PotLastOpenedAt
        };
    }
}
