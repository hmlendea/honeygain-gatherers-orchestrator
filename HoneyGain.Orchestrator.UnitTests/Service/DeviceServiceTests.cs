using System;
using System.Collections.Generic;
using System.Linq;

using Moq;

using NUnit.Framework;

using NuciDAL.Repositories;

using NuciLog.Core;

using HoneyGain.Orchestrator.Api.Requests;
using HoneyGain.Orchestrator.Api.Responses;
using HoneyGain.Orchestrator.DataAccess.DataObjects;
using HoneyGain.Orchestrator.Service;

namespace HoneyGain.Orchestrator.UnitTests.Service
{
    [TestFixture]
    public class DeviceServiceTests
    {
        private static readonly Guid DeviceIdentifier = Guid.Parse("6ba7b810-9dad-11d1-80b4-00c04fd430c8");

        private static readonly Guid AccountIdentifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private static readonly Guid OtherAccountIdentifier = Guid.Parse("b58f0e2d-8c1c-4f7d-9a4e-2e6f3c5d1a7b");

        private static readonly string Name = "collector-alpha";

        private static readonly string AccountEmail = "ilarion.pintilie@nucilandia.ro";

        private static readonly string AccountPassword = "P@ssw0rd!";

        private static readonly DateTimeOffset PotLastOpenedAt =
            DateTimeOffset.Parse("2023-02-14T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly string OtherAccountEmail = "solaire@example.org";

        private static readonly int RetryIntervalMinutes = 15;

        private static readonly string CollectingNetwork = "Wifi";

        private static readonly int BatteryLevelLimit = 80;

        private static readonly string BlacklistedNetwork = "HomeNetwork";

        private static readonly string OtherBlacklistedNetwork = "CafeNetwork";

        private Mock<IFileRepository<Guid, AccountDataObject>> accountRepositoryMock;
        private Mock<IFileRepository<Guid, DeviceDataObject>> deviceRepositoryMock;
        private DeviceService deviceService;

        [SetUp]
        public void SetUp()
        {
            accountRepositoryMock = new Mock<IFileRepository<Guid, AccountDataObject>>();
            deviceRepositoryMock = new Mock<IFileRepository<Guid, DeviceDataObject>>();

            deviceService = new DeviceService(
                accountRepositoryMock.Object,
                deviceRepositoryMock.Object,
                new Mock<ILogger>().Object);
        }

        [Test]
        public void GivenAnExistingDevice_WhenGettingAccountsByDevice_ThenTheLinkedAccountsAreReturned()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier));
            accountRepositoryMock
                .Setup(static repository => repository.Get(AccountIdentifier))
                .Returns(BuildAccountDataObject(AccountIdentifier));

            GetAccountByDeviceResponse response = deviceService.GetAccountByDevice(Name);

            Assert.That(
                response.Name,
                Is.EqualTo(Name));
            Assert.That(
                response.AccountId,
                Is.EqualTo(AccountIdentifier));
            Assert.That(
                response.Email,
                Is.EqualTo(AccountEmail));
            Assert.That(
                response.Password,
                Is.EqualTo(AccountPassword));
            Assert.That(
                response.PotLastOpenedAt,
                Is.EqualTo(PotLastOpenedAt));
        }

        [Test]
        public void GivenAMissingDevice_WhenGettingAccountsByDevice_ThenAKeyNotFoundExceptionIsThrown()
        {
            SetupDevices();

            Assert.Throws<KeyNotFoundException>(() => deviceService.GetAccountByDevice(Name));
        }

        [Test]
        public void GivenANewDevice_WhenCreatingIt_ThenTheDeviceIsStoredWithAServerGeneratedIdentifier()
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier));

            deviceService.CreateDevice(BuildCreateDeviceRequest(Name, AccountEmail));

            deviceRepositoryMock.Verify(
                static repository => repository.Add(It.Is<DeviceDataObject>(static device =>
                    device.Id != Guid.Empty &&
                    device.Name == Name &&
                    device.AccountId == AccountIdentifier)),
                Times.Once);
            deviceRepositoryMock.Verify(
                static repository => repository.SaveChanges(),
                Times.Once);
        }

        [Test]
        public void GivenAnExistingDevice_WhenCreatingIt_ThenAnArgumentExceptionIsThrown()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier));
            SetupAccounts(BuildAccountDataObject(AccountIdentifier));

            CreateDeviceRequest request = BuildCreateDeviceRequest(Name, AccountEmail);

            Assert.Throws<ArgumentException>(() => deviceService.CreateDevice(request));

            deviceRepositoryMock.Verify(
                repository => repository.Add(It.IsAny<DeviceDataObject>()),
                Times.Never);
            deviceRepositoryMock.Verify(
                repository => repository.SaveChanges(),
                Times.Never);
        }

        [Test]
        public void GivenAMissingAccount_WhenCreatingADevice_ThenAKeyNotFoundExceptionIsThrown()
        {
            SetupDevices();
            SetupAccounts();

            CreateDeviceRequest request = BuildCreateDeviceRequest(Name, AccountEmail);

            Assert.Throws<KeyNotFoundException>(() => deviceService.CreateDevice(request));

            deviceRepositoryMock.Verify(
                repository => repository.Add(It.IsAny<DeviceDataObject>()),
                Times.Never);
            deviceRepositoryMock.Verify(
                repository => repository.SaveChanges(),
                Times.Never);
        }

        [Test]
        public void GivenAnExistingDevice_WhenChangingDeviceAccountByEmail_ThenTheLinkIsUpdated()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier));
            SetupAccounts(BuildAccountDataObject(AccountIdentifier), BuildAccountDataObject(OtherAccountIdentifier, OtherAccountEmail));

            deviceService.ChangeDeviceAccount(Name, BuildChangeDeviceAccountRequest(OtherAccountEmail));

            deviceRepositoryMock.Verify(
                static repository => repository.Update(It.Is<DeviceDataObject>(static device =>
                    device.Id == DeviceIdentifier &&
                    device.AccountId == OtherAccountIdentifier)),
                Times.Once);
            deviceRepositoryMock.Verify(
                static repository => repository.SaveChanges(),
                Times.Once);
        }

        [Test]
        public void GivenAMissingDevice_WhenChangingDeviceAccountByEmail_ThenAKeyNotFoundExceptionIsThrown()
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier));

            ChangeDeviceAccountRequest request = BuildChangeDeviceAccountRequest(AccountEmail);

            Assert.Throws<KeyNotFoundException>(() => deviceService.ChangeDeviceAccount(Name, request));

            deviceRepositoryMock.Verify(
                repository => repository.Add(It.IsAny<DeviceDataObject>()),
                Times.Never);
            deviceRepositoryMock.Verify(
                repository => repository.Update(It.IsAny<DeviceDataObject>()),
                Times.Never);
            deviceRepositoryMock.Verify(
                repository => repository.SaveChanges(),
                Times.Never);
        }

        [Test]
        public void GivenAMissingAccount_WhenChangingDeviceAccountByEmail_ThenAKeyNotFoundExceptionIsThrown()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier));
            SetupAccounts(BuildAccountDataObject(AccountIdentifier));

            ChangeDeviceAccountRequest request = BuildChangeDeviceAccountRequest(OtherAccountEmail);

            Assert.Throws<KeyNotFoundException>(() => deviceService.ChangeDeviceAccount(Name, request));

            deviceRepositoryMock.Verify(
                repository => repository.Update(It.IsAny<DeviceDataObject>()),
                Times.Never);
            deviceRepositoryMock.Verify(
                repository => repository.Add(It.IsAny<DeviceDataObject>()),
                Times.Never);
            deviceRepositoryMock.Verify(
                repository => repository.SaveChanges(),
                Times.Never);
        }

        [Test]
        public void GivenANewDeviceWithoutSettings_WhenCreatingIt_ThenTheDefaultSettingsAreStored()
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier));

            deviceService.CreateDevice(BuildCreateDeviceRequest(Name, AccountEmail));

            deviceRepositoryMock.Verify(
                static repository => repository.Add(It.Is<DeviceDataObject>(static device =>
                    device.Settings.RetryIntervalMinutes == 10 &&
                    device.Settings.CollectingNetwork == "Any" &&
                    device.Settings.BatteryLevelLimit == 50 &&
                    !device.Settings.AllowCollectingOnMobileDataWhileRoaming &&
                    device.Settings.WifiSsidBlacklist.Count == 0)),
                Times.Once);
        }

        [Test]
        public void GivenANewDeviceWithSettings_WhenCreatingIt_ThenTheProvidedSettingsAreStored()
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier));

            deviceService.CreateDevice(
                BuildCreateDeviceRequest(Name, AccountEmail, BuildDeviceSettingsRequest()));

            deviceRepositoryMock.Verify(
                static repository => repository.Add(It.Is<DeviceDataObject>(static device =>
                    device.Settings.RetryIntervalMinutes == RetryIntervalMinutes &&
                    device.Settings.CollectingNetwork == CollectingNetwork &&
                    device.Settings.BatteryLevelLimit == BatteryLevelLimit &&
                    device.Settings.AllowCollectingOnMobileDataWhileRoaming &&
                    device.Settings.WifiSsidBlacklist.SequenceEqual(
                        new[] { BlacklistedNetwork, OtherBlacklistedNetwork }))),
                Times.Once);
        }

        [Test]
        public void GivenAnExistingDevice_WhenGettingItsSettings_ThenTheStoredSettingsAreReturned()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier, BuildDeviceSettingsDataObject()));

            GetDeviceSettingsResponse response = deviceService.GetDeviceSettings(Name);

            Assert.That(
                response.RetryIntervalMinutes,
                Is.EqualTo(RetryIntervalMinutes));
            Assert.That(
                response.CollectingNetwork,
                Is.EqualTo(CollectingNetwork));
            Assert.That(
                response.BatteryLevelLimit,
                Is.EqualTo(BatteryLevelLimit));
            Assert.That(
                response.AllowCollectingOnMobileDataWhileRoaming,
                Is.True);
            Assert.That(
                response.WifiSsidBlacklist,
                Is.EqualTo(new[] { BlacklistedNetwork, OtherBlacklistedNetwork }));
        }

        [Test]
        public void GivenAMissingDevice_WhenGettingItsSettings_ThenAKeyNotFoundExceptionIsThrown()
        {
            SetupDevices();

            Assert.Throws<KeyNotFoundException>(() => deviceService.GetDeviceSettings(Name));
        }

        [Test]
        public void GivenAnExistingDevice_WhenChangingItsSettings_ThenTheStoredSettingsAreUpdated()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier));

            deviceService.ChangeDeviceSettings(Name, BuildDeviceSettingsRequest());

            deviceRepositoryMock.Verify(
                static repository => repository.Update(It.Is<DeviceDataObject>(static device =>
                    device.Settings.RetryIntervalMinutes == RetryIntervalMinutes &&
                    device.Settings.CollectingNetwork == CollectingNetwork &&
                    device.Settings.BatteryLevelLimit == BatteryLevelLimit &&
                    device.Settings.AllowCollectingOnMobileDataWhileRoaming &&
                    device.Settings.WifiSsidBlacklist.SequenceEqual(
                        new[] { BlacklistedNetwork, OtherBlacklistedNetwork }))),
                Times.Once);
            deviceRepositoryMock.Verify(
                static repository => repository.SaveChanges(),
                Times.Once);
        }

        [Test]
        public void GivenUnspecifiedSettings_WhenChangingTheSettings_ThenTheExistingSettingsArePreserved()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier, BuildDeviceSettingsDataObject()));

            deviceService.ChangeDeviceSettings(Name, new DeviceSettingsRequest());

            deviceRepositoryMock.Verify(
                static repository => repository.Update(It.Is<DeviceDataObject>(static device =>
                    device.Settings.RetryIntervalMinutes == RetryIntervalMinutes &&
                    device.Settings.CollectingNetwork == CollectingNetwork &&
                    device.Settings.BatteryLevelLimit == BatteryLevelLimit &&
                    device.Settings.AllowCollectingOnMobileDataWhileRoaming &&
                    device.Settings.WifiSsidBlacklist.SequenceEqual(
                        new[] { BlacklistedNetwork, OtherBlacklistedNetwork }))),
                Times.Once);
        }

        [Test]
        public void GivenSomeSettings_WhenChangingTheSettings_ThenOnlyTheProvidedSettingsAreUpdated()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier, BuildDeviceSettingsDataObject()));

            DeviceSettingsRequest request = new()
            {
                BatteryLevelLimit = 30
            };

            deviceService.ChangeDeviceSettings(Name, request);

            deviceRepositoryMock.Verify(
                static repository => repository.Update(It.Is<DeviceDataObject>(static device =>
                    device.Settings.RetryIntervalMinutes == RetryIntervalMinutes &&
                    device.Settings.CollectingNetwork == CollectingNetwork &&
                    device.Settings.BatteryLevelLimit == 30 &&
                    device.Settings.AllowCollectingOnMobileDataWhileRoaming &&
                    device.Settings.WifiSsidBlacklist.SequenceEqual(
                        new[] { BlacklistedNetwork, OtherBlacklistedNetwork }))),
                Times.Once);
        }

        [Test]
        public void GivenAMissingDevice_WhenChangingItsSettings_ThenAKeyNotFoundExceptionIsThrown()
        {
            SetupDevices();

            DeviceSettingsRequest request = BuildDeviceSettingsRequest();

            Assert.Throws<KeyNotFoundException>(() => deviceService.ChangeDeviceSettings(Name, request));

            deviceRepositoryMock.Verify(
                repository => repository.Update(It.IsAny<DeviceDataObject>()),
                Times.Never);
            deviceRepositoryMock.Verify(
                repository => repository.SaveChanges(),
                Times.Never);
        }

        [Test]
        public void GivenANonPositiveRetryInterval_WhenChangingTheSettings_ThenAnArgumentExceptionIsThrown()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier));

            DeviceSettingsRequest request = BuildDeviceSettingsRequest();
            request.RetryIntervalMinutes = 0;

            Assert.Throws<ArgumentException>(() => deviceService.ChangeDeviceSettings(Name, request));

            deviceRepositoryMock.Verify(
                repository => repository.Update(It.IsAny<DeviceDataObject>()),
                Times.Never);
        }

        [Test]
        public void GivenABatteryLevelLimitOutsideTheAcceptedRange_WhenChangingTheSettings_ThenAnArgumentExceptionIsThrown()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier));

            DeviceSettingsRequest request = BuildDeviceSettingsRequest();
            request.BatteryLevelLimit = 101;

            Assert.Throws<ArgumentException>(() => deviceService.ChangeDeviceSettings(Name, request));

            deviceRepositoryMock.Verify(
                repository => repository.Update(It.IsAny<DeviceDataObject>()),
                Times.Never);
        }

        [Test]
        public void GivenAnUnsupportedCollectingNetwork_WhenChangingTheSettings_ThenAnArgumentExceptionIsThrown()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier));

            DeviceSettingsRequest request = BuildDeviceSettingsRequest();
            request.CollectingNetwork = "Satellite";

            Assert.Throws<ArgumentException>(() => deviceService.ChangeDeviceSettings(Name, request));

            deviceRepositoryMock.Verify(
                repository => repository.Update(It.IsAny<DeviceDataObject>()),
                Times.Never);
        }

        [Test]
        public void GivenABlankWifiSsid_WhenChangingTheSettings_ThenAnArgumentExceptionIsThrown()
        {
            SetupDevices(BuildDeviceDataObject(AccountIdentifier));

            DeviceSettingsRequest request = BuildDeviceSettingsRequest();
            request.WifiSsidBlacklist = ["HomeNetwork", " "];

            Assert.Throws<ArgumentException>(() => deviceService.ChangeDeviceSettings(Name, request));

            deviceRepositoryMock.Verify(
                repository => repository.Update(It.IsAny<DeviceDataObject>()),
                Times.Never);
        }

        private void SetupAccounts(params AccountDataObject[] accounts)
            => accountRepositoryMock
                .Setup(repository => repository.Find(It.IsAny<Func<AccountDataObject, bool>>()))
                .Returns<Func<AccountDataObject, bool>>(predicate => accounts.Where(predicate).ToList());

        private void SetupDevices(params DeviceDataObject[] devices)
            => deviceRepositoryMock
                .Setup(repository => repository.Find(It.IsAny<Func<DeviceDataObject, bool>>()))
                .Returns<Func<DeviceDataObject, bool>>(predicate => devices.Where(predicate).ToList());

        private static AccountDataObject BuildAccountDataObject(Guid identifier) => new()
        {
            Id = identifier,
            Email = AccountEmail,
            Password = AccountPassword,
            PotLastOpenedAt = PotLastOpenedAt
        };

        private static AccountDataObject BuildAccountDataObject(Guid identifier, string email) => new()
        {
            Id = identifier,
            Email = email,
            Password = AccountPassword
        };

        private static DeviceDataObject BuildDeviceDataObject(Guid accountId) => new()
        {
            Id = DeviceIdentifier,
            Name = Name,
            AccountId = accountId
        };

        private static DeviceDataObject BuildDeviceDataObject(
            Guid accountId,
            DeviceSettingsDataObject settings) => new()
        {
            Id = DeviceIdentifier,
            Name = Name,
            AccountId = accountId,
            Settings = settings
        };

        private static DeviceSettingsDataObject BuildDeviceSettingsDataObject() => new()
        {
            RetryIntervalMinutes = RetryIntervalMinutes,
            CollectingNetwork = CollectingNetwork,
            BatteryLevelLimit = BatteryLevelLimit,
            AllowCollectingOnMobileDataWhileRoaming = true,
            WifiSsidBlacklist = [BlacklistedNetwork, OtherBlacklistedNetwork]
        };

        private static DeviceSettingsRequest BuildDeviceSettingsRequest() => new()
        {
            RetryIntervalMinutes = RetryIntervalMinutes,
            CollectingNetwork = CollectingNetwork,
            BatteryLevelLimit = BatteryLevelLimit,
            AllowCollectingOnMobileDataWhileRoaming = true,
            WifiSsidBlacklist = [BlacklistedNetwork, OtherBlacklistedNetwork]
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

        private static ChangeDeviceAccountRequest BuildChangeDeviceAccountRequest(string email) => new()
        {
            Email = email
        };
    }
}
