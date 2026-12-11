using System.Text.Json.Serialization;

using NuciAPI.Requests;

namespace HoneygainGatherersOrchestrator.Api.Requests
{
    /// <summary>
    /// Request to get the settings of a device.
    /// </summary>
    public class GetDeviceSettingsRequest : NuciApiRequest
    {
        /// <summary>
        /// Gets or sets the device name.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
