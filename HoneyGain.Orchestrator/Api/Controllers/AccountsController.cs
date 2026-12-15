using Microsoft.AspNetCore.Mvc;

using NuciAPI.Controllers;

using HoneyGain.Orchestrator.Api.Requests;
using HoneyGain.Orchestrator.Configuration;
using HoneyGain.Orchestrator.Service;

namespace HoneyGain.Orchestrator.Api.Controllers
{
    /// <summary>
    /// Controller for account operations.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class AccountsController(
        IAccountService service,
        SecuritySettings securitySettings) : NuciApiController
    {
        private readonly NuciApiAuthorisation adminAuthorisation = NuciApiAuthorisation.ApiKey(securitySettings.AdministratorApiKey);
        private readonly NuciApiAuthorisation userAuthorisation = NuciApiAuthorisation.ApiKey(securitySettings.UserApiKey);

        /// <summary>
        /// Creates an account.
        /// </summary>
        /// <param name="request">The request containing the account data.</param>
        /// <returns>The action result.</returns>
        [HttpPost]
        public ActionResult Post([FromBody] AddAccountRequest request)
            => ProcessRequest(request, () => service.AddAccount(request), adminAuthorisation);

        /// <summary>
        /// Gets the next account to open the pot for.
        /// </summary>
        /// <returns>The action result.</returns>
        [HttpGet("next-pot")]
        public ActionResult GetNextPot()
        {
            GetNextPotRequest request = new();

            return ProcessRequest(request, () => service.GetNextPot(), userAuthorisation);
        }

        /// <summary>
        /// Updates the date and time at which the pot was last opened for an account.
        /// </summary>
        /// <param name="email">The account e-mail address.</param>
        /// <param name="request">The request containing the new pot last-opened timestamp.</param>
        /// <returns>The action result.</returns>
        [HttpPut("{email}/pot-last-opened-at")]
        public ActionResult PutPotLastOpenedAt(
            [FromRoute] string email,
            [FromBody] UpdatePotLastOpenedAtRequest request)
            => ProcessRequest(request, () => service.UpdatePotLastOpenedAt(email, request), userAuthorisation);
    }
}
