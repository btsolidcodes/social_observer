using SC.SocialObserver.Analytics.Domain.Interface.Context;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using SC.SocialObserver.BaseLibraries.Domain.Interface;

namespace SC.SocialObserver.Analytics.Domain.Interface.Repository
{
    /// <summary>
    /// The database access implementation class for objects of type <see cref="InstagramIndex"/>.
    /// </summary>
    public interface IInstagramIndexRepository : IBaseRepository<InstagramIndex, ISCSocialObserverAnalyticsContext>
    {
    }
}
