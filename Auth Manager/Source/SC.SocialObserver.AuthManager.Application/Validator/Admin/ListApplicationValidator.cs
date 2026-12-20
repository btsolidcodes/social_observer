using FluentValidation.Results;
using SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace SC.SocialObserver.AuthManager.Application.Validator.Admin
{
    /// <inheritdoc cref="IListApplicationValidator"/>
    public class ListApplicationValidator : IListApplicationValidator
    {
        /// <summary>
        /// The <see cref="ListApplicationValidator"/>'s constructor.
        /// </summary>
        public ListApplicationValidator()
        {
            BaseValidationErrorMessages.Culture = CultureInfo.CurrentCulture;
        }

        /// <inheritdoc cref="IListApplicationValidator.Validate(Guid?, int?, DateTime?, out List{ValidationFailure})"/>
        public bool Validate(Guid? clientId, int? status, DateTime? createdStart, out List<ValidationFailure> validationFailures)
        {
            validationFailures = [];

            if (clientId.HasValue && clientId.Equals(Guid.Empty))
                validationFailures.Add(new ValidationFailure(nameof(clientId), string.Format(BaseValidationErrorMessages.InvalidEmptyGuid, nameof(clientId).ToString())));

            if (status.HasValue && (status.Value == 0 || status.Value > Enum.GetValues(typeof(BaseStatus.EnumStatus)).Length))
                validationFailures.Add(new ValidationFailure(nameof(status), string.Format(BaseValidationErrorMessages.InvalidStatus, nameof(status), 1, Enum.GetValues(typeof(BaseStatus.EnumStatus)).Length)));

            if (createdStart.HasValue && createdStart.Value.Date > DateTime.Now.Date)
                validationFailures.Add(new ValidationFailure(nameof(createdStart), string.Format(BaseValidationErrorMessages.InvalidFutureDate, nameof(createdStart))));

            return validationFailures.Count == 0;
        }
    }
}
