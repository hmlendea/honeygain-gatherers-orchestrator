namespace HoneygainGatherersOrchestrator.Configuration
{
    /// <summary>
    /// Data store settings describing the paths to the JSON persistence files.
    /// </summary>
    public sealed class DataStoreSettings
    {
        /// <summary>
        /// Path to the accounts JSON store.
        /// </summary>
        public string AccountStorePath { get; set; } = string.Empty;

        /// <summary>
        /// Path to the devices JSON store.
        /// </summary>
        public string DeviceStorePath { get; set; } = string.Empty;
    }
}
