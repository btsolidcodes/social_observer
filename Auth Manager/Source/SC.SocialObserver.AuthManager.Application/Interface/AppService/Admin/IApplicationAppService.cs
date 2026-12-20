using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.AuthManager.Application.Model.Admin.View;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Application.Interface.AppService.Admin
{
    /// <summary>
    /// The class that gathers the methods for applying transformations' rules to objects related to the applications' processes.
    /// </summary>
    public interface IApplicationAppService
    {
        /// <summary>
        /// The method for creating a new application object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the creation process.</param>
        /// <returns>A <see cref="ApplicationViewModel"/> object for the result of the process.</returns>
        Task<ApplicationViewModel> CreateAsync(CreateApplicationRequestModel requestModel);
        /// <summary>
        /// The method for obtaining a single application object.
        /// </summary>
        /// <param name="id">The id of the object to be retrieved.</param>
        /// <returns>A <see cref="ApplicationViewModel"/> object for the result of the process.</returns>
        Task<ApplicationViewModel> GetAsync(Guid id);
        /// <summary>
        /// The method for listing applications filtered by client, name, status, and created date.
        /// </summary>
        /// <param name="clientId">The id of the client that owns the applications.</param>
        /// <param name="name">The applications' name (or part of it).</param>
        /// <param name="status">The applications' status id.</param>
        /// <param name="createdStart">The applications' starting date for creation.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ApplicationViewModel"/> objects for the result of the process.</returns>
        Task<List<ApplicationViewModel>> ListAsync(Guid? clientId, string name, int? status, DateTime? createdStart);
        /// <summary>
        /// The method for updating an application object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the update of the object.</param>
        /// <returns>A <see cref="ApplicationViewModel"/> object for the result of the process.</returns>
        Task<ApplicationViewModel> UpdateAsync(UpdateApplicationRequestModel requestModel);
        /// <summary>
        /// The method for deleting an application object.
        /// </summary>
        /// <param name="id">The id of the application object to be deleted.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description><see langword="True"/> if the process is successful, and</description>
        /// </item>
        /// <item>
        /// <description><see langword="False"/> if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        Task<bool> DeleteAsync(Guid id);
    }
}
