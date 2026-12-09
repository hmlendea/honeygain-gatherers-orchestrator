using System;
using System.Collections.Generic;

using NuciDAL.Repositories;

using NuciLog.Core;

using HoneygainGatherersOrchestrator.Api.Requests;
using HoneygainGatherersOrchestrator.DataAccess.DataObjects;
using HoneygainGatherersOrchestrator.Logging;
using HoneygainGatherersOrchestrator.Service.Mapping;
using HoneygainGatherersOrchestrator.Service.Models;

namespace HoneygainGatherersOrchestrator.Service
{
    public class AccountService(
        IFileRepository<Guid, AccountDataObject> accountRepository,
        ILogger logger) : IAccountService
    {
        public void AddAccount(AddAccountRequest request)
        {
            Guid accountId = Guid.NewGuid();

            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.AccountId, accountId),
                new(MyLogInfoKey.Email, request.Email)
            ];

            logger.Info(
                MyOperation.AddAccount,
                OperationStatus.Started,
                logInfos);

            try
            {
                Account account = new()
                {
                    Id = accountId,
                    Email = request.Email,
                    Password = request.Password
                };

                accountRepository.Add(account.ToDataObject());
                accountRepository.SaveChanges();

                logger.Info(
                    MyOperation.AddAccount,
                    OperationStatus.Success,
                    logInfos);
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.AddAccount,
                    OperationStatus.Failure,
                    exception,
                    logInfos);

                throw;
            }
        }
    }
}
