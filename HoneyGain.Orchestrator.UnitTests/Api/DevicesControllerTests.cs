using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Authentication;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Moq;

using NUnit.Framework;

using HoneyGain.Orchestrator.Api.Controllers;
using HoneyGain.Orchestrator.Api.Requests;
using HoneyGain.Orchestrator.Api.Responses;
using HoneyGain.Orchestrator.Configuration;
using HoneyGain.Orchestrator.Service;

namespace HoneyGain.Orchestrator.UnitTests.Api
{
    [TestFixture]
    public class DevicesControllerTests
    {
        private static readonly string AdministratorApiKey = "admin-key";

        private static readonly string UserApiKey = "user-key";

        private static readonly string Name = "collector-alpha";

        private static readonly string AccountEmail = "ilarion.pintilie@nucilandia.ro";

        private static readonly string AccountPassword = "P@ssw0rd!";

        private static readonly DateTimeOffset PotLastOpenedAt =
            DateTimeOffset.Parse("2023-02-14T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly Guid DeviceIdentifier = Guid.Parse("6ba7b810-9dad-11d1-80b4-00c04fd430c8");

        private static readonly Guid AccountIdentifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private Mock<IDeviceService> deviceServiceMock;

        private DevicesController controller;

        [SetUp]
        public void SetUp()
        {
            deviceServiceMock = new Mock<IDeviceService>();
            controller = new DevicesController(
                deviceServiceMock.Object,
                new SecuritySettings
                {
                    AdministratorApiKey = AdministratorApiKey,
                    UserApiKey = UserApiKey
                });
        }

        [Test]
        public void GivenAUserKey_WhenGettingByName_ThenTheServiceResultIsReturned()
        {
            SetAuthorisationHeader(UserApiKey);
            GetAccountByDeviceResponse expected = new()
            {
                DeviceId = DeviceIdentifier,
                Name = Name,
                AccountId = AccountIdentifier,
                Email = AccountEmail,
                Password = AccountPassword,
                PotLastOpenedAt = PotLastOpenedAt
            };
            deviceServiceMock.Setup(static service => service.GetAccountByDevice(Name)).Returns(expected);

            ActionResult result = controller.Get(Name);

            OkObjectResult ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok.Value, Is.SameAs(expected));
        }

        [Test]
        public void GivenAnAdministratorKey_WhenGettingByName_ThenAuthenticationFails()
        {
            SetAuthorisationHeader(AdministratorApiKey);

            Assert.Throws<AuthenticationException>(() => controller.Get(Name));

            deviceServiceMock.Verify(service => service.GetAccountByDevice(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void GivenAServiceFailure_WhenGettingByName_ThenTheExceptionPropagates()
        {
            SetAuthorisationHeader(UserApiKey);
            deviceServiceMock
                .Setup(service => service.GetAccountByDevice(Name))
                .Throws(new KeyNotFoundException("No device."));

            Assert.Throws<KeyNotFoundException>(() => controller.Get(Name));
        }

        [Test]
        public void GivenAnAdministratorKey_WhenPostingDevice_ThenTheServiceIsCalledAndOkIsReturned()
        {
            SetAuthorisationHeader(AdministratorApiKey);
            CreateDeviceRequest request = new() { Name = Name, Email = AccountEmail };

            ActionResult result = controller.Post(request);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
            deviceServiceMock.Verify(service => service.CreateDevice(request), Times.Once);
        }

        [Test]
        public void GivenAUserKey_WhenPostingDevice_ThenAuthenticationFails()
        {
            SetAuthorisationHeader(UserApiKey);

            Assert.Throws<AuthenticationException>(
                () => controller.Post(new CreateDeviceRequest { Name = Name, Email = AccountEmail }));

            deviceServiceMock.Verify(service => service.CreateDevice(It.IsAny<CreateDeviceRequest>()), Times.Never);
        }

        [Test]
        public void GivenNullRequest_WhenPostingDevice_ThenBadRequestIsReturned()
        {
            ActionResult result = controller.Post(null);

            BadRequestObjectResult badRequest = result as BadRequestObjectResult;
            Assert.That(badRequest, Is.Not.Null);
            Assert.That(badRequest.StatusCode, Is.EqualTo((int)HttpStatusCode.BadRequest));
            deviceServiceMock.Verify(static service => service.CreateDevice(It.IsAny<CreateDeviceRequest>()), Times.Never);
        }

        [Test]
        public void GivenAnAdministratorKey_WhenPuttingAccount_ThenTheServiceIsCalled()
        {
            SetAuthorisationHeader(AdministratorApiKey);
            ChangeDeviceAccountRequest request = new() { Email = AccountEmail };

            ActionResult result = controller.PutAccount(Name, request);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
            deviceServiceMock.Verify(service => service.ChangeDeviceAccount(Name, request), Times.Once);
        }

        [Test]
        public void GivenAUserKey_WhenPuttingAccount_ThenAuthenticationFails()
        {
            SetAuthorisationHeader(UserApiKey);

            Assert.Throws<AuthenticationException>(
                () => controller.PutAccount(Name, new ChangeDeviceAccountRequest { Email = AccountEmail }));

            deviceServiceMock.Verify(
                service => service.ChangeDeviceAccount(It.IsAny<string>(), It.IsAny<ChangeDeviceAccountRequest>()),
                Times.Never);
        }

        [Test]
        public void GivenNullRequest_WhenPuttingAccount_ThenBadRequestIsReturned()
        {
            ActionResult result = controller.PutAccount(Name, null);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            deviceServiceMock.Verify(
                static service => service.ChangeDeviceAccount(It.IsAny<string>(), It.IsAny<ChangeDeviceAccountRequest>()),
                Times.Never);
        }

        [Test]
        public void GivenAServiceFailure_WhenPuttingAccount_ThenTheExceptionPropagates()
        {
            SetAuthorisationHeader(AdministratorApiKey);
            deviceServiceMock
                .Setup(service => service.ChangeDeviceAccount(It.IsAny<string>(), It.IsAny<ChangeDeviceAccountRequest>()))
                .Throws(new ArgumentException("No account."));

            Assert.Throws<ArgumentException>(
                () => controller.PutAccount(Name, new ChangeDeviceAccountRequest { Email = AccountEmail }));
        }

        [Test]
        public void GivenAUserKey_WhenGettingSettings_ThenTheServiceResultIsReturned()
        {
            SetAuthorisationHeader(UserApiKey);
            GetDeviceSettingsResponse expected = new()
            {
                RetryIntervalMinutes = 15,
                CollectingNetwork = "Wifi",
                BatteryLevelLimit = 80,
                AllowCollectingOnMobileDataWhileRoaming = true,
                WifiSsidBlacklist = ["HomeNetwork"]
            };
            deviceServiceMock.Setup(static service => service.GetDeviceSettings(Name)).Returns(expected);

            ActionResult result = controller.GetSettings(Name);

            OkObjectResult ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok.Value, Is.SameAs(expected));
        }

        [Test]
        public void GivenAnAdministratorKey_WhenGettingSettings_ThenAuthenticationFails()
        {
            SetAuthorisationHeader(AdministratorApiKey);

            Assert.Throws<AuthenticationException>(() => controller.GetSettings(Name));

            deviceServiceMock.Verify(service => service.GetDeviceSettings(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void GivenAServiceFailure_WhenGettingSettings_ThenTheExceptionPropagates()
        {
            SetAuthorisationHeader(UserApiKey);
            deviceServiceMock
                .Setup(service => service.GetDeviceSettings(Name))
                .Throws(new KeyNotFoundException("No device."));

            Assert.Throws<KeyNotFoundException>(() => controller.GetSettings(Name));
        }

        [Test]
        public void GivenAUserKey_WhenPuttingSettings_ThenTheServiceIsCalled()
        {
            SetAuthorisationHeader(UserApiKey);
            DeviceSettingsRequest request = new() { BatteryLevelLimit = 42 };

            ActionResult result = controller.PutSettings(Name, request);

            Assert.That(result, Is.TypeOf<OkObjectResult>());
            deviceServiceMock.Verify(service => service.ChangeDeviceSettings(Name, request), Times.Once);
        }

        [Test]
        public void GivenAnAdministratorKey_WhenPuttingSettings_ThenAuthenticationFails()
        {
            SetAuthorisationHeader(AdministratorApiKey);

            Assert.Throws<AuthenticationException>(
                () => controller.PutSettings(Name, new DeviceSettingsRequest()));

            deviceServiceMock.Verify(
                service => service.ChangeDeviceSettings(It.IsAny<string>(), It.IsAny<DeviceSettingsRequest>()),
                Times.Never);
        }

        [Test]
        public void GivenNullRequest_WhenPuttingSettings_ThenBadRequestIsReturned()
        {
            ActionResult result = controller.PutSettings(Name, null);

            Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
            deviceServiceMock.Verify(
                static service => service.ChangeDeviceSettings(It.IsAny<string>(), It.IsAny<DeviceSettingsRequest>()),
                Times.Never);
        }

        [Test]
        public void GivenAServiceFailure_WhenPuttingSettings_ThenTheExceptionPropagates()
        {
            SetAuthorisationHeader(UserApiKey);
            deviceServiceMock
                .Setup(service => service.ChangeDeviceSettings(It.IsAny<string>(), It.IsAny<DeviceSettingsRequest>()))
                .Throws(new ArgumentException("Invalid settings."));

            Assert.Throws<ArgumentException>(() => controller.PutSettings(Name, new DeviceSettingsRequest()));
        }

        [Test]
        public void GivenAHmacHeader_WhenGettingByName_ThenTheTokenIsDecodedOntoTheRequest()
        {
            SetAuthorisationHeader(UserApiKey);
            HttpContext context = controller.ControllerContext.HttpContext;
            context.Request.Headers["X-HMAC"] = "token%20value";
            deviceServiceMock
                .Setup(static service => service.GetAccountByDevice(Name))
                .Returns(new GetAccountByDeviceResponse());

            controller.Get(Name);

            deviceServiceMock.Verify(
                static service => service.GetAccountByDevice(
                    It.Is<string>(static name => name == Name)),
                Times.Once);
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
    }
}
