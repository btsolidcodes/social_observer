using FluentValidation.Results;
using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Application.Validator
{
    /// <summary>
    /// The interface of the base validation class for the fluent validation processes.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    public interface IBaseValidator<TEntity> where TEntity : class
    {
        /// <summary>
        /// The method that applies the validation rules.
        /// </summary>
        /// <param name="instance">An instance of the object to be validated.</param>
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
        bool Validate(TEntity instance, out List<ValidationFailure> validationFailures);
        /// <summary>
        /// The method that applies the validation rules.
        /// </summary>
        /// <param name="instance">An instance of the object to be validated.</param>
        /// <param name="validationResult">The validation result for the process.</param>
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
        bool Validate(TEntity instance, out ValidationResult validationResult);
    }
}
