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
using HoneyGain.Orchestrator.Logging;
using HoneyGain.Orchestrator.Service;

namespace HoneyGain.Orchestrator.UnitTests.Service
{
    [TestFixture]
    public class DeviceServiceBranchTests
    {
        private static readonly Guid DeviceIdentifier = Guid.Parse("6ba7b810-9dad-11d1-80b4-00c04fd430c8");

        private static readonly Guid SecondDeviceIdentifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private static readonly Guid AccountIdentifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private static readonly Guid OtherAccountIdentifier = Guid.Parse("b58f0e2d-8c1c-4f7d-9a4e-2e6f3c5d1a7b");

        private static readonly string Name = "collector-alpha";

        private static readonly string OtherName = "collector-beta";

        private static readonly string AccountEmail = "ilarion.pintilie@nucilandia.ro";

        private static readonly string AccountPassword = "P@ssw0rd!";

        private static readonly string OtherAccountPassword = "Silver56";

        private static readonly DateTimeOffset PotLastOpenedAt =
            DateTimeOffset.Parse("2023-02-14T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly string OtherAccountEmail = "solaire@example.org";

        private static readonly int RetryIntervalMinutes = 15;

        private static readonly int BatteryLevelLimit = 80;

        private static readonly string BlacklistedNetwork = "HomeNetwork";

        private static readonly string OtherBlacklistedNetwork = "CafeNetwork";

        private Mock<IFileRepository<Guid, AccountDataObject>> accountRepositoryMock;

        private Mock<IFileRepository<Guid, DeviceDataObject>> deviceRepositoryMock;

        private Mock<ILogger> loggerMock;

        private DeviceService deviceService;

        [SetUp]
        public void SetUp()
        {
            accountRepositoryMock = new Mock<IFileRepository<Guid, AccountDataObject>>();
            deviceRepositoryMock = new Mock<IFileRepository<Guid, DeviceDataObject>>();
            loggerMock = new Mock<ILogger>();

            deviceService = new DeviceService(
                accountRepositoryMock.Object,
                deviceRepositoryMock.Object,
                loggerMock.Object);
        }

        [Test]
        public void GivenAnExistingDevice_WhenGettingAccountByDevice_ThenDeviceIdAndStartedSuccessAreReturnedAndLogged()
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier));
            SetupAccountById(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, PotLastOpenedAt));

            GetAccountByDeviceResponse response = deviceService.GetAccountByDevice(Name);

            Assert.That(response.DeviceId, Is.EqualTo(DeviceIdentifier));
            Assert.That(response.Name, Is.EqualTo(Name));
            Assert.That(response.AccountId, Is.EqualTo(AccountIdentifier));
            Assert.That(response.Email, Is.EqualTo(AccountEmail));
            Assert.That(response.Password, Is.EqualTo(AccountPassword));
            Assert.That(response.PotLastOpenedAt, Is.EqualTo(PotLastOpenedAt));
            VerifyStartedAndSuccess(nameof(MyOperation.GetAccountByDevice));
        }

        [TestCase("COLLECTOR-ALPHA")]
        [TestCase("Collector-Alpha")]
        public void GivenAnExistingDevice_WhenGettingAccountByDifferentCasing_ThenTheDeviceIsFound(string name)
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier));
            SetupAccountById(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));

            GetAccountByDeviceResponse response = deviceService.GetAccountByDevice(name);

            Assert.That(response.DeviceId, Is.EqualTo(DeviceIdentifier));
            Assert.That(response.PotLastOpenedAt, Is.Null);
        }

        [Test]
        public void GivenAMissingAccount_WhenGettingAccountByDevice_ThenTheRepositoryExceptionPropagates()
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier));
            accountRepositoryMock
                .Setup(repository => repository.Get(AccountIdentifier))
                .Throws(new KeyNotFoundException("Account missing."));

            Assert.Throws<KeyNotFoundException>(() => deviceService.GetAccountByDevice(Name));

            VerifyFailureLogged(nameof(MyOperation.GetAccountByDevice));
        }

        [Test]
        public void GivenARepositoryFailureOnFind_WhenGettingAccountByDevice_ThenTheExceptionIsLoggedAndRethrown()
        {
            InvalidOperationException failure = new("Find failed.");
            deviceRepositoryMock
                .Setup(repository => repository.Find(It.IsAny<Func<DeviceDataObject, bool>>()))
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => deviceService.GetAccountByDevice(Name));

            Assert.That(exception, Is.SameAs(failure));
            VerifyFailureLogged(nameof(MyOperation.GetAccountByDevice));
        }

        [Test]
        public void GivenDuplicateDeviceNames_WhenGettingAccountByDevice_ThenTheFirstDeviceIsUsed()
        {
            SetupDevices(
                BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier),
                BuildDeviceDataObject(SecondDeviceIdentifier, Name, OtherAccountIdentifier));
            SetupAccountById(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));
            SetupAccountById(BuildAccountDataObject(OtherAccountIdentifier, OtherAccountEmail, OtherAccountPassword, null));

            GetAccountByDeviceResponse response = deviceService.GetAccountByDevice(Name);

            Assert.That(response.DeviceId, Is.EqualTo(DeviceIdentifier));
            Assert.That(response.AccountId, Is.EqualTo(AccountIdentifier));
        }

        [TestCase("COLLECTOR-ALPHA")]
        [TestCase("Collector-Alpha")]
        public void GivenAnExistingDeviceName_WhenCreatingWithDifferentCasing_ThenAnArgumentExceptionIsThrown(string name)
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier));
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));

            Assert.Throws<ArgumentException>(
                () => deviceService.CreateDevice(BuildCreateDeviceRequest(name, AccountEmail)));

            deviceRepositoryMock.Verify(repository => repository.Add(It.IsAny<DeviceDataObject>()), Times.Never);
            VerifyFailureLogged(nameof(MyOperation.CreateDevice));
        }

        [Test]
        public void GivenANewDevice_WhenCreatingWithDifferentEmailCasing_ThenTheAccountIsLinkedAndSuccessIsLogged()
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));

            deviceService.CreateDevice(BuildCreateDeviceRequest(Name, "ILARION.PINTILIE@NUCILANDIA.RO"));

            deviceRepositoryMock.Verify(
                static repository => repository.Add(It.Is<DeviceDataObject>(static device => device.AccountId == AccountIdentifier)),
                Times.Once);
            VerifyStartedAndSuccess(nameof(MyOperation.CreateDevice));
        }

        [Test]
        public void GivenARepositoryFailureOnAdd_WhenCreatingDevice_ThenTheExceptionIsLoggedAndRethrown()
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));
            InvalidOperationException failure = new("Add failed.");
            deviceRepositoryMock
                .Setup(repository => repository.Add(It.IsAny<DeviceDataObject>()))
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => deviceService.CreateDevice(BuildCreateDeviceRequest(Name, AccountEmail)));

            Assert.That(exception, Is.SameAs(failure));
            VerifyFailureLogged(nameof(MyOperation.CreateDevice));
            deviceRepositoryMock.Verify(repository => repository.SaveChanges(), Times.Never);
        }

        [Test]
        public void GivenARepositoryFailureOnSave_WhenCreatingDevice_ThenTheExceptionIsLoggedAndRethrown()
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));
            InvalidOperationException failure = new("Save failed.");
            deviceRepositoryMock
                .Setup(repository => repository.SaveChanges())
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => deviceService.CreateDevice(BuildCreateDeviceRequest(Name, AccountEmail)));

            Assert.That(exception, Is.SameAs(failure));
            VerifyFailureLogged(nameof(MyOperation.CreateDevice));
        }

        [TestCase(0)]
        [TestCase(-4)]
        public void GivenANewDeviceWithInvalidRetryInterval_WhenCreatingIt_ThenAnArgumentExceptionIsThrown(int retryIntervalMinutes)
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));
            DeviceSettingsRequest settings = BuildDeviceSettingsRequest();
            settings.RetryIntervalMinutes = retryIntervalMinutes;

            Assert.Throws<ArgumentException>(
                () => deviceService.CreateDevice(BuildCreateDeviceRequest(Name, AccountEmail, settings)));

            deviceRepositoryMock.Verify(repository => repository.Add(It.IsAny<DeviceDataObject>()), Times.Never);
        }

        [TestCase(0)]
        [TestCase(101)]
        [TestCase(-1)]
        public void GivenANewDeviceWithInvalidBatteryLimit_WhenCreatingIt_ThenAnArgumentExceptionIsThrown(int batteryLevelLimit)
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));
            DeviceSettingsRequest settings = BuildDeviceSettingsRequest();
            settings.BatteryLevelLimit = batteryLevelLimit;

            Assert.Throws<ArgumentException>(
                () => deviceService.CreateDevice(BuildCreateDeviceRequest(Name, AccountEmail, settings)));

            deviceRepositoryMock.Verify(repository => repository.Add(It.IsAny<DeviceDataObject>()), Times.Never);
        }

        [TestCase("Satellite")]
        [TestCase("")]
        [TestCase("3")]
        [TestCase("-1")]
        public void GivenANewDeviceWithUnsupportedNetwork_WhenCreatingIt_ThenAnArgumentExceptionIsThrown(string collectingNetwork)
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));
            DeviceSettingsRequest settings = BuildDeviceSettingsRequest();
            settings.CollectingNetwork = collectingNetwork;

            Assert.Throws<ArgumentException>(
                () => deviceService.CreateDevice(BuildCreateDeviceRequest(Name, AccountEmail, settings)));

            deviceRepositoryMock.Verify(repository => repository.Add(It.IsAny<DeviceDataObject>()), Times.Never);
        }

        [TestCase("wifi")]
        [TestCase("WIFI")]
        [TestCase("0")]
        [TestCase("mobiledata")]
        [TestCase("1")]
        [TestCase("any")]
        [TestCase("2")]
        [TestCase(" Any ")]
        public void GivenANewDeviceWithNetworkAlias_WhenCreatingIt_ThenTheCanonicalNetworkIsStored(string collectingNetwork)
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));
            DeviceSettingsRequest settings = BuildDeviceSettingsRequest();
            settings.CollectingNetwork = collectingNetwork;

            deviceService.CreateDevice(BuildCreateDeviceRequest(Name, AccountEmail, settings));

            deviceRepositoryMock.Verify(
                repository => repository.Add(It.Is<DeviceDataObject>(device =>
                    device.Settings.CollectingNetwork == CollectingNetworkName(collectingNetwork.Trim()))),
                Times.Once);
        }

        [Test]
        public void GivenANewDeviceWithPartialSettings_WhenCreatingIt_ThenDefaultsFillTheUnspecifiedFields()
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));

            deviceService.CreateDevice(
                BuildCreateDeviceRequest(Name, AccountEmail, new DeviceSettingsRequest { BatteryLevelLimit = 42 }));

            deviceRepositoryMock.Verify(
                static repository => repository.Add(It.Is<DeviceDataObject>(static device =>
                    device.Settings.RetryIntervalMinutes == 10 &&
                    device.Settings.CollectingNetwork == "Any" &&
                    device.Settings.BatteryLevelLimit == 42 &&
                    device.Settings.AllowCollectingOnMobileDataWhileRoaming == false &&
                    device.Settings.WifiSsidBlacklist.Count == 0)),
                Times.Once);
        }

        [Test]
        public void GivenANewDeviceWithEmptySettings_WhenCreatingIt_ThenAllDefaultsAreStored()
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));

            deviceService.CreateDevice(
                BuildCreateDeviceRequest(Name, AccountEmail, new DeviceSettingsRequest()));

            deviceRepositoryMock.Verify(
                static repository => repository.Add(It.Is<DeviceDataObject>(static device =>
                    device.Settings.RetryIntervalMinutes == 10 &&
                    device.Settings.CollectingNetwork == "Any" &&
                    device.Settings.BatteryLevelLimit == 50 &&
                    device.Settings.WifiSsidBlacklist.Count == 0)),
                Times.Once);
        }

        [Test]
        public void GivenTwoNewDevices_WhenCreatingThem_ThenDistinctIdentifiersAreGenerated()
        {
            SetupDevices();
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null));
            List<Guid> identifiers = [];

            deviceService.CreateDevice(BuildCreateDeviceRequest(Name, AccountEmail));
            deviceService.CreateDevice(BuildCreateDeviceRequest(OtherName, AccountEmail));

            deviceRepositoryMock.Verify(
                repository => repository.Add(It.Is<DeviceDataObject>(device => CaptureIdentifier(device, identifiers))),
                Times.Exactly(2));
            Assert.That(identifiers[0], Is.Not.EqualTo(Guid.Empty));
            Assert.That(identifiers[0], Is.Not.EqualTo(identifiers[1]));
        }

        [Test]
        public void GivenBothMissing_WhenChangingDeviceAccount_ThenTheAccountIsReportedFirst()
        {
            SetupDevices();
            SetupAccounts();

            KeyNotFoundException exception = Assert.Throws<KeyNotFoundException>(
                () => deviceService.ChangeDeviceAccount(Name, BuildChangeDeviceAccountRequest(AccountEmail)));

            Assert.That(exception.Message, Does.Contain(AccountEmail));
            VerifyFailureLogged(nameof(MyOperation.ChangeDeviceAccount));
        }

        [TestCase("ILARION.PINTILIE@NUCILANDIA.RO")]
        [TestCase("solaire@example.org")]
        public void GivenAnExistingDevice_WhenChangingAccountWithMatchingEmail_ThenTheLinkIsUpdated(string email)
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier));
            SetupAccounts(
                BuildAccountDataObject(AccountIdentifier, AccountEmail, AccountPassword, null),
                BuildAccountDataObject(OtherAccountIdentifier, OtherAccountEmail, OtherAccountPassword, null));

            deviceService.ChangeDeviceAccount(Name, BuildChangeDeviceAccountRequest(email));

            Guid expected = AccountIdentifier;
            if (email.Equals(OtherAccountEmail, StringComparison.OrdinalIgnoreCase))
            {
                expected = OtherAccountIdentifier;
            }
            deviceRepositoryMock.Verify(
                repository => repository.Update(It.Is<DeviceDataObject>(device => device.AccountId == expected)),
                Times.Once);
            VerifyStartedAndSuccess(nameof(MyOperation.ChangeDeviceAccount));
        }

        [Test]
        public void GivenARepositoryFailureOnUpdate_WhenChangingDeviceAccount_ThenTheExceptionIsLoggedAndRethrown()
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier));
            SetupAccounts(BuildAccountDataObject(OtherAccountIdentifier, OtherAccountEmail, OtherAccountPassword, null));
            InvalidOperationException failure = new("Update failed.");
            deviceRepositoryMock
                .Setup(repository => repository.Update(It.IsAny<DeviceDataObject>()))
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => deviceService.ChangeDeviceAccount(Name, BuildChangeDeviceAccountRequest(OtherAccountEmail)));

            Assert.That(exception, Is.SameAs(failure));
            VerifyFailureLogged(nameof(MyOperation.ChangeDeviceAccount));
        }

        [Test]
        public void GivenStoredSettings_WhenGettingDeviceSettings_ThenStartedAndSuccessWithDeviceIdAreLogged()
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));

            GetDeviceSettingsResponse response = deviceService.GetDeviceSettings(Name);

            Assert.That(response.RetryIntervalMinutes, Is.EqualTo(RetryIntervalMinutes));
            Assert.That(response.CollectingNetwork, Is.EqualTo("Wifi"));
            Assert.That(response.BatteryLevelLimit, Is.EqualTo(BatteryLevelLimit));
            Assert.That(response.AllowCollectingOnMobileDataWhileRoaming, Is.True);
            Assert.That(response.WifiSsidBlacklist, Is.EqualTo(new[] { BlacklistedNetwork, OtherBlacklistedNetwork }));
            VerifyStartedAndSuccess(nameof(MyOperation.GetDeviceSettings));
        }

        [TestCase("wifi")]
        [TestCase("WIFI")]
        [TestCase("0")]
        [TestCase("mobiledata")]
        [TestCase("Any")]
        [TestCase("Satellite")]
        [TestCase("")]
        [TestCase("3")]
        public void GivenStoredSettingsWithNetworkValue_WhenGettingDeviceSettings_ThenNetworkIsMappedOrDefaulted(string storedNetwork)
        {
            DeviceSettingsDataObject settings = BuildDeviceSettingsDataObject();
            settings.CollectingNetwork = storedNetwork;
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, settings));

            GetDeviceSettingsResponse response = deviceService.GetDeviceSettings(Name);

            Assert.That(response.CollectingNetwork, Is.EqualTo(ExpectedStoredNetwork(storedNetwork)));
        }

        [Test]
        public void GivenAMissingDevice_WhenGettingDeviceSettings_ThenFailureIsLogged()
        {
            SetupDevices();

            Assert.Throws<KeyNotFoundException>(() => deviceService.GetDeviceSettings(OtherName));
            VerifyFailureLogged(nameof(MyOperation.GetDeviceSettings));
        }

        [Test]
        public void GivenAnExistingDevice_WhenChangingOnlyRoaming_ThenOnlyRoamingIsUpdated()
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));

            deviceService.ChangeDeviceSettings(
                Name,
                new DeviceSettingsRequest { AllowCollectingOnMobileDataWhileRoaming = false });

            deviceRepositoryMock.Verify(
                static repository => repository.Update(It.Is<DeviceDataObject>(static device =>
                    device.Settings.RetryIntervalMinutes == RetryIntervalMinutes &&
                    device.Settings.BatteryLevelLimit == BatteryLevelLimit &&
                    device.Settings.AllowCollectingOnMobileDataWhileRoaming == false)),
                Times.Once);
            VerifyStartedAndSuccess(nameof(MyOperation.ChangeDeviceSettings));
        }

        [Test]
        public void GivenAnExistingDevice_WhenChangingOnlyRetryInterval_ThenOnlyRetryIntervalIsUpdated()
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));

            deviceService.ChangeDeviceSettings(Name, new DeviceSettingsRequest { RetryIntervalMinutes = 42 });

            deviceRepositoryMock.Verify(
                static repository => repository.Update(It.Is<DeviceDataObject>(static device =>
                    device.Settings.RetryIntervalMinutes == 42 &&
                    device.Settings.BatteryLevelLimit == BatteryLevelLimit)),
                Times.Once);
        }

        [Test]
        public void GivenAnExistingDevice_WhenChangingOnlyBlacklist_ThenOnlyBlacklistIsUpdated()
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));

            deviceService.ChangeDeviceSettings(
                Name,
                new DeviceSettingsRequest { WifiSsidBlacklist = ["WorkNetwork"] });

            deviceRepositoryMock.Verify(
                static repository => repository.Update(It.Is<DeviceDataObject>(static device =>
                    device.Settings.WifiSsidBlacklist.SequenceEqual(new[] { "WorkNetwork" }))),
                Times.Once);
        }

        [Test]
        public void GivenAnExistingDevice_WhenClearingBlacklist_ThenAnEmptyBlacklistIsStored()
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));

            deviceService.ChangeDeviceSettings(
                Name,
                new DeviceSettingsRequest { WifiSsidBlacklist = [] });

            deviceRepositoryMock.Verify(
                static repository => repository.Update(It.Is<DeviceDataObject>(static device =>
                    device.Settings.WifiSsidBlacklist.Count == 0)),
                Times.Once);
        }

        [TestCase("mobiledata")]
        [TestCase("1")]
        [TestCase(" ANY ")]
        public void GivenAnExistingDevice_WhenChangingNetworkWithAlias_ThenCanonicalNetworkIsStored(string collectingNetwork)
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));

            deviceService.ChangeDeviceSettings(
                Name,
                new DeviceSettingsRequest { CollectingNetwork = collectingNetwork });

            deviceRepositoryMock.Verify(
                repository => repository.Update(It.Is<DeviceDataObject>(device =>
                    device.Settings.CollectingNetwork == CollectingNetworkName(collectingNetwork.Trim()))),
                Times.Once);
        }

        [TestCase(0)]
        [TestCase(-42)]
        public void GivenAnExistingDeviceWithInvalidRetryInterval_WhenChangingSettings_ThenNothingIsSaved(int retryIntervalMinutes)
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));

            Assert.Throws<ArgumentException>(
                () => deviceService.ChangeDeviceSettings(
                    Name,
                    new DeviceSettingsRequest { RetryIntervalMinutes = retryIntervalMinutes }));

            deviceRepositoryMock.Verify(repository => repository.Update(It.IsAny<DeviceDataObject>()), Times.Never);
            deviceRepositoryMock.Verify(repository => repository.SaveChanges(), Times.Never);
            VerifyFailureLogged(nameof(MyOperation.ChangeDeviceSettings));
        }

        [TestCase(0)]
        [TestCase(101)]
        [TestCase(-1)]
        [TestCase(int.MaxValue)]
        public void GivenAnExistingDeviceWithInvalidBatteryLimit_WhenChangingSettings_ThenNothingIsSaved(int batteryLevelLimit)
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));

            Assert.Throws<ArgumentException>(
                () => deviceService.ChangeDeviceSettings(
                    Name,
                    new DeviceSettingsRequest { BatteryLevelLimit = batteryLevelLimit }));

            deviceRepositoryMock.Verify(repository => repository.Update(It.IsAny<DeviceDataObject>()), Times.Never);
        }

        [TestCase(1)]
        [TestCase(100)]
        public void GivenBoundaryBatteryLimits_WhenChangingSettings_ThenTheValuesAreStored(int batteryLevelLimit)
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));

            deviceService.ChangeDeviceSettings(
                Name,
                new DeviceSettingsRequest { BatteryLevelLimit = batteryLevelLimit });

            deviceRepositoryMock.Verify(
                repository => repository.Update(It.Is<DeviceDataObject>(device =>
                    device.Settings.BatteryLevelLimit == batteryLevelLimit)),
                Times.Once);
        }

        [TestCase("Satellite")]
        [TestCase("")]
        [TestCase("3")]
        public void GivenUnsupportedNetwork_WhenChangingSettings_ThenNothingIsSaved(string collectingNetwork)
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));

            Assert.Throws<ArgumentException>(
                () => deviceService.ChangeDeviceSettings(
                    Name,
                    new DeviceSettingsRequest { CollectingNetwork = collectingNetwork }));

            deviceRepositoryMock.Verify(repository => repository.Update(It.IsAny<DeviceDataObject>()), Times.Never);
            VerifyFailureLogged(nameof(MyOperation.ChangeDeviceSettings));
        }

        [TestCase("")]
        [TestCase(" ")]
        public void GivenBlankSsid_WhenChangingSettings_ThenNothingIsSaved(string wifiSsid)
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));

            Assert.Throws<ArgumentException>(
                () => deviceService.ChangeDeviceSettings(
                    Name,
                    new DeviceSettingsRequest { WifiSsidBlacklist = [wifiSsid] }));

            deviceRepositoryMock.Verify(repository => repository.Update(It.IsAny<DeviceDataObject>()), Times.Never);
        }

        [Test]
        public void GivenARepositoryFailureOnUpdate_WhenChangingSettings_ThenTheExceptionIsLoggedAndRethrown()
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));
            InvalidOperationException failure = new("Update failed.");
            deviceRepositoryMock
                .Setup(repository => repository.Update(It.IsAny<DeviceDataObject>()))
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => deviceService.ChangeDeviceSettings(Name, BuildDeviceSettingsRequest()));

            Assert.That(exception, Is.SameAs(failure));
            VerifyFailureLogged(nameof(MyOperation.ChangeDeviceSettings));
        }

        [Test]
        public void GivenARepositoryFailureOnSave_WhenChangingSettings_ThenTheExceptionIsLoggedAndRethrown()
        {
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, BuildDeviceSettingsDataObject()));
            InvalidOperationException failure = new("Save failed.");
            deviceRepositoryMock
                .Setup(repository => repository.SaveChanges())
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => deviceService.ChangeDeviceSettings(Name, BuildDeviceSettingsRequest()));

            Assert.That(exception, Is.SameAs(failure));
            VerifyFailureLogged(nameof(MyOperation.ChangeDeviceSettings));
        }

        [Test]
        public void GivenStoredInvalidSettings_WhenChangingSettingsWithEmptyRequest_ThenValidationFails()
        {
            DeviceSettingsDataObject stored = BuildDeviceSettingsDataObject();
            stored.RetryIntervalMinutes = 0;
            SetupDevices(BuildDeviceDataObject(DeviceIdentifier, Name, AccountIdentifier, stored));

            Assert.Throws<ArgumentException>(
                () => deviceService.ChangeDeviceSettings(Name, new DeviceSettingsRequest()));

            deviceRepositoryMock.Verify(repository => repository.Update(It.IsAny<DeviceDataObject>()), Times.Never);
        }

        private static bool CaptureIdentifier(DeviceDataObject device, List<Guid> identifiers)
            => Capture(device, identifiers);

        private static string CollectingNetworkName(string value)
        {
            if (value.Equals("0", StringComparison.OrdinalIgnoreCase) ||
                value.Equals("wifi", StringComparison.OrdinalIgnoreCase))
            {
                return "Wifi";
            }

            if (value.Equals("1", StringComparison.OrdinalIgnoreCase) ||
                value.Equals("mobiledata", StringComparison.OrdinalIgnoreCase))
            {
                return "MobileData";
            }

            return "Any";
        }

        private static string ExpectedStoredNetwork(string value)
        {
            if (value.Equals("wifi", StringComparison.OrdinalIgnoreCase) ||
                value.Equals("0", StringComparison.Ordinal))
            {
                return "Wifi";
            }

            if (value.Equals("mobiledata", StringComparison.OrdinalIgnoreCase))
            {
                return "MobileData";
            }

            return "Any";
        }

        private void VerifyStartedAndSuccess(string operationName)
        {
            loggerMock.Verify(
                logger => logger.Info(
                    It.Is<Operation>(operation => operation.Name == operationName),
                    It.Is<OperationStatus>(status => status.Name == nameof(OperationStatus.Started)),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Once);
            loggerMock.Verify(
                logger => logger.Info(
                    It.Is<Operation>(operation => operation.Name == operationName),
                    It.Is<OperationStatus>(status => status.Name == nameof(OperationStatus.Success)),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Once);
        }

        private static bool Capture(DeviceDataObject device, List<Guid> identifiers)
        {
            identifiers.Add(device.Id);
            return true;
        }

        private void VerifyFailureLogged(string operationName)
            => loggerMock.Verify(
                logger => logger.Error(
                    It.Is<Operation>(operation => operation.Name == operationName),
                    It.Is<OperationStatus>(status => status.Name == nameof(OperationStatus.Failure)),
                    It.IsAny<Exception>(),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Once);

        private void SetupAccounts(params AccountDataObject[] accounts)
            => accountRepositoryMock
                .Setup(repository => repository.Find(It.IsAny<Func<AccountDataObject, bool>>()))
                .Returns<Func<AccountDataObject, bool>>(predicate => accounts.Where(predicate).ToList());

        private void SetupDevices(params DeviceDataObject[] devices)
            => deviceRepositoryMock
                .Setup(repository => repository.Find(It.IsAny<Func<DeviceDataObject, bool>>()))
                .Returns<Func<DeviceDataObject, bool>>(predicate => devices.Where(predicate).ToList());

        private void SetupAccountById(AccountDataObject account)
            => accountRepositoryMock
                .Setup(repository => repository.Get(account.Id))
                .Returns(account);

        private static AccountDataObject BuildAccountDataObject(
            Guid identifier,
            string email,
            string password,
            DateTimeOffset? potLastOpenedAt) => new()
        {
            Id = identifier,
            Email = email,
            Password = password,
            PotLastOpenedAt = potLastOpenedAt
        };

        private static DeviceDataObject BuildDeviceDataObject(
            Guid identifier,
            string name,
            Guid accountId) => new()
        {
            Id = identifier,
            Name = name,
            AccountId = accountId
        };

        private static DeviceDataObject BuildDeviceDataObject(
            Guid identifier,
            string name,
            Guid accountId,
            DeviceSettingsDataObject settings) => new()
        {
            Id = identifier,
            Name = name,
            AccountId = accountId,
            Settings = settings
        };

        private static DeviceSettingsDataObject BuildDeviceSettingsDataObject() => new()
        {
            RetryIntervalMinutes = RetryIntervalMinutes,
            CollectingNetwork = "Wifi",
            BatteryLevelLimit = BatteryLevelLimit,
            AllowCollectingOnMobileDataWhileRoaming = true,
            WifiSsidBlacklist = [BlacklistedNetwork, OtherBlacklistedNetwork]
        };

        private static DeviceSettingsRequest BuildDeviceSettingsRequest() => new()
        {
            RetryIntervalMinutes = RetryIntervalMinutes,
            CollectingNetwork = "Wifi",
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
