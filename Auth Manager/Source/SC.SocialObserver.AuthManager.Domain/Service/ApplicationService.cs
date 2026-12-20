using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Interface.Repository;
using SC.SocialObserver.AuthManager.Domain.Interface.Service;
using SC.SocialObserver.AuthManager.Domain.Properties;
using SC.SocialObserver.AuthManager.Domain.Utils;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Domain.Service
{
    /// <inheritdoc cref="IApplicationService"/>
    public class ApplicationService : CommonService, IApplicationService
    {
        private readonly Lazy<IApplicationRepository> _applicationRepository;
        private readonly Lazy<IBaseUnitOfWork> _baseUnitOfWork;
        private readonly Lazy<IClientRepository> _clientRepository;

        /// <summary>
        /// The <see cref="ApplicationService"/>'s constructor.
        /// </summary>
        /// <param name="applicationRepository">The interface surface of the <see cref="IApplicationRepository"/> registered service for distributed access across other services/classes.</param>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="clientRepository">The interface surface of the <see cref="IClientRepository"/> registered service for distributed access across other services/classes.</param>
        public ApplicationService(Lazy<IApplicationRepository> applicationRepository, Lazy<IBaseUnitOfWork> baseUnitOfWork, Lazy<IClientRepository> clientRepository) : base(baseUnitOfWork)
        {
            _applicationRepository = applicationRepository ?? throw new ArgumentNullException(nameof(applicationRepository));
            _baseUnitOfWork = baseUnitOfWork ?? throw new ArgumentNullException(nameof(baseUnitOfWork));
            _clientRepository = clientRepository ?? throw new ArgumentNullException(nameof(clientRepository));
        }

        /// <inheritdoc cref="IApplicationService.CreateAsync(Application, bool)"/>
        public async Task<Application> CreateAsync(Application dataModel, bool commit = true)
        {
            Client existingClient = await CheckIfClientExists(dataModel.ClientId);

            dataModel.ClientId = Guid.Empty;
            dataModel.Client = existingClient;

            dataModel = await _applicationRepository.Value.AddAsync(dataModel);

            if (dataModel != null && commit)
                await _baseUnitOfWork.Value.CommitAsync();

            return dataModel;
        }

        /// <inheritdoc cref="IApplicationService.GetAsync(Guid)"/>
        public async Task<Application> GetAsync(Guid id)
        {
            return await _applicationRepository.Value.FindAsync(id);
        }

        /// <inheritdoc cref="IApplicationService.ListAsync(Guid?, string, int?, DateTime?)"/>
        public async Task<List<Application>> ListAsync(Guid? clientId, string name, int? status, DateTime? createdStart)
        {
            List<Expression<Func<Application, bool>>> predicate = [];

            if (clientId.HasValue)
                predicate.Add(x => x.ClientId == clientId.Value);

            if (!string.IsNullOrWhiteSpace(name))
                predicate.Add(x => x.Name.ToLower().Contains(name.ToLower()));

            if (status.HasValue)
                predicate.Add(x => x.Status == status.Value);
            else
                predicate.Add(x => x.Status == (int)BaseStatus.EnumStatus.Active);

            if (createdStart.HasValue)
                predicate.Add(x => x.Created.Date >= createdStart.Value.Date);

            List<Application> result = await _applicationRepository.Value.ListAsync(predicate, [nameof(Application.Client)]);

            if (result?.Count > 0)
                result = [.. result.OrderBy(x => x.ClientId).ThenBy(x => x.Status).ThenByDescending(x => x.Created).ThenBy(x => x.Name)];

            return result;
        }

        /// <inheritdoc cref="IApplicationService.UpdateAsync(Application, bool)"/>
        public async Task<Application> UpdateAsync(Application dataModel, bool commit = true)
        {
            Application existingModel = await CheckIfExists(dataModel.Id);

            existingModel.Name = dataModel.Name;
            existingModel.Status = dataModel.Status;
            existingModel.Modified = dataModel.Modified;

            existingModel = _applicationRepository.Value.Update(existingModel);

            if (existingModel != null && commit)
                await _baseUnitOfWork.Value.CommitAsync();

            return existingModel;
        }

        /// <inheritdoc cref="IApplicationService.DeleteAsync(Guid, bool)"/>
        public async Task<bool> DeleteAsync(Guid id, bool commit = true)
        {
            Application existingModel = await CheckIfExists(id);

            bool result = _applicationRepository.Value.Delete(existingModel);

            if (result && commit)
                await _baseUnitOfWork.Value.CommitAsync();

            return result;
        }

        /// <summary>
        /// The method for checking if a given data model already exists in the database.
        /// </summary>
        /// <param name="clientId">The Id of the object that will be checked if exists in the database.</param>
        /// <returns>A <see cref="Client"/> object for the result of the process.</returns>
        private async Task<Client> CheckIfClientExists(Guid clientId)
        {
            Client existingClient = await _clientRepository.Value.FindAsync(clientId);

            if (existingClient == null)
                throw new KeyNotFoundException(string.Format(BusinessErrorMessages.ObjectIdNotFoundError, nameof(Client), clientId));

            return existingClient;
        }

        /// <summary>
        /// The method for checking if a given data model already exists in the database.
        /// </summary>
        /// <param name="applicationId">The Id of the object that will be checked if exists in the database.</param>
        /// <returns>A <see cref="Application"/> object for the result of the process.</returns>
        private async Task<Application> CheckIfExists(Guid applicationId)
        {
            Application existingModel = await _applicationRepository.Value.FindAsync(applicationId);

            if (existingModel == null)
                throw new KeyNotFoundException(string.Format(BusinessErrorMessages.ObjectIdNotFoundError, nameof(Application), applicationId));

            return existingModel;
        }
    }
}
