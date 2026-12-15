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
    public class AccountServiceBranchTests
    {
        private static readonly string AccountEmail = "ilarion.pintilie@nucilandia.ro";

        private static readonly string AccountPassword = "P@ssw0rd!";

        private static readonly string OtherAccountEmail = "solaire@example.org";

        private static readonly string ThirdAccountEmail = "test@example.com";

        private static readonly DateTimeOffset PotLastOpenedAt =
            DateTimeOffset.Parse("2023-02-14T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly DateTimeOffset NewPotLastOpenedAt =
            DateTimeOffset.Parse("2020-05-21T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly DateTimeOffset Now =
            DateTimeOffset.Parse("2025-03-08T12:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly DateTimeOffset StartOfToday =
            DateTimeOffset.Parse("2025-03-08T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly DateTimeOffset EndOfToday =
            DateTimeOffset.Parse("2025-03-08T23:59:59Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly DateTimeOffset EndOfYesterday =
            DateTimeOffset.Parse("2025-03-07T23:59:59Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly DateTimeOffset StartOfTomorrow =
            DateTimeOffset.Parse("2025-03-09T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture);

        private static readonly Guid AccountIdentifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private static readonly Guid OtherAccountIdentifier = Guid.Parse("b58f0e2d-8c1c-4f7d-9a4e-2e6f3c5d1a7b");

        private static readonly Guid ThirdAccountIdentifier = Guid.Parse("6ba7b810-9dad-11d1-80b4-00c04fd430c8");

        private Mock<IFileRepository<Guid, AccountDataObject>> accountRepositoryMock;

        private Mock<ILogger> loggerMock;

        private AccountService accountService;

        [SetUp]
        public void SetUp()
        {
            accountRepositoryMock = new Mock<IFileRepository<Guid, AccountDataObject>>();
            loggerMock = new Mock<ILogger>();

            Mock<TimeProvider> timeProviderMock = new();
            timeProviderMock.Setup(static provider => provider.GetUtcNow()).Returns(Now);

            accountService = new AccountService(
                accountRepositoryMock.Object,
                timeProviderMock.Object,
                loggerMock.Object);
        }

        [Test]
        public void GivenANewAccount_WhenAddingAccount_ThenStartedAndSuccessAreLoggedWithoutPassword()
        {
            accountService.AddAccount(BuildAddAccountRequest());

            loggerMock.Verify(
                static logger => logger.Info(
                    It.Is<Operation>(static operation => operation.Name == nameof(MyOperation.AddAccount)),
                    It.Is<OperationStatus>(static status => status.Name == nameof(OperationStatus.Started)),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Once);
            loggerMock.Verify(
                static logger => logger.Info(
                    It.Is<Operation>(static operation => operation.Name == nameof(MyOperation.AddAccount)),
                    It.Is<OperationStatus>(static status => status.Name == nameof(OperationStatus.Success)),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Once);
            loggerMock.Verify(
                static logger => logger.Error(
                    It.IsAny<Operation>(),
                    It.IsAny<OperationStatus>(),
                    It.IsAny<Exception>(),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Never);
        }

        [Test]
        public void GivenARepositoryFailureOnAdd_WhenAddingAccount_ThenTheExceptionIsLoggedAndRethrown()
        {
            InvalidOperationException failure = new("Add failed.");
            accountRepositoryMock
                .Setup(repository => repository.Add(It.IsAny<AccountDataObject>()))
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => accountService.AddAccount(BuildAddAccountRequest()));

            Assert.That(exception, Is.SameAs(failure));
            VerifyFailureLogged(nameof(MyOperation.AddAccount));
            accountRepositoryMock.Verify(repository => repository.SaveChanges(), Times.Never);
        }

        [Test]
        public void GivenARepositoryFailureOnSave_WhenAddingAccount_ThenTheExceptionIsLoggedAndRethrown()
        {
            InvalidOperationException failure = new("Save failed.");
            accountRepositoryMock
                .Setup(repository => repository.SaveChanges())
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => accountService.AddAccount(BuildAddAccountRequest()));

            Assert.That(exception, Is.SameAs(failure));
            VerifyFailureLogged(nameof(MyOperation.AddAccount));
        }

        [Test]
        public void GivenANullPotLastOpenedAt_WhenAddingAccount_ThenNullIsStored()
        {
            AddAccountRequest request = BuildAddAccountRequest();
            request.PotLastOpenedAt = null;

            accountService.AddAccount(request);

            accountRepositoryMock.Verify(
                static repository => repository.Add(It.Is<AccountDataObject>(static account =>
                    !account.PotLastOpenedAt.HasValue)),
                Times.Once);
        }

        [Test]
        public void GivenTwoAdds_WhenAddingAccounts_ThenDistinctIdentifiersAreGenerated()
        {
            accountService.AddAccount(BuildAddAccountRequest());
            accountService.AddAccount(BuildAddAccountRequest());

            List<Guid> identifiers = [];
            accountRepositoryMock.Verify(
                repository => repository.Add(It.Is<AccountDataObject>(account =>
                    CaptureIdentifier(account, identifiers))),
                Times.Exactly(2));
            Assert.That(identifiers[0], Is.Not.EqualTo(Guid.Empty));
            Assert.That(identifiers[1], Is.Not.EqualTo(Guid.Empty));
            Assert.That(identifiers[0], Is.Not.EqualTo(identifiers[1]));
        }

        [Test]
        public void GivenAnAccountOpenedAtStartOfToday_WhenGettingNextPot_ThenItIsExcluded()
        {
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, StartOfToday));

            Assert.Throws<KeyNotFoundException>(() => accountService.GetNextPot());

            VerifyFailureLogged(nameof(MyOperation.GetNextPot));
        }

        [Test]
        public void GivenAnAccountOpenedAtEndOfToday_WhenGettingNextPot_ThenItIsExcluded()
        {
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, EndOfToday));

            Assert.Throws<KeyNotFoundException>(() => accountService.GetNextPot());
        }

        [Test]
        public void GivenAnAccountOpenedYesterday_WhenGettingNextPot_ThenItIsEligible()
        {
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, EndOfYesterday));

            GetNextPotResponse response = accountService.GetNextPot();

            Assert.That(response.AccountId, Is.EqualTo(AccountIdentifier));
            Assert.That(response.PotLastOpenedAt, Is.EqualTo(EndOfYesterday));
        }

        [Test]
        public void GivenAnAccountOpenedTomorrow_WhenGettingNextPot_ThenItIsEligible()
        {
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, StartOfTomorrow));

            GetNextPotResponse response = accountService.GetNextPot();

            Assert.That(response.AccountId, Is.EqualTo(AccountIdentifier));
        }

        [TestCase("2025-03-08T00:30:00+02:00")]
        [TestCase("2025-03-08T23:30:00-02:00")]
        public void GivenAnAccountWithANonUtcOffsetPotDate_WhenGettingNextPot_ThenUtcDateIsCompared(string isoValue)
        {
            DateTimeOffset openedAt = DateTimeOffset.Parse(isoValue, System.Globalization.CultureInfo.InvariantCulture);
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, openedAt));

            GetNextPotResponse response = accountService.GetNextPot();

            Assert.That(response.AccountId, Is.EqualTo(AccountIdentifier));
            Assert.That(response.PotLastOpenedAt, Is.EqualTo(openedAt));
        }

        [Test]
        public void GivenMultipleEligibleAccounts_WhenGettingNextPot_ThenOnlyEligibleAccountsAreEverReturned()
        {
            SetupAccounts(
                BuildAccountDataObject(AccountIdentifier, AccountEmail, StartOfToday),
                BuildAccountDataObject(OtherAccountIdentifier, OtherAccountEmail, null),
                BuildAccountDataObject(ThirdAccountIdentifier, ThirdAccountEmail, EndOfYesterday));

            for (int attempt = 0; attempt < 64; attempt += 1)
            {
                GetNextPotResponse response = accountService.GetNextPot();

                Assert.That(
                    response.AccountId,
                    Is.AnyOf(OtherAccountIdentifier, ThirdAccountIdentifier));
                Assert.That(response.Email, Is.AnyOf(OtherAccountEmail, ThirdAccountEmail));
            }
        }

        [Test]
        public void GivenARepositoryFailureOnFind_WhenGettingNextPot_ThenTheExceptionIsLoggedAndRethrown()
        {
            InvalidOperationException failure = new("Find failed.");
            accountRepositoryMock
                .Setup(repository => repository.Find(It.IsAny<Func<AccountDataObject, bool>>()))
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => accountService.GetNextPot());

            Assert.That(exception, Is.SameAs(failure));
            VerifyFailureLogged(nameof(MyOperation.GetNextPot));
        }

        [Test]
        public void GivenAnExistingAccount_WhenGettingNextPot_ThenStartedAndSuccessAreLogged()
        {
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, null));

            accountService.GetNextPot();

            loggerMock.Verify(
                static logger => logger.Info(
                    It.Is<Operation>(static operation => operation.Name == nameof(MyOperation.GetNextPot)),
                    It.Is<OperationStatus>(static status => status.Name == nameof(OperationStatus.Started)),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Once);
            loggerMock.Verify(
                static logger => logger.Info(
                    It.Is<Operation>(static operation => operation.Name == nameof(MyOperation.GetNextPot)),
                    It.Is<OperationStatus>(static status => status.Name == nameof(OperationStatus.Success)),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Once);
        }

        [TestCase("ILARION.PINTILIE@NUCILANDIA.RO")]
        [TestCase("Ilarion.Pintilie@Nucilandia.Ro")]
        public void GivenAnExistingAccount_WhenUpdatingWithDifferentCasing_ThenTheAccountIsUpdated(string email)
        {
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, PotLastOpenedAt));

            accountService.UpdatePotLastOpenedAt(email, BuildUpdatePotLastOpenedAtRequest());

            accountRepositoryMock.Verify(
                static repository => repository.Update(It.Is<AccountDataObject>(static account =>
                    account.Id == AccountIdentifier &&
                    account.PotLastOpenedAt == NewPotLastOpenedAt)),
                Times.Once);
        }

        [Test]
        public void GivenAMissingAccount_WhenUpdating_ThenFailureIsLoggedAndNothingIsSaved()
        {
            SetupAccounts(BuildAccountDataObject(AccountIdentifier, AccountEmail, PotLastOpenedAt));

            Assert.Throws<KeyNotFoundException>(
                () => accountService.UpdatePotLastOpenedAt(OtherAccountEmail, BuildUpdatePotLastOpenedAtRequest()));

            VerifyFailureLogged(nameof(MyOperation.UpdatePotLastOpenedAt));
            accountRepositoryMock.Verify(repository => repository.Update(It.IsAny<AccountDataObject>()), Times.Never);
            accountRepositoryMock.Verify(repository => repository.SaveChanges(), Times.Never);
        }

        [Test]
        public void GivenADuplicateEmail_WhenUpdating_ThenOnlyTheFirstMatchingAccountIsUpdated()
        {
            AccountDataObject first = BuildAccountDataObject(AccountIdentifier, AccountEmail, PotLastOpenedAt);
            AccountDataObject second = BuildAccountDataObject(OtherAccountIdentifier, AccountEmail, PotLastOpenedAt);
            SetupAccounts(first, second);

            accountService.UpdatePotLastOpenedAt(AccountEmail, BuildUpdatePotLastOpenedAtRequest());

            Assert.That(first.PotLastOpenedAt, Is.EqualTo(NewPotLastOpenedAt));
            Assert.That(second.PotLastOpenedAt, Is.EqualTo(PotLastOpenedAt));
        }

        [Test]
        public void GivenANullNewTimestamp_WhenUpdating_ThenNullIsStored()
        {
            SetupAccounts(BuildAccountDataObject());

            accountService.UpdatePotLastOpenedAt(
                AccountEmail,
                new UpdatePotLastOpenedAtRequest { PotLastOpenedAt = null });

            accountRepositoryMock.Verify(
                static repository => repository.Update(It.Is<AccountDataObject>(static account => !account.PotLastOpenedAt.HasValue)),
                Times.Once);
        }

        [Test]
        public void GivenARepositoryFailureOnUpdate_WhenUpdating_ThenTheExceptionIsLoggedAndRethrown()
        {
            SetupAccounts(BuildAccountDataObject());
            InvalidOperationException failure = new("Update failed.");
            accountRepositoryMock
                .Setup(repository => repository.Update(It.IsAny<AccountDataObject>()))
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => accountService.UpdatePotLastOpenedAt(AccountEmail, BuildUpdatePotLastOpenedAtRequest()));

            Assert.That(exception, Is.SameAs(failure));
            VerifyFailureLogged(nameof(MyOperation.UpdatePotLastOpenedAt));
            accountRepositoryMock.Verify(repository => repository.SaveChanges(), Times.Never);
        }

        [Test]
        public void GivenARepositoryFailureOnSave_WhenUpdating_ThenTheExceptionIsLoggedAndRethrown()
        {
            SetupAccounts(BuildAccountDataObject());
            InvalidOperationException failure = new("Save failed.");
            accountRepositoryMock
                .Setup(repository => repository.SaveChanges())
                .Throws(failure);

            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => accountService.UpdatePotLastOpenedAt(AccountEmail, BuildUpdatePotLastOpenedAtRequest()));

            Assert.That(exception, Is.SameAs(failure));
            VerifyFailureLogged(nameof(MyOperation.UpdatePotLastOpenedAt));
        }

        [Test]
        public void GivenAnExistingAccount_WhenUpdating_ThenStartedAndSuccessAreLogged()
        {
            SetupAccounts(BuildAccountDataObject());

            accountService.UpdatePotLastOpenedAt(AccountEmail, BuildUpdatePotLastOpenedAtRequest());

            loggerMock.Verify(
                static logger => logger.Info(
                    It.Is<Operation>(static operation => operation.Name == nameof(MyOperation.UpdatePotLastOpenedAt)),
                    It.Is<OperationStatus>(static status => status.Name == nameof(OperationStatus.Started)),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Once);
            loggerMock.Verify(
                static logger => logger.Info(
                    It.Is<Operation>(static operation => operation.Name == nameof(MyOperation.UpdatePotLastOpenedAt)),
                    It.Is<OperationStatus>(static status => status.Name == nameof(OperationStatus.Success)),
                    It.IsAny<IEnumerable<LogInfo>>()),
                Times.Once);
        }

        private static bool CaptureIdentifier(AccountDataObject account, List<Guid> identifiers)
            => Capture(account, identifiers);

        private static bool Capture(AccountDataObject account, List<Guid> identifiers)
        {
            identifiers.Add(account.Id);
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
