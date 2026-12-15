using System;
using System.Collections.Generic;

using NUnit.Framework;

using NuciLog.Core;

using HoneyGain.Orchestrator.Logging;

namespace HoneyGain.Orchestrator.UnitTests.Service
{
    [TestFixture]
    public class LoggingMetadataTests
    {
        [TestCaseSource(nameof(OperationCases))]
        public void GivenAnOperation_WhenReadingItsName_ThenTheDeclaredNameIsReturned(Operation operation, string expectedName)
        {
            Assert.That(operation.Name, Is.EqualTo(expectedName));
            Assert.That(operation.ToString(), Is.EqualTo(typeof(MyOperation).FullName));
        }

        [TestCaseSource(nameof(LogInfoKeyCases))]
        public void GivenALogInfoKey_WhenReadingItsName_ThenTheDeclaredNameIsReturned(LogInfoKey key, string expectedName)
            => Assert.That(key.Name, Is.EqualTo(expectedName));

        [Test]
        public void GivenLogInfoKeys_WhenReadingTwice_ThenNewInstancesWithSameNameAreReturned()
        {
            LogInfoKey first = MyLogInfoKey.AccountId;
            LogInfoKey second = MyLogInfoKey.AccountId;

            Assert.That(first, Is.Not.SameAs(second));
            Assert.That(first.Name, Is.EqualTo(second.Name));
            Assert.That(first.Equals(MyLogInfoKey.Email), Is.False);
        }

        [Test]
        public void GivenOperations_WhenReadingTwice_ThenNewInstancesWithSameNameAreReturned()
        {
            Assert.That(MyOperation.AddAccount, Is.Not.SameAs(MyOperation.AddAccount));
            Assert.That(MyOperation.AddAccount.Name, Is.EqualTo(MyOperation.AddAccount.Name));
            Assert.That(MyOperation.AddAccount.Name, Is.Not.EqualTo(MyOperation.GetNextPot.Name));
        }

        [Test]
        public void GivenALogInfo_WhenCreatedWithObjectValue_ThenTheValueIsStringified()
        {
            Guid identifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");
            LogInfo info = new(MyLogInfoKey.AccountId, identifier);

            Assert.That(info.Key.Name, Is.EqualTo(nameof(MyLogInfoKey.AccountId)));
            Assert.That(info.Value, Is.EqualTo(identifier.ToString()));
        }

        [Test]
        public void GivenALogInfo_WhenCreatedWithStringValue_ThenTheValueIsPreserved()
        {
            LogInfo info = new(MyLogInfoKey.Email, "ilarion.pintilie@nucilandia.ro");

            Assert.That(info.Value, Is.EqualTo("ilarion.pintilie@nucilandia.ro"));
        }

        [Test]
        public void GivenAllKeys_WhenCheckingSensitivity_ThenNoneAreMarkedSensitive()
        {
            Assert.That(MyLogInfoKey.Email.IsSensitive, Is.False);
            Assert.That(MyLogInfoKey.AccountId.IsSensitive, Is.False);
            Assert.That(MyLogInfoKey.DeviceId.IsSensitive, Is.False);
            Assert.That(MyLogInfoKey.DeviceName.IsSensitive, Is.False);
            Assert.That(MyLogInfoKey.Count.IsSensitive, Is.False);
        }

        private static IEnumerable<TestCaseData> OperationCases()
        {
            yield return new TestCaseData(MyOperation.AddAccount, nameof(MyOperation.AddAccount));
            yield return new TestCaseData(MyOperation.GetAccountByDevice, nameof(MyOperation.GetAccountByDevice));
            yield return new TestCaseData(MyOperation.GetNextPot, nameof(MyOperation.GetNextPot));
            yield return new TestCaseData(MyOperation.ChangeDeviceAccount, nameof(MyOperation.ChangeDeviceAccount));
            yield return new TestCaseData(MyOperation.CreateDevice, nameof(MyOperation.CreateDevice));
            yield return new TestCaseData(MyOperation.GetDeviceSettings, nameof(MyOperation.GetDeviceSettings));
            yield return new TestCaseData(MyOperation.ChangeDeviceSettings, nameof(MyOperation.ChangeDeviceSettings));
            yield return new TestCaseData(MyOperation.UpdatePotLastOpenedAt, nameof(MyOperation.UpdatePotLastOpenedAt));
        }

        private static IEnumerable<TestCaseData> LogInfoKeyCases()
        {
            yield return new TestCaseData(MyLogInfoKey.AccountId, nameof(MyLogInfoKey.AccountId));
            yield return new TestCaseData(MyLogInfoKey.Email, nameof(MyLogInfoKey.Email));
            yield return new TestCaseData(MyLogInfoKey.DeviceId, nameof(MyLogInfoKey.DeviceId));
            yield return new TestCaseData(MyLogInfoKey.DeviceName, nameof(MyLogInfoKey.DeviceName));
            yield return new TestCaseData(MyLogInfoKey.Count, nameof(MyLogInfoKey.Count));
        }
    }
}
