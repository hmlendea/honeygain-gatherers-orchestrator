using HoneygainGatherersOrchestrator.Api.Requests;

namespace HoneygainGatherersOrchestrator.Service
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
