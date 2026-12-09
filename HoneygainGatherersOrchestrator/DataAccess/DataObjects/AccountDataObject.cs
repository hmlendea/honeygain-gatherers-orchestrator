using System;

using NuciDAL.DataObjects;

namespace HoneygainGatherersOrchestrator.DataAccess.DataObjects
{
    /// <summary>
    /// Data object representing stored HoneyGain accounts.
    /// </summary>
    public sealed class AccountDataObject : EntityBase<Guid>
    {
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
