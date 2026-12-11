using System;

namespace HoneygainGatherersOrchestrator.Service.Models
{
    /// <summary>
    /// Domain model representing a device name linked to an account.
    /// </summary>
    public sealed class Device
    {
        /// <summary>
        /// Gets or sets the device identifier.
        /// </summary>
        public Guid Id { get; set; }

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
        public DeviceSettings Settings { get; set; } = new();
    }
}
