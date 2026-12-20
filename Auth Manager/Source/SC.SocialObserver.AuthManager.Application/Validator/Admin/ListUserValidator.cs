using FluentValidation.Results;
using SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin;
using SC.SocialObserver.AuthManager.Domain.Enumerator;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace SC.SocialObserver.AuthManager.Application.Validator.Admin
{
    /// <inheritdoc cref="IListUserValidator"/>
    public class ListUserValidator : IListUserValidator
    {
        /// <summary>
        /// The <see cref="ListUserValidator"/>'s constructor.
        /// </summary>
        public ListUserValidator()
        {
            BaseValidationErrorMessages.Culture = CultureInfo.CurrentCulture;
        }

        /// <inheritdoc cref="IListUserValidator.Validate(Guid?, Guid?, int?, DateTime?, out List{ValidationFailure})"/>
        public bool Validate(Guid? applicationId, Guid? clientId, int? status, DateTime? createdStart, out List<ValidationFailure> validationFailures)
        {
            validationFailures = [];

            if (applicationId.HasValue && applicationId.Equals(Guid.Empty))
                validationFailures.Add(new ValidationFailure(nameof(applicationId), string.Format(BaseValidationErrorMessages.InvalidEmptyGuid, nameof(applicationId).ToString())));

            if (clientId.HasValue && clientId.Equals(Guid.Empty))
                validationFailures.Add(new ValidationFailure(nameof(clientId), string.Format(BaseValidationErrorMessages.InvalidEmptyGuid, nameof(clientId).ToString())));

            if (status.HasValue && (status.Value == 0 || status.Value > Enum.GetValues(typeof(UserStatus.EnumStatus)).Length))
                validationFailures.Add(new ValidationFailure(nameof(status), string.Format(BaseValidationErrorMessages.InvalidStatus, nameof(status), 1, Enum.GetValues(typeof(UserStatus.EnumStatus)).Length)));

            if (createdStart.HasValue && createdStart.Value.Date > DateTime.Now.Date)
                validationFailures.Add(new ValidationFailure(nameof(createdStart), string.Format(BaseValidationErrorMessages.InvalidFutureDate, nameof(createdStart))));

            return validationFailures.Count == 0;
        }
    }
}
