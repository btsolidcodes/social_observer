using SC.SocialObserver.BaseLibraries.Domain.Interface;
using SC.SocialObserver.Dashboard.Domain.Entity;
using SC.SocialObserver.Dashboard.Domain.Interface.Context;

namespace SC.SocialObserver.Dashboard.Domain.Interface.Repository
{
    /// <summary>
    /// The database access implementation class for objects of type <see cref="InstagramProcessedData"/>.
    /// </summary>
    public interface IInstagramProcessedDataRepository : IBaseRepository<InstagramProcessedData, ISCSocialObserverDashboardContext>
    {
    }
}
