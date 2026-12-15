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

        /// <summary>
        /// Updates the date and time at which the pot was last opened for an account.
        /// </summary>
        /// <param name="email">The account e-mail address.</param>
        /// <param name="request">The request containing the new pot last-opened timestamp.</param>
        void UpdatePotLastOpenedAt(string email, UpdatePotLastOpenedAtRequest request);
    }
}
