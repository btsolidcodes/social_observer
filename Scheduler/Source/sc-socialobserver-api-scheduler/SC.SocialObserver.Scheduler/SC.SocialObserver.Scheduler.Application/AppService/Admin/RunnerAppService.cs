using SC.SocialObserver.Scheduler.Application.Interface.AppService.Admin;
using SC.SocialObserver.Scheduler.Domain.Interface.Service;
using System;
using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Application.AppService.Admin
{
    /// <inheritdoc cref="IRunnerAppService"/>
    public class RunnerAppService : IRunnerAppService
    {
        private readonly Lazy<IRunnerService> _runnerService;

        /// <summary>
        /// The <see cref="RunnerAppService"/>'s constructor.
        /// </summary>
        /// <param name="runnerService">The interface surface of the <see cref="IRunnerService"/> registered service for distributed access across other services/classes.</param>
        public RunnerAppService(Lazy<IRunnerService> runnerService)
        {
            _runnerService = runnerService ?? throw new ArgumentNullException(nameof(runnerService));
        }

        /// <inheritdoc cref="IRunnerAppService.RunSCSocialObserverInstagramProcesses(DateTime)"/>
        public async Task RunSCSocialObserverInstagramProcesses(DateTime dateTime)
        {
            await _runnerService.Value.RunSCSocialObserverInstagramProcesses(dateTime);
        }
    }
}
