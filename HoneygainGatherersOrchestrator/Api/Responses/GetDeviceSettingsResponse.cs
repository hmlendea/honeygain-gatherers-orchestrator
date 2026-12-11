using System.Collections.Generic;
using System.Text.Json.Serialization;

using NuciAPI.Responses;

namespace HoneygainGatherersOrchestrator.Api.Responses
{
    /// <summary>
    /// Response containing the collecting settings of a device.
    /// </summary>
    public class GetDeviceSettingsResponse : NuciApiSuccessResponse
    {
        /// <summary>
        /// Gets or sets the interval, in minutes, between retries after a failed collection attempt.
        /// </summary>
        [JsonPropertyName("retryIntervalMinutes")]
        public int RetryIntervalMinutes { get; set; }

        /// <summary>
        /// Gets or sets the network over which collecting is permitted.
        /// </summary>
        [JsonPropertyName("collectingNetwork")]
        public string CollectingNetwork { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the battery level at or above which collecting is permitted, as a percentage.
        /// </summary>
        [JsonPropertyName("batteryLevelLimit")]
        public int BatteryLevelLimit { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether collecting may use mobile data while roaming.
        /// </summary>
        [JsonPropertyName("allowCollectingOnMobileDataWhileRoaming")]
        public bool AllowCollectingOnMobileDataWhileRoaming { get; set; }

        /// <summary>
        /// Gets or sets the exact Wi-Fi SSIDs over which collecting is not permitted.
        /// </summary>
        [JsonPropertyName("wifiSsidBlacklist")]
        public IList<string> WifiSsidBlacklist { get; set; } = [];
    }
}
