using FluentValidation;
using SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin;
using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Application.Validator;
using System;

namespace SC.SocialObserver.AuthManager.Application.Validator.Admin
{
    /// <inheritdoc cref="ICreateApplicationValidator"/>
    public class CreateApplicationValidator : BaseValidator<CreateApplicationRequestModel>, ICreateApplicationValidator
    {
        /// <summary>
        /// The <see cref="CreateApplicationValidator"/>'s constructor containing the model's validations rules.
        /// </summary>
        public CreateApplicationValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage(BaseValidationErrorMessages.NotEmpty);
            RuleFor(x => x.Name).MaximumLength(150).WithMessage(BaseValidationErrorMessages.MaximumLength);

            RuleFor(x => x.ClientId).NotEqual(Guid.Empty).WithMessage(BaseValidationErrorMessages.EmptyGuid);
        }
    }
}
