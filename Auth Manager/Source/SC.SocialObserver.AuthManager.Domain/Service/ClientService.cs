using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Interface.Repository;
using SC.SocialObserver.AuthManager.Domain.Interface.Service;
using SC.SocialObserver.AuthManager.Domain.Properties;
using SC.SocialObserver.AuthManager.Domain.Utils;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Domain.Service
{
    ///<inheritdoc cref="IClientService"/>
    public class ClientService : CommonService, IClientService
    {
        private readonly Lazy<IBaseUnitOfWork> _baseUnitOfWork;
        private readonly Lazy<IClientRepository> _clientRepository;

        /// <summary>
        /// The <see cref="ClientService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="clientRepository">The interface surface of the <see cref="IClientRepository"/> registered service for distributed access across other services/classes.</param>
        public ClientService(Lazy<IBaseUnitOfWork> baseUnitOfWork, Lazy<IClientRepository> clientRepository) : base(baseUnitOfWork)
        {
            BusinessErrorMessages.Culture = CultureInfo.CurrentCulture;

            _baseUnitOfWork = baseUnitOfWork ?? throw new ArgumentNullException(nameof(baseUnitOfWork));
            _clientRepository = clientRepository ?? throw new ArgumentNullException(nameof(clientRepository));
        }

        /// <inheritdoc cref="IClientService.CreateAsync(Client, bool)"/>
        public async Task<Client> CreateAsync(Client dataModel, bool commit = true)
        {
            dataModel = await _clientRepository.Value.AddAsync(dataModel);

            if (commit && dataModel.Id != Guid.Empty)
                await _baseUnitOfWork.Value.CommitAsync();

            return dataModel;
        }

        /// <inheritdoc cref="IClientService.GetAsync(Guid)"/>
        public async Task<Client> GetAsync(Guid id)
        {
            return await _clientRepository.Value.FindAsync(id);
        }

        /// <inheritdoc cref="IClientService.ListAsync(string, int?, DateTime?)"/>
        public async Task<List<Client>> ListAsync(string name, int? status, DateTime? createdStart)
        {
            List<Expression<Func<Client, bool>>> predicate = [];

            if (!string.IsNullOrWhiteSpace(name))
                predicate.Add(x => x.Name.ToLower().Contains(name.ToLower()));

            if (createdStart.HasValue)
                predicate.Add(x => x.Created.Date >= createdStart.Value.Date);

            if (status.HasValue)
                predicate.Add(x => x.Status.Equals(status));
            else
                predicate.Add(x => x.Status.Equals((int)BaseStatus.EnumStatus.Active));

            List<Client> result = await _clientRepository.Value.ListAsync(predicate);

            if (result?.Count > 0)
                result = [.. result.OrderBy(x => x.Status).ThenByDescending(x => x.Created).ThenBy(x => x.Name)];

            return result;
        }

        /// <inheritdoc cref="IClientService.UpdateAsync(Client, bool)"/>
        public async Task<Client> UpdateAsync(Client dataModel, bool commit)
        {
            Client existingModel = await CheckIfExists(dataModel.Id);

            existingModel.Name = dataModel.Name;
            existingModel.Status = dataModel.Status;
            existingModel.Modified = dataModel.Modified;

            existingModel = _clientRepository.Value.Update(existingModel);

            if (existingModel != null && commit)
                await _baseUnitOfWork.Value.CommitAsync();

            return existingModel;
        }

        /// <inheritdoc cref="IClientService.DeleteAsync(Guid, bool)"/>
        public async Task<bool> DeleteAsync(Guid id, bool commit = true)
        {
            Client existingModel = await CheckIfExists(id);

            bool result = _clientRepository.Value.Delete(existingModel);

            if (result && commit)
                await _baseUnitOfWork.Value.CommitAsync();

            return result;
        }

        /// <summary>
        /// The method for checking if a given data model already exists in the database.
        /// </summary>
        /// <param name="id">The Id of the object that will be checked if exists in the database.</param>
        /// <returns>A <see cref="Client"/> object for the result of the process.</returns>
        private async Task<Client> CheckIfExists(Guid id)
        {
            Client existingModel = await _clientRepository.Value.FindAsync(id);

            if (existingModel == null)
                throw new KeyNotFoundException(string.Format(BusinessErrorMessages.ObjectIdNotFoundError, nameof(Client), id));
            return existingModel;
        }
    }
}
