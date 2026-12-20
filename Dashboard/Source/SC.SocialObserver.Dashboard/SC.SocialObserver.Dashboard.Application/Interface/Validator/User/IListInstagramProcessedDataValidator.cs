using FluentValidation.Results;
using SC.SocialObserver.Dashboard.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SC.SocialObserver.Dashboard.Application.Interface.Validator.User
{
    /// <summary>
    /// The class that implements the <see cref="InstagramProcessedData"/> listing validations.
    /// </summary>
    public interface IListInstagramProcessedDataValidator
    {
        /// <summary>
        /// The method that applies the validation rules.
        /// </summary>
        /// <param name="interval">The interval of the data that will be listed.</param>
        /// <param name="processedDate">The date of the processed data.</param>
        /// <param name="validationFailures">A list of validation errors to support the validation results.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item>
        /// <description><see langword="True"/> if the object is valid;</description>
        /// </item>
        /// <item>
        /// <description><see langword="False"/> if the object is invalid.</description>
        /// </item>
        /// </list>
        /// </returns>
        bool Validate(int? interval, DateTimeOffset? processedDate, out List<ValidationFailure> validationFailures);
    }
}
