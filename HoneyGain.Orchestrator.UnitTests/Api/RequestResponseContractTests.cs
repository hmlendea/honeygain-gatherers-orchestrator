using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;

using NUnit.Framework;

using HoneyGain.Orchestrator.Api.Requests;
using HoneyGain.Orchestrator.Api.Responses;

namespace HoneyGain.Orchestrator.UnitTests.Api
{
    [TestFixture]
    public class RequestResponseContractTests
    {
        private static readonly DateTimeOffset SampleTimestamp =
            DateTimeOffset.Parse("2023-02-14T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        [Test]
        public void GivenNoValues_WhenCreatingAddAccountRequest_ThenDefaultsAreApplied()
        {
            AddAccountRequest request = new();

            Assert.That(request.Email, Is.EqualTo(string.Empty));
            Assert.That(request.Password, Is.EqualTo(string.Empty));
            Assert.That(request.PotLastOpenedAt, Is.Null);
            Assert.That(request.HmacToken, Is.Null);
        }

        [Test]
        public void GivenValues_WhenSettingAddAccountRequest_ThenValuesRoundTrip()
        {
            AddAccountRequest request = new()
            {
                Email = "ilarion.pintilie@nucilandia.ro",
                Password = "P@ssw0rd!",
                PotLastOpenedAt = SampleTimestamp
            };

            Assert.That(request.Email, Is.EqualTo("ilarion.pintilie@nucilandia.ro"));
            Assert.That(request.Password, Is.EqualTo("P@ssw0rd!"));
            Assert.That(request.PotLastOpenedAt, Is.EqualTo(SampleTimestamp));
        }

        [Test]
        public void GivenNoValues_WhenCreatingCreateDeviceRequest_ThenDefaultsAreApplied()
        {
            CreateDeviceRequest request = new();

            Assert.That(request.Name, Is.EqualTo(string.Empty));
            Assert.That(request.Email, Is.EqualTo(string.Empty));
            Assert.That(request.Settings, Is.Null);
        }

        [Test]
        public void GivenValues_WhenSettingCreateDeviceRequest_ThenValuesRoundTrip()
        {
            DeviceSettingsRequest settings = new() { BatteryLevelLimit = 42 };
            CreateDeviceRequest request = new()
            {
                Name = "collector-alpha",
                Email = "ilarion.pintilie@nucilandia.ro",
                Settings = settings
            };

            Assert.That(request.Name, Is.EqualTo("collector-alpha"));
            Assert.That(request.Settings, Is.SameAs(settings));
        }

        [Test]
        public void GivenNoValues_WhenCreatingDeviceSettingsRequest_ThenAllFieldsAreNull()
        {
            DeviceSettingsRequest request = new();

            Assert.That(request.RetryIntervalMinutes, Is.Null);
            Assert.That(request.CollectingNetwork, Is.Null);
            Assert.That(request.BatteryLevelLimit, Is.Null);
            Assert.That(request.AllowCollectingOnMobileDataWhileRoaming, Is.Null);
            Assert.That(request.WifiSsidBlacklist, Is.Null);
        }

        [Test]
        public void GivenValues_WhenSettingDeviceSettingsRequest_ThenValuesRoundTrip()
        {
            IList<string> blacklist = ["HomeNetwork"];
            DeviceSettingsRequest request = new()
            {
                RetryIntervalMinutes = 15,
                CollectingNetwork = "Wifi",
                BatteryLevelLimit = 80,
                AllowCollectingOnMobileDataWhileRoaming = true,
                WifiSsidBlacklist = blacklist
            };

            Assert.That(request.RetryIntervalMinutes, Is.EqualTo(15));
            Assert.That(request.CollectingNetwork, Is.EqualTo("Wifi"));
            Assert.That(request.BatteryLevelLimit, Is.EqualTo(80));
            Assert.That(request.AllowCollectingOnMobileDataWhileRoaming, Is.True);
            Assert.That(request.WifiSsidBlacklist, Is.SameAs(blacklist));
        }

        [Test]
        public void GivenNoValues_WhenCreatingOtherRequests_ThenDefaultsAreApplied()
        {
            ChangeDeviceAccountRequest changeAccount = new();
            GetAccountByDeviceRequest byDevice = new();
            GetDeviceSettingsRequest settings = new();
            GetNextPotRequest nextPot = new();
            UpdatePotLastOpenedAtRequest update = new();

            Assert.That(changeAccount.Email, Is.EqualTo(string.Empty));
            Assert.That(byDevice.Name, Is.EqualTo(string.Empty));
            Assert.That(settings.Name, Is.EqualTo(string.Empty));
            Assert.That(nextPot.HmacToken, Is.Null);
            Assert.That(update.PotLastOpenedAt, Is.Null);
        }

        [Test]
        public void GivenValues_WhenSettingOtherRequests_ThenValuesRoundTrip()
        {
            ChangeDeviceAccountRequest changeAccount = new() { Email = "solaire@example.org" };
            GetAccountByDeviceRequest byDevice = new() { Name = "collector-alpha" };
            GetDeviceSettingsRequest settings = new() { Name = "collector-beta" };
            UpdatePotLastOpenedAtRequest update = new() { PotLastOpenedAt = SampleTimestamp };

            Assert.That(changeAccount.Email, Is.EqualTo("solaire@example.org"));
            Assert.That(byDevice.Name, Is.EqualTo("collector-alpha"));
            Assert.That(settings.Name, Is.EqualTo("collector-beta"));
            Assert.That(update.PotLastOpenedAt, Is.EqualTo(SampleTimestamp));
        }

        [Test]
        public void GivenNoValues_WhenCreatingResponses_ThenDefaultsAreApplied()
        {
            GetAccountByDeviceResponse account = new();
            GetDeviceSettingsResponse settings = new();
            GetNextPotResponse nextPot = new();

            Assert.That(account.DeviceId, Is.EqualTo(Guid.Empty));
            Assert.That(account.Name, Is.EqualTo(string.Empty));
            Assert.That(account.AccountId, Is.EqualTo(Guid.Empty));
            Assert.That(account.Email, Is.EqualTo(string.Empty));
            Assert.That(account.Password, Is.EqualTo(string.Empty));
            Assert.That(account.PotLastOpenedAt, Is.Null);
            Assert.That(account.IsSuccessful, Is.True);
            Assert.That(settings.RetryIntervalMinutes, Is.EqualTo(0));
            Assert.That(settings.CollectingNetwork, Is.EqualTo(string.Empty));
            Assert.That(settings.BatteryLevelLimit, Is.EqualTo(0));
            Assert.That(settings.AllowCollectingOnMobileDataWhileRoaming, Is.False);
            Assert.That(settings.WifiSsidBlacklist, Is.Empty);
            Assert.That(nextPot.AccountId, Is.EqualTo(Guid.Empty));
            Assert.That(nextPot.PotLastOpenedAt, Is.Null);
        }

        [Test]
        public void GivenValues_WhenSettingResponses_ThenValuesRoundTrip()
        {
            Guid deviceId = Guid.Parse("6ba7b810-9dad-11d1-80b4-00c04fd430c8");
            Guid accountId = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");
            GetAccountByDeviceResponse account = new()
            {
                DeviceId = deviceId,
                Name = "collector-alpha",
                AccountId = accountId,
                Email = "ilarion.pintilie@nucilandia.ro",
                Password = "P@ssw0rd!",
                PotLastOpenedAt = SampleTimestamp
            };
            GetDeviceSettingsResponse settings = new()
            {
                RetryIntervalMinutes = 15,
                CollectingNetwork = "Wifi",
                BatteryLevelLimit = 80,
                AllowCollectingOnMobileDataWhileRoaming = true,
                WifiSsidBlacklist = ["HomeNetwork"]
            };
            GetNextPotResponse nextPot = new()
            {
                AccountId = accountId,
                Email = "ilarion.pintilie@nucilandia.ro",
                Password = "P@ssw0rd!",
                PotLastOpenedAt = null
            };

            Assert.That(account.DeviceId, Is.EqualTo(deviceId));
            Assert.That(account.AccountId, Is.EqualTo(accountId));
            Assert.That(settings.WifiSsidBlacklist, Is.EqualTo(new[] { "HomeNetwork" }));
            Assert.That(nextPot.AccountId, Is.EqualTo(accountId));
            Assert.That(nextPot.PotLastOpenedAt, Is.Null);
        }

        [TestCase(typeof(AddAccountRequest), "Email")]
        [TestCase(typeof(AddAccountRequest), "Password")]
        [TestCase(typeof(CreateDeviceRequest), "Name")]
        [TestCase(typeof(CreateDeviceRequest), "Email")]
        [TestCase(typeof(UpdatePotLastOpenedAtRequest), "PotLastOpenedAt")]
        public void GivenRequestProperties_WhenInspectingAttributes_ThenRequiredPropertiesAreMarked(Type requestType, string propertyName)
        {
            PropertyInfo property = requestType.GetProperty(propertyName);

            Assert.That(property, Is.Not.Null);
            Assert.That(property.GetCustomAttributes<RequiredAttribute>(), Is.Not.Empty);
        }

        [TestCase(typeof(ChangeDeviceAccountRequest), "Email")]
        [TestCase(typeof(GetAccountByDeviceRequest), "Name")]
        [TestCase(typeof(GetDeviceSettingsRequest), "Name")]
        [TestCase(typeof(DeviceSettingsRequest), "RetryIntervalMinutes")]
        [TestCase(typeof(DeviceSettingsRequest), "CollectingNetwork")]
        [TestCase(typeof(DeviceSettingsRequest), "BatteryLevelLimit")]
        [TestCase(typeof(DeviceSettingsRequest), "AllowCollectingOnMobileDataWhileRoaming")]
        [TestCase(typeof(DeviceSettingsRequest), "WifiSsidBlacklist")]
        public void GivenRequestProperties_WhenInspectingAttributes_ThenOptionalPropertiesAreNotRequired(Type requestType, string propertyName)
        {
            PropertyInfo property = requestType.GetProperty(propertyName);

            Assert.That(property, Is.Not.Null);
            Assert.That(property.GetCustomAttributes<RequiredAttribute>(), Is.Empty);
        }

        [TestCase(typeof(AddAccountRequest), "Email", "email")]
        [TestCase(typeof(AddAccountRequest), "Password", "password")]
        [TestCase(typeof(AddAccountRequest), "PotLastOpenedAt", "potLastOpenedAt")]
        [TestCase(typeof(CreateDeviceRequest), "Name", "name")]
        [TestCase(typeof(CreateDeviceRequest), "Email", "email")]
        [TestCase(typeof(CreateDeviceRequest), "Settings", "settings")]
        [TestCase(typeof(ChangeDeviceAccountRequest), "Email", "email")]
        [TestCase(typeof(GetAccountByDeviceRequest), "Name", "name")]
        [TestCase(typeof(GetDeviceSettingsRequest), "Name", "name")]
        [TestCase(typeof(UpdatePotLastOpenedAtRequest), "PotLastOpenedAt", "potLastOpenedAt")]
        [TestCase(typeof(DeviceSettingsRequest), "RetryIntervalMinutes", "retryIntervalMinutes")]
        [TestCase(typeof(DeviceSettingsRequest), "CollectingNetwork", "collectingNetwork")]
        [TestCase(typeof(DeviceSettingsRequest), "BatteryLevelLimit", "batteryLevelLimit")]
        [TestCase(typeof(DeviceSettingsRequest), "AllowCollectingOnMobileDataWhileRoaming", "allowCollectingOnMobileDataWhileRoaming")]
        [TestCase(typeof(DeviceSettingsRequest), "WifiSsidBlacklist", "wifiSsidBlacklist")]
        [TestCase(typeof(GetAccountByDeviceResponse), "DeviceId", "deviceId")]
        [TestCase(typeof(GetAccountByDeviceResponse), "Name", "name")]
        [TestCase(typeof(GetAccountByDeviceResponse), "AccountId", "accountId")]
        [TestCase(typeof(GetAccountByDeviceResponse), "Email", "email")]
        [TestCase(typeof(GetAccountByDeviceResponse), "Password", "password")]
        [TestCase(typeof(GetAccountByDeviceResponse), "PotLastOpenedAt", "potLastOpenedAt")]
        [TestCase(typeof(GetDeviceSettingsResponse), "RetryIntervalMinutes", "retryIntervalMinutes")]
        [TestCase(typeof(GetDeviceSettingsResponse), "CollectingNetwork", "collectingNetwork")]
        [TestCase(typeof(GetDeviceSettingsResponse), "BatteryLevelLimit", "batteryLevelLimit")]
        [TestCase(typeof(GetDeviceSettingsResponse), "AllowCollectingOnMobileDataWhileRoaming", "allowCollectingOnMobileDataWhileRoaming")]
        [TestCase(typeof(GetDeviceSettingsResponse), "WifiSsidBlacklist", "wifiSsidBlacklist")]
        [TestCase(typeof(GetNextPotResponse), "AccountId", "accountId")]
        [TestCase(typeof(GetNextPotResponse), "Email", "email")]
        [TestCase(typeof(GetNextPotResponse), "Password", "password")]
        [TestCase(typeof(GetNextPotResponse), "PotLastOpenedAt", "potLastOpenedAt")]
        public void GivenApiProperties_WhenInspectingJsonNames_ThenCamelCaseNamesAreDeclared(Type type, string propertyName, string expectedJsonName)
        {
            PropertyInfo property = type.GetProperty(propertyName);

            Assert.That(property, Is.Not.Null);
            JsonPropertyNameAttribute attribute = property.GetCustomAttribute<JsonPropertyNameAttribute>();
            Assert.That(attribute, Is.Not.Null);
            Assert.That(attribute.Name, Is.EqualTo(expectedJsonName));
        }

        [TestCase(typeof(AddAccountRequest))]
        [TestCase(typeof(CreateDeviceRequest))]
        [TestCase(typeof(ChangeDeviceAccountRequest))]
        [TestCase(typeof(GetAccountByDeviceRequest))]
        [TestCase(typeof(GetDeviceSettingsRequest))]
        [TestCase(typeof(GetNextPotRequest))]
        [TestCase(typeof(UpdatePotLastOpenedAtRequest))]
        [TestCase(typeof(DeviceSettingsRequest))]
        public void GivenRequestTypes_WhenInspectingValidation_ThenEmptyInstancesReportTheirRequiredMembers(Type requestType)
        {
            object request = Activator.CreateInstance(requestType);
            List<ValidationResult> results = [];
            bool valid = Validator.TryValidateObject(
                request,
                new ValidationContext(request),
                results,
                validateAllProperties: true);

            if (requestType == typeof(AddAccountRequest))
            {
                Assert.That(valid, Is.False);
                Assert.That(results.Select(static result => result.MemberNames.Single()), Is.EquivalentTo(new[] { "Email", "Password" }));
            }
            else if (requestType == typeof(CreateDeviceRequest))
            {
                Assert.That(valid, Is.False);
                Assert.That(results.Select(static result => result.MemberNames.Single()), Is.EquivalentTo(new[] { "Name", "Email" }));
            }
            else if (requestType == typeof(UpdatePotLastOpenedAtRequest))
            {
                Assert.That(valid, Is.False);
                Assert.That(results.Select(static result => result.MemberNames.Single()), Is.EquivalentTo(new[] { "PotLastOpenedAt" }));
            }
            else
            {
                Assert.That(valid, Is.True);
                Assert.That(results, Is.Empty);
            }
        }

        [Test]
        public void GivenPopulatedRequests_WhenValidating_ThenNoErrorsAreReported()
        {
            AddAccountRequest add = new() { Email = "ilarion.pintilie@nucilandia.ro", Password = "P@ssw0rd!" };
            CreateDeviceRequest create = new() { Name = "collector-alpha", Email = "ilarion.pintilie@nucilandia.ro" };
            UpdatePotLastOpenedAtRequest update = new() { PotLastOpenedAt = SampleTimestamp };

            Assert.That(Validate(add), Is.True);
            Assert.That(Validate(create), Is.True);
            Assert.That(Validate(update), Is.True);
        }

        private static bool Validate(object instance)
        {
            List<ValidationResult> results = [];
            return Validator.TryValidateObject(
                instance,
                new ValidationContext(instance),
                results,
                validateAllProperties: true);
        }
    }
}
