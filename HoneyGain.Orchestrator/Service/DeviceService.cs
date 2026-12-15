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
                    Password = account.Password,
                    PotLastOpenedAt = account.PotLastOpenedAt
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
                    AccountId = accountDataObject.Id,
                    Settings = BuildSettings(request.Settings).ToDataObject()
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

        public GetDeviceSettingsResponse GetDeviceSettings(string name)
        {
            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.DeviceName, name)
            ];

            logger.Info(
                MyOperation.GetDeviceSettings,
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

                DeviceSettings settings = deviceDataObject.Settings.ToServiceModel();

                logger.Info(
                    MyOperation.GetDeviceSettings,
                    OperationStatus.Success,
                    logInfos.Append(new(MyLogInfoKey.DeviceId, deviceDataObject.Id)));

                return BuildDeviceSettingsResponse(settings);
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.GetDeviceSettings,
                    OperationStatus.Failure,
                    exception,
                    logInfos);

                throw;
            }
        }

        public void ChangeDeviceSettings(string name, DeviceSettingsRequest request)
        {
            IEnumerable<LogInfo> logInfos =
            [
                new(MyLogInfoKey.DeviceName, name)
            ];

            logger.Info(
                MyOperation.ChangeDeviceSettings,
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

                DeviceSettings settings = deviceDataObject.Settings.ToServiceModel();

                ApplySettings(request, settings);
                settings.Validate();

                deviceDataObject.Settings = settings.ToDataObject();

                deviceRepository.Update(deviceDataObject);
                deviceRepository.SaveChanges();

                logger.Info(
                    MyOperation.ChangeDeviceSettings,
                    OperationStatus.Success,
                    logInfos.Append(new(MyLogInfoKey.DeviceId, deviceDataObject.Id)));
            }
            catch (Exception exception)
            {
                logger.Error(
                    MyOperation.ChangeDeviceSettings,
                    OperationStatus.Failure,
                    exception,
                    logInfos);

                throw;
            }
        }

        private static DeviceSettings BuildSettings(DeviceSettingsRequest? request)
        {
            DeviceSettings settings = new();

            if (request is not null)
            {
                ApplySettings(request, settings);
            }

            settings.Validate();

            return settings;
        }

        private static void ApplySettings(DeviceSettingsRequest request, DeviceSettings settings)
        {
            if (request.RetryIntervalMinutes is not null)
            {
                settings.RetryIntervalMinutes = request.RetryIntervalMinutes.Value;
            }

            if (request.CollectingNetwork is not null)
            {
                settings.CollectingNetwork = ParseCollectingNetwork(request.CollectingNetwork);
            }

            if (request.BatteryLevelLimit is not null)
            {
                settings.BatteryLevelLimit = request.BatteryLevelLimit.Value;
            }

            if (request.AllowCollectingOnMobileDataWhileRoaming is not null)
            {
                settings.AllowCollectingOnMobileDataWhileRoaming = request.AllowCollectingOnMobileDataWhileRoaming.Value;
            }

            if (request.WifiSsidBlacklist is not null)
            {
                settings.WifiSsidBlacklist = request.WifiSsidBlacklist;
            }
        }

        private static CollectingNetwork ParseCollectingNetwork(string value)
        {
            if (Enum.TryParse(value, true, out CollectingNetwork network) && Enum.IsDefined(network))
            {
                return network;
            }

            throw new ArgumentException(
                $"The collecting network '{value}' is not supported.",
                nameof(value));
        }

        private static GetDeviceSettingsResponse BuildDeviceSettingsResponse(DeviceSettings settings) => new()
        {
            RetryIntervalMinutes = settings.RetryIntervalMinutes,
            CollectingNetwork = settings.CollectingNetwork.ToString(),
            BatteryLevelLimit = settings.BatteryLevelLimit,
            AllowCollectingOnMobileDataWhileRoaming = settings.AllowCollectingOnMobileDataWhileRoaming,
            WifiSsidBlacklist = settings.WifiSsidBlacklist.ToList()
        };
    }
}
