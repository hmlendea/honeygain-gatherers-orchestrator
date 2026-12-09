using System.Text.Json.Serialization;

using NuciAPI.Requests;

namespace HoneygainGatherersOrchestrator.Api.Requests
{
    /// <summary>
    /// Request to change the account linked to a device.
    /// </summary>
    public class ChangeDeviceAccountRequest : NuciApiRequest
    {
        /// <summary>
        /// Gets or sets the account e-mail address used to identify the account to link.
        /// </summary>
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;
    }
}
