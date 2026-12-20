using SC.SocialObserver.AuthManager.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Domain.Interface.Service
{
    /// <summary>
    /// The class for dealing with the business rules related to the users processes.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// The method for creating a new user object.
        /// </summary>
        /// <param name="dataModel">The model containing the information for the creation process.</param>
        /// <param name="role">The user's role.</param>
        /// <returns>A <see cref="User"/> for the result of the process.</returns>
        Task<User> CreateAsync(User dataModel, int role);
        /// <summary>
        /// The method for obtaining a single user object.
        /// </summary>
        /// <param name="id">The id of the object to be retrieved.</param>
        /// <returns>A <see cref="User"/> object for the result of the process.</returns>
        Task<User> GetAsync(Guid id);
        /// <summary>
        /// The method for listing users filtered by application, client, e-mail, status, and created date.
        /// </summary>
        /// <param name="applicationId">The id of the application that owns the users.</param>
        /// <param name="clientId">The id of the client that owns the users.</param>
        /// <param name="email">The users' e-mail (or part of it).</param>
        /// <param name="status">The users' status id.</param>
        /// <param name="createdStart">The users' starting date for creation.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="User"/> objects for the result of the process.</returns>
        Task<List<User>> ListAsync(Guid? applicationId, Guid? clientId, string email, int? status, DateTime? createdStart);
        /// <summary>
        /// The method for updating a user object.
        /// </summary>
        /// <param name="dataModel">The model containing the information for the update of the object.</param>
        /// <param name="commit">
        /// The flag indifcating if the operation should be committed:
        /// <list type="bullet">
        /// <item>
        /// <description><see langword="True"/> if the operation should be committed, and</description>
        /// </item>
        /// <item>
        /// <description><see langword="False"/> if the operation shouldn't be committed.</description>
        /// </item>
        /// </list>
        /// </param>
        /// <returns>A <see cref="User"/> object for the result of the process.</returns>
        Task<User> UpdateAsync(User dataModel, bool commit = true);
        /// <summary>
        /// The method for deleting a user object.
        /// </summary>
        /// <param name="id">The id of the user object to be deleted.</param>
        /// <param name="commit">
        /// The flag indifcating if the operation should be committed:
        /// <list type="bullet">
        /// <item>
        /// <description><see langword="True"/> if the operation should be committed, and</description>
        /// </item>
        /// <item>
        /// <description><see langword="False"/> if the operation shouldn't be committed.</description>
        /// </item>
        /// </list>
        /// </param>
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
        Task<bool> DeleteAsync(Guid id, bool commit = true);
        /// <summary>
        /// The call for the implementation of the IDisposable interface - disposing of the context.
        /// </summary>
        void Dispose();
    }
}
