using System;
using System.Collections.Generic;
using System.Linq;

using HoneygainGatherersOrchestrator.DataAccess.DataObjects;
using HoneygainGatherersOrchestrator.Service.Models;

namespace HoneygainGatherersOrchestrator.Service.Mapping
{
    /// <summary>
    /// Device mapping extensions for converting between data objects and domain models.
    /// </summary>
    internal static class DeviceMappingExtensions
    {
        /// <summary>
        /// Converts the data object into a domain model.
        /// </summary>
        /// <param name="dataObject">The data object.</param>
        /// <returns>The domain model.</returns>
        internal static Device ToServiceModel(this DeviceDataObject dataObject) => new()
        {
            Id = dataObject.Id,
            Name = dataObject.Name,
            AccountId = dataObject.AccountId,
            Settings = dataObject.Settings.ToServiceModel()
        };

        /// <summary>
        /// Converts the domain model into a data object.
        /// </summary>
        /// <param name="domainModel">The domain model.</param>
        /// <returns>The data object.</returns>
        internal static DeviceDataObject ToDataObject(this Device domainModel) => new()
        {
            Id = domainModel.Id,
            Name = domainModel.Name,
            AccountId = domainModel.AccountId,
            Settings = domainModel.Settings.ToDataObject()
        };

        /// <summary>
        /// Converts the data objects into domain models.
        /// </summary>
        /// <param name="dataObjects">The data objects.</param>
        /// <returns>The domain models.</returns>
        internal static IEnumerable<Device> ToServiceModels(this IEnumerable<DeviceDataObject> dataObjects) =>
            dataObjects.Select(dataObject => dataObject.ToServiceModel());

        /// <summary>
        /// Converts the domain models into data objects.
        /// </summary>
        /// <param name="domainModels">The domain models.</param>
        /// <returns>The data objects.</returns>
        internal static IEnumerable<DeviceDataObject> ToDataObjects(this IEnumerable<Device> domainModels) =>
            domainModels.Select(domainModel => domainModel.ToDataObject());
    }
}
