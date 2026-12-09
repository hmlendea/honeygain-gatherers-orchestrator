namespace HoneygainGatherersOrchestrator.Configuration
{
    /// <summary>
    /// Security settings describing the administrator and user API keys.
    /// </summary>
    public sealed class SecuritySettings
    {
        /// <summary>
        /// Administrator API key used for state-changing requests.
        /// </summary>
        public string AdministratorApiKey { get; set; } = string.Empty;

        /// <summary>
        /// User API key used for read requests.
        /// </summary>
        public string UserApiKey { get; set; } = string.Empty;
    }
}
