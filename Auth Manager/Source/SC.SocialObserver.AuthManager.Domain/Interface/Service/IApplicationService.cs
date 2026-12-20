using SC.SocialObserver.AuthManager.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Domain.Interface.Service
{
    /// <summary>
    /// The class for dealing with the business rules for the <see cref="Application"/>'s processes.
    /// </summary>
    public interface IApplicationService
    {
        /// <summary>
        /// The method for creating a new application object.
        /// </summary>
        /// <param name="dataModel">The model containing the information for the creation process.</param>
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
        /// <returns>A <see cref="Application"/> object for the result of the process.</returns>
        Task<Application> CreateAsync(Application dataModel, bool commit = true);
        /// <summary>
        /// The method for obtaining a single application object.
        /// </summary>
        /// <param name="id">The id of the object to be retrieved.</param>
        /// <returns>A <see cref="Application"/> object for the result of the process.</returns>
        Task<Application> GetAsync(Guid id);
        /// <summary>
        /// The method for listing applications filtered by client, name, status, and created date.
        /// </summary>
        /// <param name="clientId">The id of the client that owns the applications.</param>
        /// <param name="name">The applications' name (or part of it).</param>
        /// <param name="status">The applications' status id.</param>
        /// <param name="createdStart">The applications' starting date for creation.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="Application"/> objects for the result of the process.</returns>
        Task<List<Application>> ListAsync(Guid? clientId, string name, int? status, DateTime? createdStart);
        /// <summary>
        /// The method for updating an application object.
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
        /// <returns>A <see cref="Application"/> object for the result of the process.</returns>
        Task<Application> UpdateAsync(Application dataModel, bool commit = true);
        /// <summary>
        /// The method for deleting an application object.
        /// </summary>
        /// <param name="id">The id of the application object to be deleted.</param>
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
