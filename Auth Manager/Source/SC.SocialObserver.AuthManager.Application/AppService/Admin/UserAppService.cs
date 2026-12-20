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
    /// <inheritdoc cref="IUserAppService"/>
    public class UserAppService : IUserAppService
    {
        private readonly Lazy<IUserService> _userService;

        /// <summary>
        /// The <see cref="UserAppService"/>'s constructor.
        /// </summary>
        /// <param name="userService">The interface surface of the <see cref="IUserService"/> registered service for distributed access across other services/classes.</param>
        public UserAppService(Lazy<IUserService> userService)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        /// <inheritdoc cref="IUserAppService.CreateAsync(CreateUserRequestModel)"/>
        public async Task<UserViewModel> CreateAsync(CreateUserRequestModel requestModel)
        {
            try
            {
                Domain.Entity.User dataModel = new(requestModel.Email, requestModel.DisplayName, requestModel.PhoneNumber, requestModel.ApplicationId);

                dataModel = await _userService.Value.CreateAsync(dataModel, requestModel.Role);

                return dataModel != null ? new UserViewModel(dataModel) : null;
            }
            finally
            {
                _userService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IUserAppService.GetAsync(Guid)"/>
        public async Task<UserViewModel> GetAsync(Guid id)
        {
            try
            {
                Domain.Entity.User dataModel = await _userService.Value.GetAsync(id);

                return dataModel != null ? new UserViewModel(dataModel) : null;
            }
            finally
            {
                _userService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IUserAppService.ListAsync(Guid?, Guid?, string, int?, DateTime?)"/>
        public async Task<List<UserViewModel>> ListAsync(Guid? applicationId, Guid? clientId, string email, int? status, DateTime? createdStart)
        {
            try
            {
                List<Domain.Entity.User> dataModel = await _userService.Value.ListAsync(applicationId, clientId, email, status, createdStart);

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new UserViewModel(x))] : null;
            }
            finally
            {
                _userService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IUserAppService.UpdateAsync(UpdateUserRequestModel)"/>
        public async Task<UserViewModel> UpdateAsync(UpdateUserRequestModel requestModel)
        {
            try
            {
                Domain.Entity.User dataModel = new(requestModel.Id, requestModel.DisplayName, requestModel.Status);

                dataModel = await _userService.Value.UpdateAsync(dataModel);

                return dataModel != null ? new UserViewModel(dataModel) : null;
            }
            finally
            {
                _userService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IUserAppService.DeleteAsync(Guid)"/>
        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                return await _userService.Value.DeleteAsync(id);
            }
            finally
            {
                _userService.Value.Dispose();
            }
        }
    }
}
