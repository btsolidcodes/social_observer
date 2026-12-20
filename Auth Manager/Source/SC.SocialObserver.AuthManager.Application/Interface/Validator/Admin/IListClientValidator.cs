using FluentValidation.Results;
using SC.SocialObserver.AuthManager.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin
{
    /// <summary>
    /// The class that implements the <see cref="Client"/> listing validations.
    /// </summary>
    public interface IListClientValidator
    {
        /// <summary>
        /// The method that applies the validation rules.
        /// </summary>
        /// <param name="status">The clients' status id.</param>
        /// <param name="createdStart">The clients' starting date for creation.</param>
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
        bool Validate(int? status, DateTime? createdStart, out List<ValidationFailure> validationFailures);
    }
}
