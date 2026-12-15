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

        private static AddAccountRequest BuildAddAccountRequest() => new()
        {
            Email = AccountEmail,
            Password = AccountPassword,
            PotLastOpenedAt = PotLastOpenedAt
        };
    }
}
