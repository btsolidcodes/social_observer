using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.AuthManager.Application.Model.Admin.View;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Application.Interface.AppService.Admin
{
    /// <summary>
    /// The class that gathers the methods for applying transformations' rules to objects related to the clients' processes.
    /// </summary>
    public interface IClientAppService
    {
        /// <summary>
        /// The method for creating a new client object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the creation process.</param>
        /// <returns>A <see cref="ClientViewModel"/> for the result of the process.</returns>
        Task<ClientViewModel> CreateAsync(CreateClientRequestModel requestModel);
        /// <summary>
        /// The method for obtaining a single client object.
        /// </summary>
        /// <param name="id">The id of the object to be retrieved.</param>
        /// <returns>A <see cref="ClientViewModel"/> object for the result of the process.</returns>
        Task<ClientViewModel> GetAsync(Guid id);
        /// <summary>
        /// The method for listing clients filtered by name, status, and created date.
        /// </summary>
        /// <param name="name">The clients' name (or part of it).</param>
        /// <param name="status">The clients' status id.</param>
        /// <param name="createdStart">The clients' starting date for creation.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ClientViewModel"/> objects for the result of the process.</returns>
        Task<List<ClientViewModel>> ListAsync(string name, int? status, DateTime? createdStart);
        /// <summary>
        /// The method for updating a client object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the update of the object.</param>
        /// <returns>A <see cref="ClientViewModel"/> object for the result of the process.</returns>
        Task<ClientViewModel> UpdateAsync(UpdateClientRequestModel requestModel);
        /// <summary>
        /// The method for deleting a client object.
        /// </summary>
        /// <param name="id">The id of the client object to be deleted.</param>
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
