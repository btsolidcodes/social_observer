using FluentValidation.Results;
using SC.SocialObserver.Analytics.Application.Interface.Validator.Admin;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace SC.SocialObserver.Analytics.Application.Validator.Admin
{
    /// <inheritdoc cref="IListInstagramGroupedDataValidator"/>
    public class ListInstagramGroupedDataValidator : IListInstagramGroupedDataValidator
    {
        /// <summary>
        /// The <see cref="ListInstagramGroupedDataValidator"/>'s constructor.
        /// </summary>
        public ListInstagramGroupedDataValidator()
        {
            BaseValidationErrorMessages.Culture = CultureInfo.CurrentCulture;
        }

        /// <inheritdoc cref="IListInstagramGroupedDataValidator.Validate(int?, out List{ValidationFailure})"/>
        public bool Validate(int? status, out List<ValidationFailure> validationFailures)
        {
            validationFailures = [];

            if (status.HasValue && (status.Value < 1 || status.Value > Enum.GetValues(typeof(BaseStatus.EnumStatus)).Length))
                validationFailures.Add(new ValidationFailure(nameof(status), string.Format(BaseValidationErrorMessages.InvalidStatus, nameof(status), 1, Enum.GetValues(typeof(BaseStatus.EnumStatus)).Length)));

            return validationFailures.Count == 0;
        }
    }
}
