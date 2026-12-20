using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Interface.Service;
using SC.SocialObserver.AuthManager.Domain.Utils;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Domain.Service
{
    /// <inheritdoc cref="IAccountService"/>
    public class AccountService : CommonService, IAccountService
    {
        private readonly Lazy<IIdentityService> _identityService;

        /// <summary>
        /// The <see cref="AccountService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="identityService">The interface surface of the <see cref="IIdentityService"/> registered service for distributed access across other services/classes.</param>
        public AccountService(Lazy<IBaseUnitOfWork> baseUnitOfWork, Lazy<IIdentityService> identityService) : base(baseUnitOfWork)
        {
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        }

        /// <inheritdoc cref="IAccountService.LoginAsync(string, string)"/>
        public async Task<Login> LoginAsync(string userName, string password)
        {
            return await _identityService.Value.LoginAsync(userName, password);
        }
    }
}
