using System;
using System.Collections.Generic;
using System.Linq;

using Moq;

using NUnit.Framework;

using NuciDAL.Repositories;

using NuciLog.Core;

using HoneyGain.Orchestrator.Api.Requests;
using HoneyGain.Orchestrator.DataAccess.DataObjects;
using HoneyGain.Orchestrator.Service;

namespace HoneyGain.Orchestrator.UnitTests.Service
{
    [TestFixture]
    public class AccountServiceTests
    {
        private static readonly string AccountEmail = "ilarion.pintilie@nucilandia.ro";

        private static readonly string AccountPassword = "P@ssw0rd!";

        private static readonly DateTimeOffset PotLastOpenedAt =
            DateTimeOffset.Parse("2023-02-14T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly DateTimeOffset NewPotLastOpenedAt =
            DateTimeOffset.Parse("2020-05-21T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly Guid AccountIdentifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private Mock<IFileRepository<Guid, AccountDataObject>> accountRepositoryMock;
        private AccountService accountService;

        [SetUp]
        public void SetUp()
        {
            accountRepositoryMock = new Mock<IFileRepository<Guid, AccountDataObject>>();
            accountService = new AccountService(
                accountRepositoryMock.Object,
                new Mock<ILogger>().Object);
        }

        [Test]
        public void GivenANewAccount_WhenAddingAccount_ThenTheAccountIsStoredWithAServerGeneratedIdentifier()
        {
            accountService.AddAccount(BuildAddAccountRequest());

            accountRepositoryMock.Verify(
                repository => repository.Add(It.Is<AccountDataObject>(account =>
                    account.Id != Guid.Empty &&
                    account.Email == AccountEmail &&
                    account.Password == AccountPassword &&
                    account.PotLastOpenedAt == PotLastOpenedAt)),
                Times.Once);
            accountRepositoryMock.Verify(
                repository => repository.SaveChanges(),
                Times.Once);
        }

        [Test]
        public void GivenAnExistingAccount_WhenUpdatingThePotLastOpenedAt_ThenTheAccountIsUpdated()
        {
            SetupAccounts(BuildAccountDataObject());

            accountService.UpdatePotLastOpenedAt(AccountEmail, BuildUpdatePotLastOpenedAtRequest());

            accountRepositoryMock.Verify(
                repository => repository.Update(It.Is<AccountDataObject>(account =>
                    account.Id == AccountIdentifier &&
                    account.Email == AccountEmail &&
                    account.PotLastOpenedAt == NewPotLastOpenedAt)),
                Times.Once);
            accountRepositoryMock.Verify(
                repository => repository.SaveChanges(),
                Times.Once);
        }

        [Test]
        public void GivenAMissingAccount_WhenUpdatingThePotLastOpenedAt_ThenAKeyNotFoundExceptionIsThrown()
        {
            SetupAccounts();

            UpdatePotLastOpenedAtRequest request = BuildUpdatePotLastOpenedAtRequest();

            Assert.Throws<KeyNotFoundException>(() => accountService.UpdatePotLastOpenedAt(AccountEmail, request));

            accountRepositoryMock.Verify(
                repository => repository.Update(It.IsAny<AccountDataObject>()),
                Times.Never);
            accountRepositoryMock.Verify(
                repository => repository.SaveChanges(),
                Times.Never);
        }

        private void SetupAccounts(params AccountDataObject[] accounts)
            => accountRepositoryMock
                .Setup(repository => repository.Find(It.IsAny<Func<AccountDataObject, bool>>()))
                .Returns<Func<AccountDataObject, bool>>(predicate => accounts.Where(predicate).ToList());

        private static AccountDataObject BuildAccountDataObject() => new()
        {
            Id = AccountIdentifier,
            Email = AccountEmail,
            Password = AccountPassword,
            PotLastOpenedAt = PotLastOpenedAt
        };

        private static AddAccountRequest BuildAddAccountRequest() => new()
        {
            Email = AccountEmail,
            Password = AccountPassword,
            PotLastOpenedAt = PotLastOpenedAt
        };

        private static UpdatePotLastOpenedAtRequest BuildUpdatePotLastOpenedAtRequest() => new()
        {
            PotLastOpenedAt = NewPotLastOpenedAt
        };
    }
}
