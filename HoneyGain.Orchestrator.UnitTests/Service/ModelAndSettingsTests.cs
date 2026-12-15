using System;
using System.Collections.Generic;

using NUnit.Framework;

using HoneyGain.Orchestrator.Configuration;
using HoneyGain.Orchestrator.DataAccess.DataObjects;
using HoneyGain.Orchestrator.Service.Models;

namespace HoneyGain.Orchestrator.UnitTests.Service
{
    [TestFixture]
    public class ModelAndSettingsTests
    {
        private static readonly Guid Identifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private static readonly Guid OtherIdentifier = Guid.Parse("b58f0e2d-8c1c-4f7d-9a4e-2e6f3c5d1a7b");

        private static readonly string Email = "ilarion.pintilie@nucilandia.ro";

        private static readonly string Password = "P@ssw0rd!";

        private static readonly DateTimeOffset PotLastOpenedAt =
            DateTimeOffset.Parse("2023-02-14T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        [Test]
        public void GivenNoValues_WhenCreatingAccount_ThenDefaultsAreApplied()
        {
            Account account = new();

            Assert.That(account.Id, Is.EqualTo(Guid.Empty));
            Assert.That(account.Email, Is.EqualTo(string.Empty));
            Assert.That(account.Password, Is.EqualTo(string.Empty));
            Assert.That(account.PotLastOpenedAt, Is.Null);
        }

        [Test]
        public void GivenValues_WhenSettingAccountProperties_ThenValuesRoundTrip()
        {
            Account account = new()
            {
                Id = Identifier,
                Email = Email,
                Password = Password,
                PotLastOpenedAt = PotLastOpenedAt
            };

            Assert.That(account.Id, Is.EqualTo(Identifier));
            Assert.That(account.Email, Is.EqualTo(Email));
            Assert.That(account.Password, Is.EqualTo(Password));
            Assert.That(account.PotLastOpenedAt, Is.EqualTo(PotLastOpenedAt));

            account.PotLastOpenedAt = null;
            Assert.That(account.PotLastOpenedAt, Is.Null);
        }

        [Test]
        public void GivenNoValues_WhenCreatingAccountDataObject_ThenDefaultsAreApplied()
        {
            AccountDataObject account = new();

            Assert.That(account.Id, Is.EqualTo(Guid.Empty));
            Assert.That(account.Email, Is.EqualTo(string.Empty));
            Assert.That(account.Password, Is.EqualTo(string.Empty));
            Assert.That(account.PotLastOpenedAt, Is.Null);
        }

        [Test]
        public void GivenValues_WhenSettingAccountDataProperties_ThenValuesRoundTrip()
        {
            AccountDataObject account = new()
            {
                Id = Identifier,
                Email = Email,
                Password = Password,
                PotLastOpenedAt = PotLastOpenedAt
            };

            Assert.That(account.Id, Is.EqualTo(Identifier));
            Assert.That(account.Email, Is.EqualTo(Email));
            Assert.That(account.Password, Is.EqualTo(Password));
            Assert.That(account.PotLastOpenedAt, Is.EqualTo(PotLastOpenedAt));
        }

        [Test]
        public void GivenNoValues_WhenCreatingDevice_ThenDefaultsAreApplied()
        {
            Device device = new();

            Assert.That(device.Id, Is.EqualTo(Guid.Empty));
            Assert.That(device.Name, Is.EqualTo(string.Empty));
            Assert.That(device.AccountId, Is.EqualTo(Guid.Empty));
            Assert.That(device.Settings, Is.Not.Null);
            Assert.That(device.Settings.RetryIntervalMinutes, Is.EqualTo(DeviceSettings.DefaultRetryIntervalMinutes));
        }

        [Test]
        public void GivenValues_WhenSettingDeviceProperties_ThenValuesRoundTrip()
        {
            DeviceSettings settings = new() { BatteryLevelLimit = 42 };
            Device device = new()
            {
                Id = Identifier,
                Name = "collector-alpha",
                AccountId = OtherIdentifier,
                Settings = settings
            };

            Assert.That(device.Id, Is.EqualTo(Identifier));
            Assert.That(device.Name, Is.EqualTo("collector-alpha"));
            Assert.That(device.AccountId, Is.EqualTo(OtherIdentifier));
            Assert.That(device.Settings, Is.SameAs(settings));
        }

        [Test]
        public void GivenNoValues_WhenCreatingDeviceDataObject_ThenDefaultsAreApplied()
        {
            DeviceDataObject device = new();

            Assert.That(device.Id, Is.EqualTo(Guid.Empty));
            Assert.That(device.Name, Is.EqualTo(string.Empty));
            Assert.That(device.AccountId, Is.EqualTo(Guid.Empty));
            Assert.That(device.Settings, Is.Not.Null);
        }

        [Test]
        public void GivenNoValues_WhenCreatingDeviceSettingsDataObject_ThenStoredDefaultsAreApplied()
        {
            DeviceSettingsDataObject settings = new();

            Assert.That(settings.RetryIntervalMinutes, Is.EqualTo(10));
            Assert.That(settings.CollectingNetwork, Is.EqualTo("Any"));
            Assert.That(settings.BatteryLevelLimit, Is.EqualTo(50));
            Assert.That(settings.AllowCollectingOnMobileDataWhileRoaming, Is.False);
            Assert.That(settings.WifiSsidBlacklist, Is.Empty);
        }

        [Test]
        public void GivenValues_WhenSettingDeviceSettingsDataProperties_ThenValuesRoundTrip()
        {
            List<string> blacklist = ["HomeNetwork"];
            DeviceSettingsDataObject settings = new()
            {
                RetryIntervalMinutes = 42,
                CollectingNetwork = "Wifi",
                BatteryLevelLimit = 80,
                AllowCollectingOnMobileDataWhileRoaming = true,
                WifiSsidBlacklist = blacklist
            };

            Assert.That(settings.RetryIntervalMinutes, Is.EqualTo(42));
            Assert.That(settings.CollectingNetwork, Is.EqualTo("Wifi"));
            Assert.That(settings.BatteryLevelLimit, Is.EqualTo(80));
            Assert.That(settings.AllowCollectingOnMobileDataWhileRoaming, Is.True);
            Assert.That(settings.WifiSsidBlacklist, Is.SameAs(blacklist));
        }

        [Test]
        public void GivenNoValues_WhenCreatingDataStoreSettings_ThenPathsAreEmpty()
        {
            DataStoreSettings settings = new();

            Assert.That(settings.AccountStorePath, Is.EqualTo(string.Empty));
            Assert.That(settings.DeviceStorePath, Is.EqualTo(string.Empty));
        }

        [Test]
        public void GivenValues_WhenSettingDataStoreProperties_ThenValuesRoundTrip()
        {
            DataStoreSettings settings = new()
            {
                AccountStorePath = "accounts.json",
                DeviceStorePath = "devices.json"
            };

            Assert.That(settings.AccountStorePath, Is.EqualTo("accounts.json"));
            Assert.That(settings.DeviceStorePath, Is.EqualTo("devices.json"));
        }

        [Test]
        public void GivenNoValues_WhenCreatingSecuritySettings_ThenKeysAreEmpty()
        {
            SecuritySettings settings = new();

            Assert.That(settings.AdministratorApiKey, Is.EqualTo(string.Empty));
            Assert.That(settings.UserApiKey, Is.EqualTo(string.Empty));
        }

        [Test]
        public void GivenValues_WhenSettingSecurityProperties_ThenValuesRoundTrip()
        {
            SecuritySettings settings = new()
            {
                AdministratorApiKey = "admin-key",
                UserApiKey = "user-key"
            };

            Assert.That(settings.AdministratorApiKey, Is.EqualTo("admin-key"));
            Assert.That(settings.UserApiKey, Is.EqualTo("user-key"));
        }

        [Test]
        public void GivenTwoDataObjects_WhenComparing_ThenTheSameInstanceEqualsItself()
        {
            AccountDataObject account = new() { Id = Identifier, Email = Email };

            Assert.That(account.Equals(account), Is.True);
            Assert.That(account.GetHashCode(), Is.EqualTo(account.GetHashCode()));
            Assert.That(account.Equals(null), Is.False);
            Assert.That(account.Equals("not-an-account"), Is.False);
            Assert.That(account.ToString(), Does.Contain(Identifier.ToString()));
        }
    }
}
