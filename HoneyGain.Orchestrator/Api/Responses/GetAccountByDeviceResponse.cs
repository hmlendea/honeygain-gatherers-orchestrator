using System;
using System.Text.Json.Serialization;

using NuciAPI.Responses;

namespace HoneyGain.Orchestrator.Api.Responses
{
    /// <summary>
    /// Response containing the accounts linked to a device.
    /// </summary>
    public class GetAccountByDeviceResponse : NuciApiSuccessResponse
    {
        /// <summary>
        /// Gets or sets the device identifier.
        /// </summary>
        [JsonPropertyName("deviceId")]
        public Guid DeviceId { get; set; }

        /// <summary>
        /// Gets or sets the device name.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the linked account identifier.
        /// </summary>
        [JsonPropertyName("accountId")]
        public Guid AccountId { get; set; }

        /// <summary>
        /// Gets or sets the account e-mail address.
        /// </summary>
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the account password.
        /// </summary>
        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date and time at which the pot was last opened, or null when it has not been opened yet.
        /// </summary>
        [JsonPropertyName("potLastOpenedAt")]
        public DateTimeOffset? PotLastOpenedAt { get; set; }
    }
}
