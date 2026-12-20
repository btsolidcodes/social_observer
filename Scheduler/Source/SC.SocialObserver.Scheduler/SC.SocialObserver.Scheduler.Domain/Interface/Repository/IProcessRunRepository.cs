using SC.SocialObserver.BaseLibraries.Domain.Interface;
using SC.SocialObserver.Scheduler.Domain.Entity;
using SC.SocialObserver.Scheduler.Domain.Interface.Context;

namespace SC.SocialObserver.Scheduler.Domain.Interface.Repository
{
    /// <summary>
    /// The database access implementation class for objects of type <see cref="ProcessRun"/>.
    /// </summary>
    public interface IProcessRunRepository : IBaseRepository<ProcessRun, ISCSocialObserverSchedulerContext>
    {
    }
}
