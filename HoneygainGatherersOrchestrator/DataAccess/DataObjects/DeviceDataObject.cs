using System;

using NuciDAL.DataObjects;

namespace HoneygainGatherersOrchestrator.DataAccess.DataObjects
{
    /// <summary>
    /// Data object representing a stored device name linked to an account.
    /// </summary>
    public sealed class DeviceDataObject : EntityBase<Guid>
    {
        /// <summary>
        /// Gets or sets the device name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier of the account to which this device is linked.
        /// </summary>
        public Guid AccountId { get; set; }

        /// <summary>
        /// Gets or sets the collecting settings of the device.
        /// </summary>
        public DeviceSettingsDataObject Settings { get; set; } = new();
    }
}
