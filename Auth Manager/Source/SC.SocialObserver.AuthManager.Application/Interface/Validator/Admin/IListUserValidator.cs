using FluentValidation.Results;
using System;
using System.Collections.Generic;

namespace SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin
{
    /// <summary>
    /// The class that implements the <see cref="Domain.Entity.User"/> listing validations.
    /// </summary>
    public interface IListUserValidator
    {
        /// <summary>
        /// The method that applies the validation rules.
        /// </summary>
        /// <param name="applicationId">The id of the application that owns the users.</param>
        /// <param name="clientId">The id of the client that owns the users.</param>
        /// <param name="status">The applications' status id.</param>
        /// <param name="createdStart">The applications' starting date for creation.</param>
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
        bool Validate(Guid? applicationId, Guid? clientId, int? status, DateTime? createdStart, out List<ValidationFailure> validationFailures);
    }
}
