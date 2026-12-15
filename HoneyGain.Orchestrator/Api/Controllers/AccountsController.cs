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

        /// <summary>
        /// Creates an account.
        /// </summary>
        /// <param name="request">The request containing the account data.</param>
        /// <returns>The action result.</returns>
        [HttpPost]
        public ActionResult Post([FromBody] AddAccountRequest request)
            => ProcessRequest(request, () => service.AddAccount(request), adminAuthorisation);
    }
}
