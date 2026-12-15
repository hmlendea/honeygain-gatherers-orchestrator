using HoneyGain.Orchestrator.Api.Requests;

namespace HoneyGain.Orchestrator.Service
{
    /// <summary>
    /// Defines account service operations.
    /// </summary>
    public interface IAccountService
    {
        /// <summary>
        /// Adds an account.
        /// </summary>
        /// <param name="request">The request containing the account data.</param>
        void AddAccount(AddAccountRequest request);
    }
}
