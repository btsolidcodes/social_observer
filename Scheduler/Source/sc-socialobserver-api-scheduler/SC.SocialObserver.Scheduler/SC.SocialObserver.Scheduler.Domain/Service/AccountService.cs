using SC.SocialObserver.BaseLibraries.Domain.Interface;
using SC.SocialObserver.Scheduler.Domain.Interface.ExternalService;
using SC.SocialObserver.Scheduler.Domain.Interface.Service;
using SC.SocialObserver.Scheduler.Domain.Utils;
using System;
using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Domain.Service
{
    /// <inheritdoc cref="IAccountService"/>
    public class AccountService : CommonService, IAccountService
    {
        private readonly Lazy<ISCSocialObserverAuthManagerExternalService> _iRBAuthManagerExternalService;

        /// <summary>
        /// The <see cref="AccountService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="iRBAuthManagerExternalService">The interface surface of the <see cref="ISCSocialObserverAuthManagerExternalService"/> registered service for distributed access across other services/classes.</param>
        public AccountService(Lazy<IBaseUnitOfWork> baseUnitOfWork, Lazy<ISCSocialObserverAuthManagerExternalService> iRBAuthManagerExternalService) : base(baseUnitOfWork)
        {
            _iRBAuthManagerExternalService = iRBAuthManagerExternalService ?? throw new ArgumentNullException(nameof(iRBAuthManagerExternalService));
        }

        /// <inheritdoc cref="IAccountService.PerformLoginAsync(string, string)"/>
        public async Task<bool> PerformLoginAsync(string userName, string password)
        {
            Tuple<string, DateTime> loginResult = await _iRBAuthManagerExternalService.Value.LoginAsync(userName, password);

            return loginResult != null;
        }
    }
}
