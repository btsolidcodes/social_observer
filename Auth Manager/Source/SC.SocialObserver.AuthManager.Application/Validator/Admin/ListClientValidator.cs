using FluentValidation.Results;
using SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace SC.SocialObserver.AuthManager.Application.Validator.Admin
{
    /// <inheritdoc cref="IListClientValidator"/>
    public class ListClientValidator : IListClientValidator
    {
        /// <summary>
        /// The <see cref="ListClientValidator"/>'s constructor.
        /// </summary>
        public ListClientValidator()
        {
            BaseValidationErrorMessages.Culture = CultureInfo.CurrentCulture;
        }

        /// <inheritdoc cref="IListClientValidator.Validate(int?, DateTime?, out List{ValidationFailure})"/>
        public bool Validate(int? status, DateTime? createdStart, out List<ValidationFailure> validationFailures)
        {
            validationFailures = [];

            if (status.HasValue && (status.Value == 0 || status.Value > Enum.GetValues(typeof(BaseStatus.EnumStatus)).Length))
                validationFailures.Add(new ValidationFailure(nameof(status), string.Format(BaseValidationErrorMessages.InvalidStatus, nameof(status), 1, Enum.GetValues(typeof(BaseStatus.EnumStatus)).Length)));

            if (createdStart.HasValue && createdStart.Value.Date > DateTime.Now.Date)
                validationFailures.Add(new ValidationFailure(nameof(createdStart), string.Format(BaseValidationErrorMessages.InvalidFutureDate, nameof(createdStart))));

            return validationFailures.Count == 0;
        }
    }
}
