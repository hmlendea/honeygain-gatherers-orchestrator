using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using NuciAPI.Requests;

namespace HoneygainGatherersOrchestrator.Api.Requests
{
    /// <summary>
    /// Request to create a device linked to an account.
    /// </summary>
    public class CreateDeviceRequest : NuciApiRequest
    {
        /// <summary>
        /// Gets or sets the device name.
        /// </summary>
        [Required]
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the account e-mail address used to identify the account to link.
        /// </summary>
        [Required]
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the collecting settings of the device. Unspecified settings use their defaults.
        /// </summary>
        [JsonPropertyName("settings")]
        public DeviceSettingsRequest? Settings { get; set; }
    }
}
