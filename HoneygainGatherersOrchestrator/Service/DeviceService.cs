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
        public GetAccountByDeviceResponse GetAccountByDevice(string deviceName)
        {
            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.DeviceName, deviceName)
            ];

            logger.Info(
                MyOperation.GetAccountByDevice,
                OperationStatus.Started,
                logInfos);

            try
            {
                DeviceDataObject? deviceDataObject = deviceRepository
                    .Find(device => device.Name.Equals(deviceName, StringComparison.OrdinalIgnoreCase))
                    .FirstOrDefault();

                if (deviceDataObject is null)
                {
                    throw new KeyNotFoundException($"No device named '{deviceName}' exists.");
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
                    DeviceName = device.Name,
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

        public void ChangeDeviceAccount(string deviceName, ChangeDeviceAccountRequest request)
        {
            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.DeviceName, deviceName),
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
                    .Find(device => device.Name.Equals(deviceName, StringComparison.OrdinalIgnoreCase))
                    .FirstOrDefault();

                if (deviceDataObject is null)
                {
                    deviceDataObject = new DeviceDataObject
                    {
                        Id = Guid.NewGuid(),
                        Name = deviceName,
                        AccountId = accountDataObject.Id
                    };

                    deviceRepository.Add(deviceDataObject);
                }
                else
                {
                    deviceDataObject.AccountId = accountDataObject.Id;

                    deviceRepository.Update(deviceDataObject);
                }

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
