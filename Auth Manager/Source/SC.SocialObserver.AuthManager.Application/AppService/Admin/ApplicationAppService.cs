using SC.SocialObserver.AuthManager.Application.Interface.AppService.Admin;
using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.AuthManager.Application.Model.Admin.View;
using SC.SocialObserver.AuthManager.Domain.Interface.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Application.AppService.Admin
{
    /// <inheritdoc cref="IApplicationAppService"/>
    public class ApplicationAppService : IApplicationAppService
    {
        private readonly Lazy<IApplicationService> _applicationService;

        /// <summary>
        /// The <see cref="ApplicationAppService"/>'s constructor.
        /// </summary>
        /// <param name="applicationService">The interface surface of the <see cref="IApplicationService"/> registered service for distributed access across other services/classes.</param>
        public ApplicationAppService(Lazy<IApplicationService> applicationService)
        {
            _applicationService = applicationService ?? throw new ArgumentNullException(nameof(applicationService));
        }

        /// <inheritdoc cref="IApplicationAppService.CreateAsync(CreateApplicationRequestModel)"/>
        public async Task<ApplicationViewModel> CreateAsync(CreateApplicationRequestModel requestModel)
        {
            try
            {
                Domain.Entity.Application dataModel = new(requestModel.Name, requestModel.ClientId);

                dataModel = await _applicationService.Value.CreateAsync(dataModel);

                return dataModel != null ? new ApplicationViewModel(dataModel) : null;
            }
            finally
            {
                _applicationService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IApplicationAppService.GetAsync(Guid)"/>
        public async Task<ApplicationViewModel> GetAsync(Guid id)
        {
            try
            {
                Domain.Entity.Application dataModel = await _applicationService.Value.GetAsync(id);

                return dataModel != null ? new ApplicationViewModel(dataModel) : null;
            }
            finally
            {
                _applicationService.Value.Dispose();
            }
            throw new NotImplementedException();
        }

        /// <inheritdoc cref="IApplicationAppService.ListAsync(Guid?, string, int?, DateTime?)"/>
        public async Task<List<ApplicationViewModel>> ListAsync(Guid? clientId, string name, int? status, DateTime? createdStart)
        {
            try
            {
                List<Domain.Entity.Application> dataModel = await _applicationService.Value.ListAsync(clientId, name, status, createdStart);

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new ApplicationViewModel(x))] : null;
            }
            finally
            {
                _applicationService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IApplicationAppService.UpdateAsync(UpdateApplicationRequestModel)"/>
        public async Task<ApplicationViewModel> UpdateAsync(UpdateApplicationRequestModel requestModel)
        {
            try
            {
                Domain.Entity.Application dataModel = new(requestModel.Id, requestModel.Name, requestModel.Status);

                dataModel = await _applicationService.Value.UpdateAsync(dataModel, true);

                return dataModel != null ? new ApplicationViewModel(dataModel) : null;
            }
            finally
            {
                _applicationService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IApplicationAppService.DeleteAsync(Guid)"/>
        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                return await _applicationService.Value.DeleteAsync(id);
            }
            finally
            {
                _applicationService.Value.Dispose();
            }
        }
    }
}
