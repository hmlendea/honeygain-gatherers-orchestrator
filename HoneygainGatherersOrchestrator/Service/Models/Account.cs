using System;

namespace HoneygainGatherersOrchestrator.Service.Models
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
    }
}
