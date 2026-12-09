using Microsoft.AspNetCore.Mvc;

using NuciAPI.Controllers;

using HoneygainGatherersOrchestrator.Api.Requests;
using HoneygainGatherersOrchestrator.Configuration;
using HoneygainGatherersOrchestrator.Service;

namespace HoneygainGatherersOrchestrator.Api.Controllers
{
    /// <summary>
    /// Controller for device operations.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class DevicesController(
        IDeviceService service,
        SecuritySettings securitySettings) : NuciApiController
    {
        private readonly NuciApiAuthorisation adminAuthorisation = NuciApiAuthorisation.ApiKey(securitySettings.AdministratorApiKey);
        private readonly NuciApiAuthorisation userAuthorisation = NuciApiAuthorisation.ApiKey(securitySettings.UserApiKey);

        /// <summary>
        /// Gets the accounts linked to a device by device name.
        /// </summary>
        /// <param name="deviceName">The device name.</param>
        /// <returns>The action result.</returns>
        [HttpGet("{deviceName}")]
        public ActionResult Get([FromRoute] string deviceName)
        {
            GetAccountByDeviceRequest request = new()
            {
                DeviceName = deviceName
            };

            return ProcessRequest(request, () => service.GetAccountByDevice(deviceName), userAuthorisation);
        }

        /// <summary>
        /// Changes the account linked to a device.
        /// </summary>
        /// <param name="deviceName">The device name.</param>
        /// <param name="request">The request containing the new account identifier.</param>
        /// <returns>The action result.</returns>
        [HttpPut("{deviceName}/account")]
        public ActionResult PutAccount(
            [FromRoute] string deviceName,
            [FromBody] ChangeDeviceAccountRequest request)
            => ProcessRequest(request, () => service.ChangeDeviceAccount(deviceName, request), adminAuthorisation);
    }
}
