using System;
using System.Collections.Generic;

using NUnit.Framework;

using HoneyGain.Orchestrator.Service.Models;

namespace HoneyGain.Orchestrator.UnitTests.Service
{
    [TestFixture]
    public class DeviceSettingsTests
    {
        [Test]
        public void GivenNoValues_WhenCreatingDeviceSettings_ThenTheDefaultsAreApplied()
        {
            DeviceSettings settings = new();

            Assert.That(settings.RetryIntervalMinutes, Is.EqualTo(DeviceSettings.DefaultRetryIntervalMinutes));
            Assert.That(settings.CollectingNetwork, Is.EqualTo(DeviceSettings.DefaultCollectingNetwork));
            Assert.That(settings.BatteryLevelLimit, Is.EqualTo(DeviceSettings.DefaultBatteryLevelLimit));
            Assert.That(settings.AllowCollectingOnMobileDataWhileRoaming, Is.EqualTo(DeviceSettings.DefaultAllowCollectingOnMobileDataWhileRoaming));
            Assert.That(settings.WifiSsidBlacklist, Is.Empty);
        }

        [Test]
        public void GivenTheDefaultValues_WhenReadingTheStaticDefaults_ThenTheyMatchTheDocumentedValues()
        {
            Assert.That(DeviceSettings.DefaultRetryIntervalMinutes, Is.EqualTo(10));
            Assert.That(DeviceSettings.DefaultCollectingNetwork, Is.EqualTo(CollectingNetwork.Any));
            Assert.That(DeviceSettings.DefaultBatteryLevelLimit, Is.EqualTo(50));
            Assert.That(DeviceSettings.DefaultAllowCollectingOnMobileDataWhileRoaming, Is.False);
            Assert.That(DeviceSettings.MinimumBatteryLevelLimit, Is.EqualTo(1));
            Assert.That(DeviceSettings.MaximumBatteryLevelLimit, Is.EqualTo(100));
        }

        [Test]
        public void GivenValidSettings_WhenValidating_ThenNoExceptionIsThrown()
        {
            DeviceSettings settings = BuildDeviceSettings();

            Assert.DoesNotThrow(() => settings.Validate());
        }

        [TestCase(1)]
        [TestCase(15)]
        [TestCase(10)]
        [TestCase(1024)]
        [TestCase(int.MaxValue)]
        public void GivenAPositiveRetryInterval_WhenValidating_ThenNoExceptionIsThrown(int retryIntervalMinutes)
        {
            DeviceSettings settings = BuildDeviceSettings();
            settings.RetryIntervalMinutes = retryIntervalMinutes;

            Assert.DoesNotThrow(() => settings.Validate());
            Assert.That(settings.RetryIntervalMinutes, Is.EqualTo(retryIntervalMinutes));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-10)]
        [TestCase(int.MinValue)]
        public void GivenANonPositiveRetryInterval_WhenValidating_ThenAnArgumentExceptionIsThrown(int retryIntervalMinutes)
        {
            DeviceSettings settings = BuildDeviceSettings();
            settings.RetryIntervalMinutes = retryIntervalMinutes;

            ArgumentException exception = Assert.Throws<ArgumentException>(() => settings.Validate());

            Assert.That(exception.ParamName, Is.EqualTo(nameof(DeviceSettings.RetryIntervalMinutes)));
            Assert.That(exception.Message, Does.Contain("positive"));
        }

        [TestCase(1)]
        [TestCase(50)]
        [TestCase(99)]
        [TestCase(100)]
        public void GivenABatteryLevelLimitWithinRange_WhenValidating_ThenNoExceptionIsThrown(int batteryLevelLimit)
        {
            DeviceSettings settings = BuildDeviceSettings();
            settings.BatteryLevelLimit = batteryLevelLimit;

            Assert.DoesNotThrow(() => settings.Validate());
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(101)]
        [TestCase(1024)]
        [TestCase(int.MaxValue)]
        [TestCase(int.MinValue)]
        public void GivenABatteryLevelLimitOutsideRange_WhenValidating_ThenAnArgumentExceptionIsThrown(int batteryLevelLimit)
        {
            DeviceSettings settings = BuildDeviceSettings();
            settings.BatteryLevelLimit = batteryLevelLimit;

            ArgumentException exception = Assert.Throws<ArgumentException>(() => settings.Validate());

            Assert.That(exception.ParamName, Is.EqualTo(nameof(DeviceSettings.BatteryLevelLimit)));
            Assert.That(exception.Message, Does.Contain("between 1 and 100"));
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase("   ")]
        [TestCase("\t")]
        public void GivenABlankWifiSsid_WhenValidating_ThenAnArgumentExceptionIsThrown(string wifiSsid)
        {
            DeviceSettings settings = BuildDeviceSettings();
            settings.WifiSsidBlacklist = [wifiSsid];

            ArgumentException exception = Assert.Throws<ArgumentException>(() => settings.Validate());

            Assert.That(exception.ParamName, Is.EqualTo(nameof(DeviceSettings.WifiSsidBlacklist)));
        }

        [Test]
        public void GivenANullWifiSsid_WhenValidating_ThenAnArgumentExceptionIsThrown()
        {
            DeviceSettings settings = BuildDeviceSettings();
            settings.WifiSsidBlacklist = [null];

            Assert.Throws<ArgumentException>(() => settings.Validate());
        }

        [Test]
        public void GivenABlankWifiSsidAfterValidEntries_WhenValidating_ThenAnArgumentExceptionIsThrown()
        {
            DeviceSettings settings = BuildDeviceSettings();
            settings.WifiSsidBlacklist = ["HomeNetwork", "CafeNetwork", ""];

            Assert.Throws<ArgumentException>(() => settings.Validate());
        }

        [TestCase(CollectingNetwork.Wifi)]
        [TestCase(CollectingNetwork.MobileData)]
        [TestCase(CollectingNetwork.Any)]
        public void GivenEachCollectingNetwork_WhenValidating_ThenNoExceptionIsThrown(CollectingNetwork collectingNetwork)
        {
            DeviceSettings settings = BuildDeviceSettings();
            settings.CollectingNetwork = collectingNetwork;

            Assert.DoesNotThrow(() => settings.Validate());
            Assert.That(settings.CollectingNetwork, Is.EqualTo(collectingNetwork));
        }

        [Test]
        public void GivenAnEmptyBlacklist_WhenValidating_ThenNoExceptionIsThrown()
        {
            DeviceSettings settings = BuildDeviceSettings();
            settings.WifiSsidBlacklist = [];

            Assert.DoesNotThrow(() => settings.Validate());
        }

        [Test]
        public void GivenRetryAndBatteryBothInvalid_WhenValidating_ThenRetryIntervalIsReportedFirst()
        {
            DeviceSettings settings = BuildDeviceSettings();
            settings.RetryIntervalMinutes = 0;
            settings.BatteryLevelLimit = 0;

            ArgumentException exception = Assert.Throws<ArgumentException>(() => settings.Validate());

            Assert.That(exception.ParamName, Is.EqualTo(nameof(DeviceSettings.RetryIntervalMinutes)));
        }

        [Test]
        public void GivenBatteryAndBlacklistBothInvalid_WhenValidating_ThenBatteryLimitIsReportedFirst()
        {
            DeviceSettings settings = BuildDeviceSettings();
            settings.BatteryLevelLimit = 101;
            settings.WifiSsidBlacklist = [""];

            ArgumentException exception = Assert.Throws<ArgumentException>(() => settings.Validate());

            Assert.That(exception.ParamName, Is.EqualTo(nameof(DeviceSettings.BatteryLevelLimit)));
        }

        private static DeviceSettings BuildDeviceSettings() => new()
        {
            RetryIntervalMinutes = 15,
            CollectingNetwork = CollectingNetwork.Wifi,
            BatteryLevelLimit = 80,
            AllowCollectingOnMobileDataWhileRoaming = true,
            WifiSsidBlacklist = new List<string> { "HomeNetwork", "CafeNetwork" }
        };
    }
}
