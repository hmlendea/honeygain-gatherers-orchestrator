using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using NuciAPI.Requests;

namespace HoneyGain.Orchestrator.Api.Requests
{
    /// <summary>
    /// Request to update the date and time at which the pot was last opened.
    /// </summary>
    public class UpdatePotLastOpenedAtRequest : NuciApiRequest
    {
        /// <summary>
        /// Gets or sets the date and time at which the pot was last opened.
        /// </summary>
        [Required]
        [JsonPropertyName("potLastOpenedAt")]
        public DateTimeOffset? PotLastOpenedAt { get; set; }
    }
}
