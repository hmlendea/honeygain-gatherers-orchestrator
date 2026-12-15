using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using NuciAPI.Requests;

namespace HoneyGain.Orchestrator.Api.Requests
{
    /// <summary>
    /// Request to add an account.
    /// </summary>
    public class AddAccountRequest : NuciApiRequest
    {
        /// <summary>
        /// Gets or sets the account e-mail address.
        /// </summary>
        [Required]
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the account password.
        /// </summary>
        [Required]
        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date and time at which the pot was last opened, or null when it has not been opened yet.
        /// </summary>
        [JsonPropertyName("potLastOpenedAt")]
        public DateTimeOffset? PotLastOpenedAt { get; set; }
    }
}
