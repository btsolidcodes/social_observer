using FluentValidation;
using FluentValidation.Results;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using System.Collections.Generic;
using System.Globalization;

namespace SC.SocialObserver.BaseLibraries.Application.Validator
{
    /// <summary>
    /// The base validation class for the fluent validation processes.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    public class BaseValidator<TEntity> : AbstractValidator<TEntity>, IBaseValidator<TEntity> where TEntity : class
    {
        /// <summary>
        /// The <see cref="BaseValidator{TEntity}"/>'s constructor.
        /// </summary>
        public BaseValidator()
        {
            BaseValidationErrorMessages.Culture = CultureInfo.CurrentCulture;
        }

        /// <inheritdoc cref="IBaseValidator{TEntity}.Validate(TEntity, out List{ValidationFailure})"/>
        public virtual bool Validate(TEntity instance, out List<ValidationFailure> validationFailures)
        {
            validationFailures = [.. Validate(instance).Errors];
            return validationFailures.Count == 0;
        }

        /// <inheritdoc cref="IBaseValidator{TEntity}.Validate(TEntity, out List{ValidationFailure})"/>
        public virtual bool Validate(TEntity instance, out ValidationResult validationResult)
        {
            validationResult = Validate(instance);
            return validationResult.IsValid;
        }

        /// <summary>
        /// The brazilian phone formatted phone number regex rules.
        /// </summary>
        public static string BrazilianFormattedPhoneNumberRegex = @"^([+]{1})?([5]{2})?([(]{1})([0-9]{2})([)]{1})([ ]{1})?([0-9]{4,5})([-]{1})?([0-9]{4})$";
        /// <summary>
        /// The brazilian phone unformatted phone number regex rules.
        /// </summary>
        public static string BrazilianPhoneNumberRegex = @"^([+]{1})?([5]{2})?([0-9]{2})([ ]{1})?([0-9]{4,5})([-]{1})?([0-9]{4})$";
    }
}
