using System;
using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Domain.Interface.Service
{
    /// <summary>
    /// The class for dealing with the business rules related to the Runner processes.
    /// </summary>
    public interface IRunnerService
    {
        /// <summary>
        /// The method for commanding the execution of the SC.SocialObserver Processes.
        /// </summary>
        /// <param name="dateTime">The date for the execution of the processes.</param>
        /// <returns>A <see cref="Task{Result}"/> for the result of the process.</returns>
        Task RunSCSocialObserverInstagramProcesses(DateTime dateTime);
        /// <summary>
        /// The call for the implementation of the IDisposable interface - disposing of the context.
        /// </summary>
        void Dispose();
    }
}
