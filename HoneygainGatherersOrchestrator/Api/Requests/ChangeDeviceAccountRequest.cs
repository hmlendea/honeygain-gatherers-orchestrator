using System;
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
        /// Gets or sets the new account identifier.
        /// </summary>
        [JsonPropertyName("accountId")]
        public Guid AccountId { get; set; }
    }
}
