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
    public class AccountServiceTests
    {
        private static readonly string AccountEmail = "ilarion.pintilie@nucilandia.ro";

        private static readonly string AccountPassword = "P@ssw0rd!";

        private static readonly string OtherAccountEmail = "solaire@example.org";

        private static readonly DateTimeOffset PotLastOpenedAt =
            DateTimeOffset.Parse("2023-02-14T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly DateTimeOffset NewPotLastOpenedAt =
            DateTimeOffset.Parse("2020-05-21T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly DateTimeOffset Now =
            DateTimeOffset.Parse("2025-03-08T12:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly DateTimeOffset PotOpenedEarlierToday =
            DateTimeOffset.Parse("2025-03-08T01:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly DateTimeOffset PotOpenedYesterday =
            DateTimeOffset.Parse("2025-03-07T23:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly Guid AccountIdentifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private static readonly Guid OtherAccountIdentifier = Guid.Parse("b58f0e2d-8c1c-4f7d-9a4e-2e6f3c5d1a7b");

        private Mock<IFileRepository<Guid, AccountDataObject>> accountRepositoryMock;
        private AccountService accountService;

        [SetUp]
        public void SetUp()
        {
            accountRepositoryMock = new Mock<IFileRepository<Guid, AccountDataObject>>();

            Mock<TimeProvider> timeProviderMock = new();
            timeProviderMock.Setup(static provider => provider.GetUtcNow()).Returns(Now);

            accountService = new AccountService(
                accountRepositoryMock.Object,
                timeProviderMock.Object,
                new Mock<ILogger>().Object);
        }

        [Test]
        public void GivenANewAccount_WhenAddingAccount_ThenTheAccountIsStoredWithAServerGeneratedIdentifier()
        {
            accountService.AddAccount(BuildAddAccountRequest());

            accountRepositoryMock.Verify(
                static repository => repository.Add(It.Is<AccountDataObject>(static account =>
                    account.Id != Guid.Empty &&
                    account.Email == AccountEmail &&
                    account.Password == AccountPassword &&
                    account.PotLastOpenedAt == PotLastOpenedAt)),
                Times.Once);
            accountRepositoryMock.Verify(
                static repository => repository.SaveChanges(),
                Times.Once);
        }

        [Test]
        public void GivenAnExistingAccount_WhenUpdatingThePotLastOpenedAt_ThenTheAccountIsUpdated()
        {
            SetupAccounts(BuildAccountDataObject());

            accountService.UpdatePotLastOpenedAt(AccountEmail, BuildUpdatePotLastOpenedAtRequest());

            accountRepositoryMock.Verify(
                static repository => repository.Update(It.Is<AccountDataObject>(static account =>
                    account.Id == AccountIdentifier &&
                    account.Email == AccountEmail &&
                    account.PotLastOpenedAt == NewPotLastOpenedAt)),
                Times.Once);
            accountRepositoryMock.Verify(
                static repository => repository.SaveChanges(),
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

        [Test]
        public void GivenAnAccountWhosePotWasNotOpenedToday_WhenGettingNextPot_ThenTheAccountIsReturned()
        {
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, PotOpenedYesterday));

            GetNextPotResponse response = accountService.GetNextPot();

            Assert.That(response.AccountId, Is.EqualTo(AccountIdentifier));
            Assert.That(response.Email, Is.EqualTo(AccountEmail));
            Assert.That(response.Password, Is.EqualTo(AccountPassword));
            Assert.That(response.PotLastOpenedAt, Is.EqualTo(PotOpenedYesterday));
        }

        [Test]
        public void GivenAnAccountWithANullPotLastOpenedAt_WhenGettingNextPot_ThenTheAccountIsReturned()
        {
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, null));

            GetNextPotResponse response = accountService.GetNextPot();

            Assert.That(response.AccountId, Is.EqualTo(AccountIdentifier));
            Assert.That(response.PotLastOpenedAt, Is.Null);
        }

        [Test]
        public void GivenSomeAccountsOpenedToday_WhenGettingNextPot_ThenAnUnopenedAccountIsReturned()
        {
            SetupAccounts(
                BuildAccountDataObject(AccountIdentifier, AccountEmail, PotOpenedEarlierToday),
                BuildAccountDataObject(OtherAccountIdentifier, OtherAccountEmail, PotOpenedYesterday));

            GetNextPotResponse response = accountService.GetNextPot();

            Assert.That(response.AccountId, Is.EqualTo(OtherAccountIdentifier));
            Assert.That(response.Email, Is.EqualTo(OtherAccountEmail));
        }

        [Test]
        public void GivenAllAccountsOpenedToday_WhenGettingNextPot_ThenAKeyNotFoundExceptionIsThrown()
        {
            SetupAccounts(
                BuildAccountDataObject(AccountIdentifier, AccountEmail, PotOpenedEarlierToday),
                BuildAccountDataObject(OtherAccountIdentifier, OtherAccountEmail, PotOpenedEarlierToday));

            Assert.Throws<KeyNotFoundException>(() => accountService.GetNextPot());
        }

        [Test]
        public void GivenNoAccounts_WhenGettingNextPot_ThenAKeyNotFoundExceptionIsThrown()
        {
            SetupAccounts();

            Assert.Throws<KeyNotFoundException>(() => accountService.GetNextPot());
        }

        private void SetupAccounts(params AccountDataObject[] accounts)
            => accountRepositoryMock
                .Setup(repository => repository.Find(It.IsAny<Func<AccountDataObject, bool>>()))
                .Returns<Func<AccountDataObject, bool>>(predicate => accounts.Where(predicate).ToList());

        private static AccountDataObject BuildAccountDataObject() => BuildAccountDataObject(
            AccountIdentifier,
            AccountEmail,
            PotLastOpenedAt);

        private static AccountDataObject BuildAccountDataObject(
            Guid id,
            string email,
            DateTimeOffset? potLastOpenedAt) => new()
        {
            Id = id,
            Email = email,
            Password = AccountPassword,
            PotLastOpenedAt = potLastOpenedAt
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
