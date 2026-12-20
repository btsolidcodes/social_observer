using FluentValidation.Results;
using SC.SocialObserver.Analytics.Application.Model.Admin.View;
using System.Collections.Generic;

namespace SC.SocialObserver.Analytics.Application.Interface.Validator.Admin
{
    /// <summary>
    /// The class that implements the <see cref="InstagramProfileViewModel"/> listing validations.
    /// </summary>
    public interface IListInstagramGroupedDataValidator
    {
        /// <summary>
        /// The method that applies the validation rules.
        /// </summary>
        /// <param name="status">The items' status id.</param>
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
        bool Validate(int? status, out List<ValidationFailure> validationFailures);
    }
}
