using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Service.Utils;
using System;

namespace SC.SocialObserver.BaseLibraries.Service.Filter
{
    /// <summary>
    /// The filtering class that handles any global exceptions for the client side.
    /// </summary>
    public class BaseExceptionTraceFilter : ExceptionFilterAttribute
    {
        /// <summary>
        /// The override method to handle any exception that occurs in the application.
        /// </summary>
        /// <param name="exceptionContext">The context of the current triggered exception.</param>
        public override void OnException(ExceptionContext exceptionContext)
        {
            //Making sure the base method is completed before executing the overriding one.
            base.OnException(exceptionContext);

            //Retrieving the exception and its details.
            Exception exception = exceptionContext.Exception;

            //Filtering the results for the type of exception.
            switch (exception.GetType().Name)
            {
                //UnauthorizedAccessException.
                case ExceptionsTypesNames.UnauthorizedAccessException:
                    exceptionContext.Result = new UnauthorizedObjectResult(new BaseErrorResponse(401, BaseExceptionMessages.HTTP_401));
                    break;
                //HttpRequestException.
                case ExceptionsTypesNames.HttpRequestException:
                    exceptionContext.Result = new ConflictObjectResult(new BaseErrorResponse(409, BaseExceptionMessages.HTTP_409));
                    break;
                //ApplicationException.
                case ExceptionsTypesNames.ApplicationException:
                    exceptionContext.Result = new ConflictObjectResult(new BaseErrorResponse(409, exceptionContext.Exception.Message));
                    break;
                //DbUpdateException.
                case ExceptionsTypesNames.DbUpdateException:
                    if (exceptionContext.Exception.HelpLink != null && exceptionContext.Exception.HelpLink.Contains(ExceptionsTypesNames.DbUpdateExceptionIndexDuplicateViolation))
                        exceptionContext.Result = new UnprocessableEntityObjectResult(new BaseErrorResponse(422, BaseExceptionMessages.HTTP_409_DuplicateIndexViolation));
                    else
                        exceptionContext.Result = new ConflictObjectResult(new BaseErrorResponse(409, BaseExceptionMessages.HTTP_409_DatabaseUpdate));
                    break;
                //ArgumentException.
                case ExceptionsTypesNames.ArgumentException:
                    exceptionContext.Result = new UnprocessableEntityObjectResult(new BaseErrorResponse(422, exception.Message));
                    break;
                //}.
                case ExceptionsTypesNames.KeyNotFoundException:
                    exceptionContext.Result = new NotFoundObjectResult(new BaseErrorResponse(404, exception.Message));
                    break;
                //Not-Mapped Exception.
                default:
                    ObjectResult result = new(new BaseErrorResponse(exception, 500)) { StatusCode = 500 };
                    exceptionContext.Result = result;
                    break;
            }
        }
    }

    /// <summary>
    /// The internal static class that holds the names of the types of exceptions.
    /// </summary>
    internal static class ExceptionsTypesNames
    {
        internal const string UnauthorizedAccessException = "UnauthorizedAccessException";
        internal const string HttpRequestException = "HttpRequestException";
        internal const string ArgumentException = "ArgumentException";
        internal const string DbUpdateException = "DbUpdateException";
        internal const string DbUpdateExceptionIndexDuplicateViolation = "Cannot insert duplicate key row in object";
        internal const string KeyNotFoundException = "KeyNotFoundException";
        internal const string ApplicationException = "ApplicationException";
    }
}
