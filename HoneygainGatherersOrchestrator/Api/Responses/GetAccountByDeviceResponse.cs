using System;
using System.Text.Json.Serialization;

using NuciAPI.Responses;

namespace HoneygainGatherersOrchestrator.Api.Responses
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
        [JsonPropertyName("deviceName")]
        public string DeviceName { get; set; } = string.Empty;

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
    }
}
