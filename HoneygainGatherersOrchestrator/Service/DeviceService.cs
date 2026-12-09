using System;
using System.Collections.Generic;
using System.Linq;

using NuciDAL.Repositories;

using NuciLog.Core;

using HoneygainGatherersOrchestrator.Api.Requests;
using HoneygainGatherersOrchestrator.Api.Responses;
using HoneygainGatherersOrchestrator.DataAccess.DataObjects;
using HoneygainGatherersOrchestrator.Logging;
using HoneygainGatherersOrchestrator.Service.Mapping;
using HoneygainGatherersOrchestrator.Service.Models;

namespace HoneygainGatherersOrchestrator.Service
{
    public class DeviceService(
        IFileRepository<Guid, AccountDataObject> accountRepository,
        IFileRepository<Guid, DeviceDataObject> deviceRepository,
        ILogger logger) : IDeviceService
    {
        public GetAccountByDeviceResponse GetAccountByDevice(string name)
        {
            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.DeviceName, name)
            ];

            logger.Info(
                MyOperation.GetAccountByDevice,
                OperationStatus.Started,
                logInfos);

            try
            {
                DeviceDataObject? deviceDataObject = deviceRepository
                    .Find(device => device.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    .FirstOrDefault();

                if (deviceDataObject is null)
                {
                    throw new KeyNotFoundException($"No device named '{name}' exists.");
                }

                Device device = deviceDataObject.ToServiceModel();

                Account account = accountRepository
                    .Get(device.AccountId)
                    .ToServiceModel();

                logger.Info(
                    MyOperation.GetAccountByDevice,
                    OperationStatus.Success,
                    logInfos.Append(new(MyLogInfoKey.AccountId, account.Id)));

                return new GetAccountByDeviceResponse
                {
                    DeviceId = device.Id,
                    Name = device.Name,
                    AccountId = account.Id,
                    Email = account.Email,
                    Password = account.Password
                };
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.GetAccountByDevice,
                    OperationStatus.Failure,
                    exception,
                    logInfos);

                throw;
            }
        }

        public void CreateDevice(CreateDeviceRequest request)
        {
            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.DeviceName, request.Name),
                new(MyLogInfoKey.Email, request.Email)
            ];

            logger.Info(
                MyOperation.CreateDevice,
                OperationStatus.Started,
                logInfos);

            try
            {
                if (deviceRepository
                    .Find(device => device.Name.Equals(request.Name, StringComparison.OrdinalIgnoreCase))
                    .Any())
                {
                    throw new ArgumentException(
                        $"A device named '{request.Name}' already exists.",
                        nameof(request.Name));
                }

                AccountDataObject? accountDataObject = accountRepository
                    .Find(account => account.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase))
                    .FirstOrDefault();

                if (accountDataObject is null)
                {
                    throw new KeyNotFoundException(
                        $"No account with e-mail '{request.Email}' exists.");
                }

                DeviceDataObject deviceDataObject = new()
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    AccountId = accountDataObject.Id
                };

                deviceRepository.Add(deviceDataObject);
                deviceRepository.SaveChanges();

                logger.Info(
                    MyOperation.CreateDevice,
                    OperationStatus.Success,
                    logInfos);
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.CreateDevice,
                    OperationStatus.Failure,
                    exception,
                    logInfos);

                throw;
            }
        }

        public void ChangeDeviceAccount(string name, ChangeDeviceAccountRequest request)
        {
            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.DeviceName, name),
                new(MyLogInfoKey.Email, request.Email)
            ];

            logger.Info(
                MyOperation.ChangeDeviceAccount,
                OperationStatus.Started,
                logInfos);

            try
            {
                AccountDataObject? accountDataObject = accountRepository
                    .Find(account => account.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase))
                    .FirstOrDefault();

                if (accountDataObject is null)
                {
                    throw new KeyNotFoundException(
                        $"No account with e-mail '{request.Email}' exists.");
                }

                DeviceDataObject? deviceDataObject = deviceRepository
                    .Find(device => device.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    .FirstOrDefault();

                if (deviceDataObject is null)
                {
                    throw new KeyNotFoundException(
                        $"No device named '{name}' exists.");
                }

                deviceDataObject.AccountId = accountDataObject.Id;

                deviceRepository.Update(deviceDataObject);
                deviceRepository.SaveChanges();

                logger.Info(
                    MyOperation.ChangeDeviceAccount,
                    OperationStatus.Success,
                    logInfos);
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.ChangeDeviceAccount,
                    OperationStatus.Failure,
                    exception,
                    logInfos);

                throw;
            }
        }
    }
}
