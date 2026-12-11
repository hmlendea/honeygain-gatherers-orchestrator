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
        /// <param name="name">The device name.</param>
        /// <returns>The accounts linked to the device.</returns>
        GetAccountByDeviceResponse GetAccountByDevice(string name);

        /// <summary>
        /// Creates a device linked to an account.
        /// </summary>
        /// <param name="request">The request containing the device name and linked account e-mail address.</param>
        void CreateDevice(CreateDeviceRequest request);

        /// <summary>
        /// Changes the account linked to an existing device.
        /// </summary>
        /// <param name="name">The device name.</param>
        /// <param name="request">The request containing the new account e-mail address.</param>
        void ChangeDeviceAccount(string name, ChangeDeviceAccountRequest request);

        /// <summary>
        /// Gets the settings of a device.
        /// </summary>
        /// <param name="name">The device name.</param>
        /// <returns>The settings of the device.</returns>
        GetDeviceSettingsResponse GetDeviceSettings(string name);

        /// <summary>
        /// Changes the settings of an existing device.
        /// </summary>
        /// <param name="name">The device name.</param>
        /// <param name="request">The request containing the new device settings.</param>
        void ChangeDeviceSettings(string name, DeviceSettingsRequest request);
    }
}
