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
        public void GivenANewAccount_WhenAddingAccount_ThenTheAccountIsStoredWithAServerGeneratedIdentifier()
        {
            accountService.AddAccount(BuildAddAccountRequest());

            accountRepositoryMock.Verify(
                repository => repository.Add(It.Is<AccountDataObject>(account =>
                    account.Id != Guid.Empty &&
                    account.Email == AccountEmail &&
                    account.Password == AccountPassword)),
                Times.Once);
            accountRepositoryMock.Verify(
                repository => repository.SaveChanges(),
                Times.Once);
        }

        private static AddAccountRequest BuildAddAccountRequest() => new()
        {
            Email = AccountEmail,
            Password = AccountPassword
        };
    }
}
