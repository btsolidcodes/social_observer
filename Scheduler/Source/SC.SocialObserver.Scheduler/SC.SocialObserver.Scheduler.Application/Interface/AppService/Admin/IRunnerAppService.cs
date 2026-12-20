using System;
using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Application.Interface.AppService.Admin
{
    /// <summary>
    /// The class that gathers the methods for applying transformations' rules to objects related to the Runner' processes.
    /// </summary>
    public interface IRunnerAppService
    {
        /// <summary>
        /// The method for commanding the execution of the SC.SocialObserver Processes.
        /// </summary>
        /// <param name="dateTime">The date and time for the execution of the processes.</param>
        /// <returns>A <see cref="Task{Result}"/> for the result of the process.</returns>
        Task RunSCSocialObserverInstagramProcesses(DateTime dateTime);
    }
}
