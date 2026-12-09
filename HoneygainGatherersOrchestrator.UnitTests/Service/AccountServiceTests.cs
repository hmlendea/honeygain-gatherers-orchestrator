using System;
using System.Collections.Generic;
using System.Linq;

using Moq;

using NUnit.Framework;

using NuciDAL.Repositories;

using NuciLog.Core;

using HoneygainGatherersOrchestrator.Api.Requests;
using HoneygainGatherersOrchestrator.DataAccess.DataObjects;
using HoneygainGatherersOrchestrator.Service;

namespace HoneygainGatherersOrchestrator.UnitTests.Service
{
    [TestFixture]
    public class AccountServiceTests
    {
        private static readonly Guid AccountIdentifier = Guid.Parse("3f2504e0-4f89-11d3-9a0c-0305e82c3301");

        private static readonly string AccountEmail = "ilarion.pintilie@nucilandia.ro";

        private static readonly string AccountPassword = "P@ssw0rd!";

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
        public void GivenANewAccount_WhenAddingAccount_ThenTheAccountIsStored()
        {
            accountRepositoryMock
                .Setup(repository => repository.ContainsId(AccountIdentifier))
                .Returns(false);
            accountRepositoryMock
                .Setup(repository => repository.Find(It.IsAny<Func<AccountDataObject, bool>>()))
                .Returns<Func<AccountDataObject, bool>>(predicate => new List<AccountDataObject>().Where(predicate));

            accountService.AddAccount(BuildAddAccountRequest());

            accountRepositoryMock.Verify(
                repository => repository.Add(It.Is<AccountDataObject>(account =>
                    account.Id == AccountIdentifier &&
                    account.Email == AccountEmail &&
                    account.Password == AccountPassword)),
                Times.Once);
            accountRepositoryMock.Verify(
                repository => repository.SaveChanges(),
                Times.Once);
        }

        [Test]
        public void GivenAnExistingAccount_WhenAddingAccount_ThenAnArgumentExceptionIsThrown()
        {
            accountRepositoryMock
                .Setup(repository => repository.ContainsId(AccountIdentifier))
                .Returns(true);

            AddAccountRequest request = BuildAddAccountRequest();

            Assert.Throws<ArgumentException>(() => accountService.AddAccount(request));

            accountRepositoryMock.Verify(
                repository => repository.Add(It.IsAny<AccountDataObject>()),
                Times.Never);
            accountRepositoryMock.Verify(
                repository => repository.SaveChanges(),
                Times.Never);
        }

        private static AddAccountRequest BuildAddAccountRequest() => new()
        {
            AccountId = AccountIdentifier,
            Email = AccountEmail,
            Password = AccountPassword
        };
    }
}
