using System.Text.Json.Serialization;

using NuciAPI.Requests;

namespace HoneygainGatherersOrchestrator.Api.Requests
{
    /// <summary>
    /// Request to get accounts by device name.
    /// </summary>
    public class GetAccountByDeviceRequest : NuciApiRequest
    {
        /// <summary>
        /// Gets or sets the device name.
        /// </summary>
        [JsonPropertyName("deviceName")]
        public string DeviceName { get; set; } = string.Empty;
    }
}
