using System;
using System.Collections.Generic;
using System.Linq;

using Moq;

using NUnit.Framework;

using NuciDAL.Repositories;

using NuciLog.Core;

using HoneygainGatherersOrchestrator.Api.Requests;
using HoneygainGatherersOrchestrator.Api.Responses;
using HoneygainGatherersOrchestrator.DataAccess.DataObjects;
using HoneygainGatherersOrchestrator.Service;

namespace HoneygainGatherersOrchestrator.UnitTests.Service
{
    [TestFixture]
    public class DeviceServiceTests
    {
        private static readonly Guid DeviceIdentifier = Guid.Parse("6ba7b810-9dad-11d1-80b4-00c04fd430c8");

        private static readonly Guid AccountIdentifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private static readonly Guid OtherAccountIdentifier = Guid.Parse("b58f0e2d-8c1c-4f7d-9a4e-2e6f3c5d1a7b");

        private static readonly string Name = "gatherer-alpha";

        private static readonly string AccountEmail = "ilarion.pintilie@nucilandia.ro";

        private static readonly string AccountPassword = "P@ssw0rd!";

        private static readonly string OtherAccountEmail = "solaire@example.org";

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
                .Setup(repository => repository.Get(AccountIdentifier))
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
                repository => repository.Add(It.Is<DeviceDataObject>(device =>
                    device.Id != Guid.Empty &&
                    device.Name == Name &&
                    device.AccountId == AccountIdentifier)),
                Times.Once);
            deviceRepositoryMock.Verify(
                repository => repository.SaveChanges(),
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
                repository => repository.Update(It.Is<DeviceDataObject>(device =>
                    device.Id == DeviceIdentifier &&
                    device.AccountId == OtherAccountIdentifier)),
                Times.Once);
            deviceRepositoryMock.Verify(
                repository => repository.SaveChanges(),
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
            Password = AccountPassword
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
    }
}
