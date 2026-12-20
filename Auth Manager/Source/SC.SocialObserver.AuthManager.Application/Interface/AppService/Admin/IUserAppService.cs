using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.AuthManager.Application.Model.Admin.View;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Application.Interface.AppService.Admin
{
    /// <summary>
    /// The class that gathers the methods for applying transformations' rules to objects related to the users' processes.
    /// </summary>
    public interface IUserAppService
    {
        /// <summary>
        /// The method for creating a new user object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the creation process.</param>
        /// <returns>A <see cref="UserViewModel"/> for the result of the process.</returns>
        Task<UserViewModel> CreateAsync(CreateUserRequestModel requestModel);
        /// <summary>
        /// The method for obtaining a single user object.
        /// </summary>
        /// <param name="id">The id of the object to be retrieved.</param>
        /// <returns>A <see cref="UserViewModel"/> object for the result of the process.</returns>
        Task<UserViewModel> GetAsync(Guid id);
        /// <summary>
        /// The method for listing users filtered by application, client, e-mail, status, and created date.
        /// </summary>
        /// <param name="applicationId">The id of the application that owns the users.</param>
        /// <param name="clientId">The id of the client that owns the users.</param>
        /// <param name="email">The users' e-mail (or part of it).</param>
        /// <param name="status">The users' status id.</param>
        /// <param name="createdStart">The users' starting date for creation.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="UserViewModel"/> objects for the result of the process.</returns>
        Task<List<UserViewModel>> ListAsync(Guid? applicationId, Guid? clientId, string email, int? status, DateTime? createdStart);
        /// <summary>
        /// The method for updating a user object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the update of the object.</param>
        /// <returns>A <see cref="UserViewModel"/> object for the result of the process.</returns>
        Task<UserViewModel> UpdateAsync(UpdateUserRequestModel requestModel);
        /// <summary>
        /// The method for deleting a user object.
        /// </summary>
        /// <param name="id">The id of the user object to be deleted.</param>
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
