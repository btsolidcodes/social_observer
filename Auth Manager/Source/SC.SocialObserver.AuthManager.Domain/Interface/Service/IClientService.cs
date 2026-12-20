using SC.SocialObserver.AuthManager.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Domain.Interface.Service
{
    /// <summary>
    /// The class for dealing with the business rules for the <see cref="Client"/>'s processes.
    /// </summary>
    public interface IClientService
    {
        /// <summary>
        /// The method for creating a new client object.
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
        /// <returns>A <see cref="Client"/> for the result of the process.</returns>
        Task<Client> CreateAsync(Client dataModel, bool commit = true);
        /// <summary>
        /// The method for obtaining a single client object.
        /// </summary>
        /// <param name="id">The id of the object to be retrieved.</param>
        /// <returns>A <see cref="Client"/> object for the result of the process.</returns>
        Task<Client> GetAsync(Guid id);
        /// <summary>
        /// The method for listing clients filtered by name, status, and created date.
        /// </summary>
        /// <param name="name">The clients' name (or part of it).</param>
        /// <param name="status">The clients' status id.</param>
        /// <param name="createdStart">The clients' starting date for creation.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="Client"/> objects for the result of the process.</returns>
        Task<List<Client>> ListAsync(string name, int? status, DateTime? createdStart);
        /// <summary>
        /// The method for updating a client object.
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
        /// <returns>A <see cref="Client"/> object for the result of the process.</returns>
        Task<Client> UpdateAsync(Client dataModel, bool commit = true);
        /// <summary>
        /// The method for deleting a client object.
        /// </summary>
        /// <param name="id">The id of the client object to be deleted.</param>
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
