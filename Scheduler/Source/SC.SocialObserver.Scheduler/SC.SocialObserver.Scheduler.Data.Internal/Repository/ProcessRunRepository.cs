using SC.SocialObserver.BaseLibraries.Data.Internal.Repository;
using SC.SocialObserver.Scheduler.Data.Internal.Context;
using SC.SocialObserver.Scheduler.Domain.Entity;
using SC.SocialObserver.Scheduler.Domain.Interface.Repository;
using System;

namespace SC.SocialObserver.Scheduler.Data.Internal.Repository
{
    /// <inheritdoc cref="IProcessRunRepository"/>
    public class ProcessRunRepository : BaseRepository<ProcessRun, SCSocialObserverSchedulerContext>, IProcessRunRepository
    {
        /// <summary>
        /// The <see cref="ProcessRunRepository"/>'s constructor.
        /// </summary>
        /// <param name="context">The context class for which this instance is being type-set.</param>
        public ProcessRunRepository(Lazy<SCSocialObserverSchedulerContext> context) : base(context)
        {
        }
    }
}
