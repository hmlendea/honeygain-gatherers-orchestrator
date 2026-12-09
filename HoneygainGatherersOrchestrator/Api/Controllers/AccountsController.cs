using Microsoft.AspNetCore.Mvc;

using NuciAPI.Controllers;

using HoneygainGatherersOrchestrator.Api.Requests;
using HoneygainGatherersOrchestrator.Configuration;
using HoneygainGatherersOrchestrator.Service;

namespace HoneygainGatherersOrchestrator.Api.Controllers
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
