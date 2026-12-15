using System;

namespace HoneyGain.Orchestrator.Service.Models
{
    /// <summary>
    /// Domain model representing HoneyGain accounts.
    /// </summary>
    public sealed class Account
    {
        /// <summary>
        /// Gets or sets the account identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the account e-mail address.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the account password.
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date and time at which the pot was last opened, or null when it has not been opened yet.
        /// </summary>
        public DateTimeOffset? PotLastOpenedAt { get; set; }
    }
}
