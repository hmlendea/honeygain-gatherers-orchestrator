using System;
using System.Linq;

using HoneygainGatherersOrchestrator.DataAccess.DataObjects;
using HoneygainGatherersOrchestrator.Service.Models;

namespace HoneygainGatherersOrchestrator.Service.Mapping
{
    /// <summary>
    /// Device settings mapping extensions for converting between data objects and domain models.
    /// </summary>
    internal static class DeviceSettingsMappingExtensions
    {
        /// <summary>
        /// Converts the data object into a domain model.
        /// </summary>
        /// <param name="dataObject">The data object.</param>
        /// <returns>The domain model.</returns>
        internal static DeviceSettings ToServiceModel(this DeviceSettingsDataObject dataObject) => new()
        {
            RetryIntervalMinutes = dataObject.RetryIntervalMinutes,
            CollectingNetwork = ParseCollectingNetwork(dataObject.CollectingNetwork),
            BatteryLevelLimit = dataObject.BatteryLevelLimit,
            AllowCollectingOnMobileDataWhileRoaming = dataObject.AllowCollectingOnMobileDataWhileRoaming,
            WifiSsidBlacklist = dataObject.WifiSsidBlacklist
        };

        /// <summary>
        /// Converts the domain model into a data object.
        /// </summary>
        /// <param name="domainModel">The domain model.</param>
        /// <returns>The data object.</returns>
        internal static DeviceSettingsDataObject ToDataObject(this DeviceSettings domainModel) => new()
        {
            RetryIntervalMinutes = domainModel.RetryIntervalMinutes,
            CollectingNetwork = domainModel.CollectingNetwork.ToString(),
            BatteryLevelLimit = domainModel.BatteryLevelLimit,
            AllowCollectingOnMobileDataWhileRoaming = domainModel.AllowCollectingOnMobileDataWhileRoaming,
            WifiSsidBlacklist = domainModel.WifiSsidBlacklist.ToList()
        };

        private static CollectingNetwork ParseCollectingNetwork(string value)
        {
            if (Enum.TryParse(value, true, out CollectingNetwork network) && Enum.IsDefined(network))
            {
                return network;
            }

            return DeviceSettings.DefaultCollectingNetwork;
        }
    }
}
