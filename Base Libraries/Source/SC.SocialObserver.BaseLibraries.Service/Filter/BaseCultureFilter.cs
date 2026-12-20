using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using System;
using System.Globalization;
using System.Linq;

namespace SC.SocialObserver.BaseLibraries.Service.Filter
{
    /// <summary>
    /// The class for filtering the requests culture by capturing them before the controllers' actions start.
    /// </summary>
    public class BaseCultureFilter : IActionFilter
    {
        private readonly string[] _supportedCultures;

        /// <summary>
        /// The <see cref="BaseCultureFilter"/>'s constructor.
        /// </summary>
        /// <param name="supportedCultures">The current application supported cultures.</param>
        public BaseCultureFilter(string[] supportedCultures)
        {
            _supportedCultures = supportedCultures;
        }

        /// <summary>
        /// The implementation of the method executed before the start of controller actions (inherited from <see cref="IActionFilter"/>).
        /// </summary>
        /// <param name="context">The application's context where the action is "taking place".</param>
        public void OnActionExecuting(ActionExecutingContext context)
        {
            //This sets the class properties with their expected request values.
            SetResources(context.HttpContext.Request);
        }

        /// <summary>
        /// The implementation of the method executed after the controller actions (inherited from <see cref="IActionFilter"/>).
        /// </summary>
        /// <param name="context">The application's context where the action "took place".</param>
        public void OnActionExecuted(ActionExecutedContext context) { }

        /// <summary>
        /// A private method for centralizing the setting of the request properties of interest.
        /// </summary>
        /// <param name="request">The HTTP request that will be extracted of the properties of interest.</param>
        /// <exception cref="ArgumentException">If there's any required information that is missing, or wrong.</exception>
        internal void SetResources(HttpRequest request)
        {
            //This checks the received culture.
            if (request.Headers.TryGetValue("Culture", out StringValues sbCulture))
            {
                string requestCulture = sbCulture.ToString();

                if (_supportedCultures != null)
                {
                    if (_supportedCultures.Contains(requestCulture))
                    {
                        CultureInfo.CurrentCulture = new CultureInfo(requestCulture);
                        BaseExceptionMessages.Culture = CultureInfo.CurrentCulture;
                    }
                }
                else
                    BaseExceptionMessages.Culture = new CultureInfo("pt-BR");
            }
        }
    }
}
