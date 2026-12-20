using SC.SocialObserver.AuthManager.Application.Interface.AppService.Admin;
using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.AuthManager.Application.Model.Admin.View;
using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Interface.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Application.AppService.Admin
{
    /// <inheritdoc cref="IClientAppService"/>
    public class ClientAppService : IClientAppService
    {
        private readonly Lazy<IClientService> _clientService;

        /// <summary>
        /// The <see cref="ClientAppService"/>'s constructor.
        /// </summary>
        /// <param name="clientService">The interface surface of the <see cref="IClientService"/> registered service for distributed access across other services/classes.</param>
        public ClientAppService(Lazy<IClientService> clientService)
        {
            _clientService = clientService ?? throw new ArgumentNullException(nameof(clientService));
        }

        /// <inheritdoc cref="IClientAppService.CreateAsync(CreateClientRequestModel)"/>
        public async Task<ClientViewModel> CreateAsync(CreateClientRequestModel requestModel)
        {
            try
            {
                Client dataModel = new(requestModel.Name);

                dataModel = await _clientService.Value.CreateAsync(dataModel);

                return dataModel != null ? new ClientViewModel(dataModel) : null;
            }
            finally
            {
                _clientService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IClientAppService.GetAsync(Guid)"/>
        public async Task<ClientViewModel> GetAsync(Guid id)
        {
            try
            {
                Client dataModel = await _clientService.Value.GetAsync(id);

                return dataModel != null ? new ClientViewModel(dataModel) : null;
            }
            finally
            {
                _clientService.Value.Dispose();
            }
            throw new NotImplementedException();
        }

        /// <inheritdoc cref="IClientAppService.ListAsync(string, int?, DateTime?)"/>
        public async Task<List<ClientViewModel>> ListAsync(string name, int? status, DateTime? createdStart)
        {
            try
            {
                List<Client> dataModel = await _clientService.Value.ListAsync(name, status, createdStart);

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new ClientViewModel(x))] : null;
            }
            finally
            {
                _clientService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IClientAppService.UpdateAsync(UpdateClientRequestModel)"/>
        public async Task<ClientViewModel> UpdateAsync(UpdateClientRequestModel requestModel)
        {
            try
            {
                Client dataModel = new(requestModel.Id, requestModel.Name, requestModel.Status);

                dataModel = await _clientService.Value.UpdateAsync(dataModel);

                return dataModel != null ? new ClientViewModel(dataModel) : null;
            }
            finally
            {
                _clientService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IClientAppService.DeleteAsync(Guid)"/>
        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                return await _clientService.Value.DeleteAsync(id);
            }
            finally
            {
                _clientService.Value.Dispose();
            }
            throw new NotImplementedException();
        }
    }
}
