using System;
using System.Text.Json.Serialization;

using NuciAPI.Responses;

namespace HoneyGain.Orchestrator.Api.Responses
{
    /// <summary>
    /// Response containing the next account to open the pot for.
    /// </summary>
    public class GetNextPotResponse : NuciApiSuccessResponse
    {
        /// <summary>
        /// Gets or sets the selected account identifier.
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
