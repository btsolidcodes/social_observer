using FluentValidation.Results;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using SC.SocialObserver.Dashboard.Application.Interface.Validator.User;
using SC.SocialObserver.Dashboard.Application.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SC.SocialObserver.Dashboard.Application.Validator.User
{
    /// <inheritdoc cref="IListInstagramProcessedDataValidator"/>
    public class ListInstagramProcessedDataValidator : IListInstagramProcessedDataValidator
    {
        /// <summary>
        /// The <see cref="ListInstagramProcessedDataValidator"/>'s constructor.
        /// </summary>
        public ListInstagramProcessedDataValidator()
        {
            BaseValidationErrorMessages.Culture = CultureInfo.CurrentCulture;
            ValidationErrors.Culture = CultureInfo.CurrentCulture;
        }

        /// <inheritdoc cref="IListInstagramProcessedDataValidator.Validate(int?, DateTimeOffset?, out List{ValidationFailure})"/>
        public bool Validate(int? interval, DateTimeOffset? processedDate, out List<ValidationFailure> validationFailures)
        {
            validationFailures = [];

            if (interval.HasValue)
            {
                List<object> validIntervalsIndexes = [.. Enum.GetValuesAsUnderlyingType(typeof(IndexInterval.EnumIndexInterval))];
                List<int> validIntervals = [.. validIntervalsIndexes.Select(x => (int)x)];
                string textNames = string.Empty;
                foreach (var item in validIntervals)
                    textNames += $"{item.ToString()}, ";
                textNames = textNames.TrimEnd(' ').TrimEnd(',');

                if (!validIntervals.Contains(interval.Value))
                    validationFailures.Add(new ValidationFailure(nameof(interval), string.Format(ValidationErrors.InvalidInterval, nameof(interval), textNames)));
            }

            if (processedDate.HasValue && processedDate.Value.Date > DateTime.Now.Date)
                validationFailures.Add(new ValidationFailure(nameof(processedDate), string.Format(BaseValidationErrorMessages.InvalidFutureDate, nameof(processedDate))));

            return validationFailures.Count == 0;
        }
    }
}
