using System.Collections.Generic;

namespace HoneygainGatherersOrchestrator.DataAccess.DataObjects
{
    /// <summary>
    /// Data object representing the stored collecting settings of a device.
    /// </summary>
    public sealed class DeviceSettingsDataObject
    {
        /// <summary>
        /// Gets or sets the interval, in minutes, between retries after a failed collection attempt.
        /// </summary>
        public int RetryIntervalMinutes { get; set; } = 10;

        /// <summary>
        /// Gets or sets the network over which collecting is permitted.
        /// </summary>
        public string CollectingNetwork { get; set; } = "Any";

        /// <summary>
        /// Gets or sets the battery level at or above which collecting is permitted, as a percentage.
        /// </summary>
        public int BatteryLevelLimit { get; set; } = 50;

        /// <summary>
        /// Gets or sets a value indicating whether collecting may use mobile data while roaming.
        /// </summary>
        public bool AllowCollectingOnMobileDataWhileRoaming { get; set; }

        /// <summary>
        /// Gets or sets the exact Wi-Fi SSIDs over which collecting is not permitted.
        /// </summary>
        public List<string> WifiSsidBlacklist { get; set; } = [];
    }
}
