using SC.SocialObserver.Scheduler.Application.Interface.AppService.Admin;
using SC.SocialObserver.Scheduler.Domain.Interface.Service;
using System;
using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Application.AppService.Admin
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

        /// <inheritdoc cref="IAccountAppService.PerformLoginAsync(string, string)"/>
        public async Task<bool> PerformLoginAsync(string userName, string password)
        {
            try
            {
                return await _accountService.Value.PerformLoginAsync(userName, password);
            }
            finally
            {
                _accountService.Value.Dispose();
            }
        }
    }
}
