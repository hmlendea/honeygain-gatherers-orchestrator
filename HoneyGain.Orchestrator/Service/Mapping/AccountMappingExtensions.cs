using System;
using System.Collections.Generic;
using System.Linq;

using HoneyGain.Orchestrator.DataAccess.DataObjects;
using HoneyGain.Orchestrator.Service.Models;

namespace HoneyGain.Orchestrator.Service.Mapping
{
    /// <summary>
    /// Account mapping extensions for converting between data objects and domain models.
    /// </summary>
    internal static class AccountMappingExtensions
    {
        /// <summary>
        /// Converts the data object into a domain model.
        /// </summary>
        /// <param name="dataObject">The data object.</param>
        /// <returns>The domain model.</returns>
        internal static Account ToServiceModel(this AccountDataObject dataObject) => new()
        {
            Id = dataObject.Id,
            Email = dataObject.Email,
            Password = dataObject.Password,
            PotLastOpenedAt = dataObject.PotLastOpenedAt
        };

        /// <summary>
        /// Converts the domain model into a data object.
        /// </summary>
        /// <param name="domainModel">The domain model.</param>
        /// <returns>The data object.</returns>
        internal static AccountDataObject ToDataObject(this Account domainModel) => new()
        {
            Id = domainModel.Id,
            Email = domainModel.Email,
            Password = domainModel.Password,
            PotLastOpenedAt = domainModel.PotLastOpenedAt
        };

        /// <summary>
        /// Converts the data objects into domain models.
        /// </summary>
        /// <param name="dataObjects">The data objects.</param>
        /// <returns>The domain models.</returns>
        internal static IEnumerable<Account> ToServiceModels(this IEnumerable<AccountDataObject> dataObjects) =>
            dataObjects.Select(static dataObject => dataObject.ToServiceModel());

        /// <summary>
        /// Converts the domain models into data objects.
        /// </summary>
        /// <param name="domainModels">The domain models.</param>
        /// <returns>The data objects.</returns>
        internal static IEnumerable<AccountDataObject> ToDataObjects(this IEnumerable<Account> domainModels) =>
            domainModels.Select(static domainModel => domainModel.ToDataObject());
    }
}
