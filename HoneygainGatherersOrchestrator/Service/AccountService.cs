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
            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.AccountId, request.AccountId),
                new(MyLogInfoKey.Email, request.Email)
            ];

            logger.Info(
                MyOperation.AddAccount,
                OperationStatus.Started,
                logInfos);

            try
            {
                bool accountAlreadyExists = accountRepository
                    .ContainsId(request.AccountId);

                if (accountAlreadyExists)
                {
                    throw new ArgumentException(
                        $"An account with identifier {request.AccountId} already exists.",
                        nameof(request.AccountId));
                }

                Account account = new()
                {
                    Id = request.AccountId,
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
