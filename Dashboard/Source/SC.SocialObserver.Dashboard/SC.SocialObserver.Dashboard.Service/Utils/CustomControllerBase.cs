using Microsoft.AspNetCore.Mvc;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Service.Utils;
using System;

namespace SC.SocialObserver.Dashboard.Service.Utils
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

        /// <summary>
        /// The method that checks if a date is a future date.
        /// </summary>
        /// <param name="property">The name of the property that will be verified.</param>
        /// <param name="date">The date to be checked.</param>
        internal static void CheckFutureDate(string property, DateTimeOffset date)
        {
            if (date > DateTime.Now)
                throw new Exception(string.Format(BaseValidationErrorMessages.InvalidFutureDate, property));
        }
    }
}
