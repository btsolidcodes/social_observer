using SC.SocialObserver.AuthManager.Application.Interface.AppService.User;
using SC.SocialObserver.AuthManager.Application.Model.User.Request;
using SC.SocialObserver.AuthManager.Application.Model.User.View;
using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Interface.Service;
using System;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Application.AppService.User
{
    /// <inheritdoc cref="IAccountAppService"/>
    public class AccountAppService : IAccountAppService
    {
        private readonly Lazy<IAccountService> _accountService;

        /// <summary>
        /// The <see cref="AccountAppService"/>'s constructor.
        /// </summary>
        /// <param name="accountService">The interface surface of the <see cref="IAccountService"/> registered service for distributed access across other services/classes.</param>
        public AccountAppService(Lazy<IAccountService> accountService)
        {
            _accountService = accountService ?? throw new ArgumentNullException(nameof(accountService));
        }

        /// <inheritdoc cref="IAccountAppService.LoginAsync(LoginRequestModel)"/>
        public async Task<LoginViewModel> LoginAsync(LoginRequestModel requestModel)
        {
            try
            {
                Login dataModel = await _accountService.Value.LoginAsync(requestModel.UserName, requestModel.Password);

                return dataModel != null ? new LoginViewModel(dataModel) : null;
            }
            finally
            {
                _accountService.Value.Dispose();
            }
        }
    }
}
