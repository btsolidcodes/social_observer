using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Primitives;
using Namotion.Reflection;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Application.Utils;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace SC.SocialObserver.BaseLibraries.Service.Utils
{
    /// <summary>
    /// The class of representation and description of application errors to users.
    /// </summary>
    public class BaseErrorResponse
    {
        /// <summary>
        /// The <see cref="BaseErrorResponse"/>'s constructor for validation failure error messages.
        /// </summary>
        /// <param name="validationFailures">The list of validation failure error messages.</param>
        public BaseErrorResponse(List<ValidationFailure> validationFailures)
        {
            //This sets the error response HTTP status code.
            Code = 422;

            //This builds the detailed error messages.
            ErrorMessages = [.. validationFailures.Select(x => x.ErrorMessage)];
        }

        /// <summary>
        /// The <see cref="BaseErrorResponse"/>'s constructor for simple error messages and HTTP status codes.
        /// </summary>
        /// <param name="code">The error's HTTP status code.</param>
        /// <param name="errorMessage">The error message.</param>
        public BaseErrorResponse(int? code = null, string errorMessage = "")
        {
            //This sets the error response HTTP status code.
            Code = code;

            //This checks if the string contains any ' | ' character dividing the possible multiple error messages.
            if (errorMessage.Contains('|'))
                ErrorMessages = [.. errorMessage.Split('|').Where(x => x.ToString() != "").Reverse()];
            else
                ErrorMessages = [errorMessage];
        }

        /// <summary>
        /// The <see cref="BaseErrorResponse"/>'s constructor for exceptions.
        /// </summary>
        /// <param name="exception">The exception to be analyzed and extracted of the error information.</param>
        /// <param name="code">The error's HTTP status code.</param>
        public BaseErrorResponse(Exception exception, int? code = null)
        {
            //This creates a StringBuilder to receive the information's parts.
            StringBuilder sbErrorMessages = new();
            string errorMessages;

            //This checks if the current environment is the Development Environment. If it is, set the detailed error response.
            if (BaseEnvironmentInformation.CurrentEnvironmentName() == BaseEnvironmentInformation.Local
                || BaseEnvironmentInformation.CurrentEnvironmentName() == BaseEnvironmentInformation.LocalDevelopment
                || BaseEnvironmentInformation.CurrentEnvironmentName() == BaseEnvironmentInformation.DevelopmentEnvironment)
            {
                //This creates the object that will receive the stack trace declaring type.
                Type declaringType = exception?.TargetSite?.DeclaringType ?? null;

                //This checks the values of the declaring type layers type until it can get the last one.
                while (declaringType.DeclaringType != null)
                    declaringType = declaringType.DeclaringType;

                //This sets the class name where the error took place into a local variable.
                string className = declaringType.Name;

                //This sets the method name where the error took place into a local variable.
                string methodName;
                bool hasMethodName = false;
                if (exception.HasProperty("MethodName"))
                {
                    methodName = exception.TryGetPropertyValue("MethodName", "");
                    hasMethodName = true;
                }
                else
                {
                    methodName = exception?.TargetSite?.DeclaringType?.Name ?? "";
                    methodName = BaseFormatTools.RetrieveTextBetweenChars(methodName, '<', '>');
                }

                //This block extracts, if it is possible, the code line where the error took place into a local variable.
                string[] arrStackTrace = exception.StackTrace.Split("   at");
                int line = -1;
                if (arrStackTrace[1].Contains("line "))
                    line = Convert.ToInt16(arrStackTrace[1].Split("line ")[1]);

                //This checks if the line for the error message is defined. It if is, then this sets it to the error message.
                _ = line != -1 ? sbErrorMessages.Append(string.Format(BaseExceptionMessages.ExceptionErrorMessageLine, line)) : sbErrorMessages.Append(BaseExceptionMessages.ExceptionErrorMessageLineUndefined);

                //This sets the error message's method name.
                sbErrorMessages.Append(string.Format(BaseExceptionMessages.ExceptionErrorMessageMethod, methodName));

                //This sets the error messages' class name.
                sbErrorMessages.Append(string.Format(BaseExceptionMessages.ExceptionErrorMessageClass, className));

                if (hasMethodName)
                    sbErrorMessages.Append($"|{exception.InnerException.Message}");
                else
                    sbErrorMessages.Append($"|{exception.Message}");
            }
            else
                //This adds the exception default error message to the StringBuilder, closing the definition of the customized error messages.
                sbErrorMessages.Append($"{exception.Message}");

            errorMessages = sbErrorMessages.ToString();
            if (errorMessages.Contains('|'))
                ErrorMessages = errorMessages.Split('|').Where(x => x.ToString() != "").Reverse().ToList();
            else
                ErrorMessages = [errorMessages];

            //This sets the code for the error message HTTP Status Code.
            Code = code ?? 500;
        }

        /// <summary>
        /// The <see cref="BaseErrorResponse"/>'s constructor for binding errors.
        /// </summary>
        /// <param name="context">The <see cref="ActionContext"/> object that contains the binding exception information.</param>
        public BaseErrorResponse(ActionContext context)
        {
            //Retrieving the model state.
            ModelStateDictionary modelState = context.ModelState;

            CultureInfo culture = new("pt-BR");

            if (context.HttpContext.Request.Headers.TryGetValue("Culture", out StringValues sbCulture))
                culture = new(sbCulture);

            CultureInfo.CurrentCulture = culture;
            BaseExceptionMessages.Culture = CultureInfo.CurrentCulture;

            var test = BaseExceptionMessages.Culture;

            //This creates a StringBuilder to receive the information's parts.
            StringBuilder sbErrorMessages = new();
            string errorMessages;

            //This sets the model state dictionary error messages into a local string list.
            List<string> errors = modelState.Select(x => x.Value).ToList().SelectMany(y => y.Errors).ToList().Select(z => z.ErrorMessage).ToList();
            List<KeyValuePair<string, ModelStateEntry>> errorPairsEntries = modelState.Select(x => x).Where(y => y.Value.ValidationState == ModelValidationState.Invalid).ToList();

            //This sweeps the errors list and adds the parts of information to the StringBuilder.
            foreach (var entry in errorPairsEntries)
            {
                //Creating the error string builder.
                StringBuilder keyName = new();

                //Sweeping through the name of the property for formatting (Pascal Case).
                for (int i = 0; i < entry.Key.Length; i++)
                {
                    //First letter must be upper.
                    if (i == 0)
                    {
                        keyName.Append(entry.Key[i].ToString().ToUpper());
                        continue;
                    }

                    //Appending the space.
                    if (char.IsUpper(entry.Key[i]))
                        keyName.Append(' ');
                    keyName.Append($"{entry.Key[i]}");
                }

                //Extracting the automated error message content.
                string errorMessage = entry.Value.Errors[0].ErrorMessage;

                //This block checks/extracts the user provided content of the error messages.
                if (errorMessage.Contains('"'))
                    errorMessage = BaseFormatTools.RetrieveTextBetweenChars(errorMessage, '"', '"');
                else if (errorMessage.Contains('{'))
                    errorMessage = BaseFormatTools.RetrieveTextBetweenChars(errorMessage, '{', '}');

                if (errorMessage.Contains('\''))
                    errorMessage = BaseFormatTools.RetrieveTextBetweenChars(errorMessage, '\'', '\'');
                else
                    errorMessage = entry.Value.RawValue?.ToString() ?? "";

                //Formatting the error message.
                if (string.IsNullOrEmpty(errorMessage))
                    sbErrorMessages.Append(string.Format(BaseExceptionMessages.HTTP_422_BindingNullEmpty_Unknown, keyName));
                else
                    sbErrorMessages.Append(string.Format(BaseExceptionMessages.HTTP_422_BindingNullEmpty, errorMessage, keyName));
            }

            errorMessages = sbErrorMessages.ToString();
            if (errorMessages.Contains('|'))
                ErrorMessages = errorMessages.Split('|').Where(x => x.ToString() != "").Reverse().ToList();
            else
                ErrorMessages = [errorMessages];

            //This sets the code for the error message HTTP Status Code.
            Code = 422;
        }

        /// <summary>
        /// The HTTP Status code for the error response.
        /// </summary>
        public int? Code { get; set; }
        /// <summary>
        /// The date and time when the error was triggered.
        /// </summary>
        public static string Date
        {
            get
            {
                //This sets the error response date.
                DateTime startDate = new(1970, 1, 1);
                DateTime endDate = DateTime.UtcNow;
                TimeSpan resultingDate = endDate - startDate;
                return $"[{(long)resultingDate.TotalSeconds} - GMT] - [{DateTime.Now.ToLocalTime():dd/MMM/yyyy HH:mm:sszzz} - Local]";
            }
        }
        /// <summary>
        /// The list of detailed error messages.
        /// </summary>
        public List<string> ErrorMessages { get; set; }
    }
}
