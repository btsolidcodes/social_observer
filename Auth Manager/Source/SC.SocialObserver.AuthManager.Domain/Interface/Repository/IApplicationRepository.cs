using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Interface.Context;
using SC.SocialObserver.BaseLibraries.Domain.Interface;

namespace SC.SocialObserver.AuthManager.Domain.Interface.Repository
{
    /// <summary>
    /// The database access implementation class for objects of type <see cref="Application"/>.
    /// </summary>
    public interface IApplicationRepository : IBaseRepository<Application, ISCSocialObserverAuthManagerContext>
    {
    }
}
