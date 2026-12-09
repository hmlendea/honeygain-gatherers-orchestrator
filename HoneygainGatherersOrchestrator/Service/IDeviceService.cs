using HoneygainGatherersOrchestrator.Api.Requests;
using HoneygainGatherersOrchestrator.Api.Responses;

namespace HoneygainGatherersOrchestrator.Service
{
    /// <summary>
    /// Defines device service operations.
    /// </summary>
    public interface IDeviceService
    {
        /// <summary>
        /// Gets the accounts linked to a device by device name.
        /// </summary>
        /// <param name="deviceName">The device name.</param>
        /// <returns>The accounts linked to the device.</returns>
        GetAccountByDeviceResponse GetAccountByDevice(string deviceName);

        /// <summary>
        /// Changes the account linked to a device.
        /// </summary>
        /// <param name="deviceName">The device name.</param>
        /// <param name="request">The request containing the new account identifier.</param>
        void ChangeDeviceAccount(string deviceName, ChangeDeviceAccountRequest request);
    }
}
