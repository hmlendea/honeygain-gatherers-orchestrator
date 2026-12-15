using System;
using System.Collections.Generic;

using NuciDAL.Repositories;

using NuciLog.Core;

using HoneyGain.Orchestrator.Api.Requests;
using HoneyGain.Orchestrator.DataAccess.DataObjects;
using HoneyGain.Orchestrator.Logging;
using HoneyGain.Orchestrator.Service.Mapping;
using HoneyGain.Orchestrator.Service.Models;

namespace HoneyGain.Orchestrator.Service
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
                    Password = request.Password,
                    PotLastOpenedAt = request.PotLastOpenedAt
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
