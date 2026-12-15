using System;
using System.Collections.Generic;
using System.Linq;

using NuciDAL.Repositories;

using NuciLog.Core;

using HoneyGain.Orchestrator.Api.Requests;
using HoneyGain.Orchestrator.Api.Responses;
using HoneyGain.Orchestrator.DataAccess.DataObjects;
using HoneyGain.Orchestrator.Logging;
using HoneyGain.Orchestrator.Service.Mapping;
using HoneyGain.Orchestrator.Service.Models;

namespace HoneyGain.Orchestrator.Service
{
    public class AccountService(
        IFileRepository<Guid, AccountDataObject> accountRepository,
        TimeProvider timeProvider,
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

        public GetNextPotResponse GetNextPot()
        {
            IEnumerable<LogInfo> logInfos = [];

            logger.Info(
                MyOperation.GetNextPot,
                OperationStatus.Started,
                logInfos);

            try
            {
                DateTime today = timeProvider.GetUtcNow().UtcDateTime.Date;

                List<AccountDataObject> eligibleAccounts = accountRepository
                    .Find(account => account.PotLastOpenedAt is null ||
                        account.PotLastOpenedAt.Value.UtcDateTime.Date != today)
                    .ToList();

                if (eligibleAccounts.Count is 0)
                {
                    throw new KeyNotFoundException(
                        "No account with an unopened pot is available.");
                }

                AccountDataObject accountDataObject = eligibleAccounts[Random.Shared.Next(eligibleAccounts.Count)];

                logger.Info(
                    MyOperation.GetNextPot,
                    OperationStatus.Success,
                    logInfos.Append(new(MyLogInfoKey.AccountId, accountDataObject.Id)));

                return new GetNextPotResponse
                {
                    AccountId = accountDataObject.Id,
                    Email = accountDataObject.Email,
                    Password = accountDataObject.Password,
                    PotLastOpenedAt = accountDataObject.PotLastOpenedAt
                };
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.GetNextPot,
                    OperationStatus.Failure,
                    exception,
                    logInfos);

                throw;
            }
        }

        public void UpdatePotLastOpenedAt(string email, UpdatePotLastOpenedAtRequest request)
        {
            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.Email, email)
            ];

            logger.Info(
                MyOperation.UpdatePotLastOpenedAt,
                OperationStatus.Started,
                logInfos);

            try
            {
                AccountDataObject? accountDataObject = accountRepository
                    .Find(account => account.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                    .FirstOrDefault();

                if (accountDataObject is null)
                {
                    throw new KeyNotFoundException($"No account with e-mail '{email}' exists.");
                }

                accountDataObject.PotLastOpenedAt = request.PotLastOpenedAt;

                accountRepository.Update(accountDataObject);
                accountRepository.SaveChanges();

                logger.Info(
                    MyOperation.UpdatePotLastOpenedAt,
                    OperationStatus.Success,
                    logInfos.Append(new(MyLogInfoKey.AccountId, accountDataObject.Id)));
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.UpdatePotLastOpenedAt,
                    OperationStatus.Failure,
                    exception,
                    logInfos);

                throw;
            }
        }
    }
}
