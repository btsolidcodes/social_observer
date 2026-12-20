using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using System;
using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Service.Utils
{
    /// <summary>
    /// The base class for extending and customizing the <see cref="ControllerBase"/>.
    /// </summary>
    public class BaseCustomControllerBase : ControllerBase
    {
        /// <summary>
        /// The list that supports the error messages of the fluent validations' processes.
        /// </summary>
        public List<ValidationFailure> ValidationErrors;

        /// <summary>
        /// The method for retrieving the user-requested route.
        /// </summary>
        /// <returns>A <see cref="string"/> containing the request route.</returns>
        [ApiExplorerSettings(IgnoreApi = true)]
        public string RequestRoute()
        {
            string scheme = HttpContext.Request.Scheme;
            string host = HttpContext.Request.Host.Value;
            string path = HttpContext.Request.Path;

            return $"{scheme}://{host}{path}";
        }

        /// <summary>
        /// The method for setting the route that will be forwarded for a user.
        /// </summary>
        /// <param name="path">The path parameter for the assemble of the route.</param>
        /// <returns>A <see cref="string"/> containing the forward route.</returns>
        [ApiExplorerSettings(IgnoreApi = true)]
        public string RedirectionalRoute(string path)
        {
            string scheme = HttpContext.Request.Scheme;
            string host = HttpContext.Request.Host.Value;

            return $"{scheme}://{host}{path}";
        }

        /// <summary>
        /// The method for checking if a given Guid is empty.
        /// </summary>
        /// <param name="propertyName">The name of the property for the Guid.</param>
        /// <param name="guid">The value of the Guid to be checked.</param>
        /// <exception cref="ArgumentException">The exception that is thrown if the Guid is empty.</exception>
        [ApiExplorerSettings(IgnoreApi = true)]
        public static void CheckEmptyGuid(string propertyName, Guid guid)
        {
            if (guid == Guid.Empty)
                throw new(string.Format(BaseExceptionMessages.HTTP_422_BindingNullEmpty, guid.ToString(), propertyName));
        }

        /// <summary>
        /// The method for checking if a given String is empty.
        /// </summary>
        /// <param name="propertyName">The name of the property for the String.</param>
        /// <param name="value">The value of the String to be checked.</param>
        /// <exception cref="ArgumentException">The exception that is thrown if the String is empty.</exception>
        [ApiExplorerSettings(IgnoreApi = true)]
        public static void CheckEmptyString(string propertyName, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new(string.Format(BaseExceptionMessages.HTTP_422_BindingNullEmpty, "empty/null", propertyName));
        }
    }
}
