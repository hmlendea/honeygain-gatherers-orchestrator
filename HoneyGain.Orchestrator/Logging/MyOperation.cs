using NuciLog.Core;

namespace HoneyGain.Orchestrator.Logging
{
    /// <summary>
    /// Logging operations used by the HoneyGain Orchestrator services.
    /// </summary>
    public sealed class MyOperation : Operation
    {
        private MyOperation(string name) : base(name)
        {
        }

        /// <summary>
        /// Operation for adding an account.
        /// </summary>
        public static Operation AddAccount => new MyOperation(nameof(AddAccount));

        /// <summary>
        /// Operation for getting accounts by device name.
        /// </summary>
        public static Operation GetAccountByDevice => new MyOperation(nameof(GetAccountByDevice));

        /// <summary>
        /// Operation for getting the next account to open the pot for.
        /// </summary>
        public static Operation GetNextPot => new MyOperation(nameof(GetNextPot));

        /// <summary>
        /// Operation for changing the account linked to a device.
        /// </summary>
        public static Operation ChangeDeviceAccount => new MyOperation(nameof(ChangeDeviceAccount));

        /// <summary>
        /// Operation for creating a device.
        /// </summary>
        public static Operation CreateDevice => new MyOperation(nameof(CreateDevice));

        /// <summary>
        /// Operation for getting the settings of a device.
        /// </summary>
        public static Operation GetDeviceSettings => new MyOperation(nameof(GetDeviceSettings));

        /// <summary>
        /// Operation for changing the settings of a device.
        /// </summary>
        public static Operation ChangeDeviceSettings => new MyOperation(nameof(ChangeDeviceSettings));

        /// <summary>
        /// Operation for updating the pot last-opened timestamp of an account.
        /// </summary>
        public static Operation UpdatePotLastOpenedAt => new MyOperation(nameof(UpdatePotLastOpenedAt));
    }
}
