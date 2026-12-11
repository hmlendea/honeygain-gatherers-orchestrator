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
        /// <param name="name">The device name.</param>
        /// <returns>The action result.</returns>
        [HttpGet("{name}")]
        public ActionResult Get([FromRoute] string name)
        {
            GetAccountByDeviceRequest request = new()
            {
                Name = name
            };

            return ProcessRequest(request, () => service.GetAccountByDevice(name), userAuthorisation);
        }

        /// <summary>
        /// Creates a device linked to an account.
        /// </summary>
        /// <param name="request">The request containing the device name and linked account e-mail address.</param>
        /// <returns>The action result.</returns>
        [HttpPost]
        public ActionResult Post([FromBody] CreateDeviceRequest request)
            => ProcessRequest(request, () => service.CreateDevice(request), adminAuthorisation);

        /// <summary>
        /// Changes the account linked to a device.
        /// </summary>
        /// <param name="name">The device name.</param>
        /// <param name="request">The request containing the new account e-mail address.</param>
        /// <returns>The action result.</returns>
        [HttpPut("{name}/account")]
        public ActionResult PutAccount(
            [FromRoute] string name,
            [FromBody] ChangeDeviceAccountRequest request)
            => ProcessRequest(request, () => service.ChangeDeviceAccount(name, request), adminAuthorisation);

        /// <summary>
        /// Gets the collecting settings of a device.
        /// </summary>
        /// <param name="name">The device name.</param>
        /// <returns>The action result.</returns>
        [HttpGet("{name}/settings")]
        public ActionResult GetSettings([FromRoute] string name)
        {
            GetDeviceSettingsRequest request = new()
            {
                Name = name
            };

            return ProcessRequest(request, () => service.GetDeviceSettings(name), userAuthorisation);
        }

        /// <summary>
        /// Changes the collecting settings of an existing device.
        /// </summary>
        /// <param name="name">The device name.</param>
        /// <param name="request">The request containing the new device settings.</param>
        /// <returns>The action result.</returns>
        [HttpPut("{name}/settings")]
        public ActionResult PutSettings(
            [FromRoute] string name,
            [FromBody] DeviceSettingsRequest request)
            => ProcessRequest(request, () => service.ChangeDeviceSettings(name, request), adminAuthorisation);
    }
}
