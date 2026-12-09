using NuciLog.Core;

namespace HoneygainGatherersOrchestrator.Logging
{
    /// <summary>
    /// Structured logging keys used by the HoneyGain gatherers orchestrator services.
    /// </summary>
    public sealed class MyLogInfoKey : LogInfoKey
    {
        private MyLogInfoKey(string name) : base(name)
        {
        }

        /// <summary>
        /// Account identifier key.
        /// </summary>
        public static LogInfoKey AccountId => new MyLogInfoKey(nameof(AccountId));

        /// <summary>
        /// Account e-mail key.
        /// </summary>
        public static LogInfoKey Email => new MyLogInfoKey(nameof(Email));

        /// <summary>
        /// Device identifier key.
        /// </summary>
        public static LogInfoKey DeviceId => new MyLogInfoKey(nameof(DeviceId));

        /// <summary>
        /// Device name key.
        /// </summary>
        public static LogInfoKey DeviceName => new MyLogInfoKey(nameof(DeviceName));

        /// <summary>
        /// Count key.
        /// </summary>
        public static LogInfoKey Count => new MyLogInfoKey(nameof(Count));
    }
}
