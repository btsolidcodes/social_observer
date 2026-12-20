using Microsoft.AspNetCore.Mvc;
using SC.SocialObserver.BaseLibraries.Service.Utils;

namespace SC.SocialObserver.AuthManager.Service.Utils
{
    /// <summary>
    /// The application's class for extending and customizing the <see cref="ControllerBase"/>.
    /// </summary>
    public class CustomControllerBase : BaseCustomControllerBase
    {
        internal const string SupportPolicy = "SC.SocialObserver Support";
        internal const string AdminPolicy = "SC.SocialObserver Admin";
        internal const string ClientPolicy = "SC.SocialObserver Client";
        internal const string UserPolicy = "SC.SocialObserver User";
    }
}
