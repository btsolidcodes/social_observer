using FluentValidation;
using SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin;
using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.AuthManager.Domain.Enumerator;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Application.Validator;
using System;

namespace SC.SocialObserver.AuthManager.Application.Validator.Admin
{
    /// <inheritdoc cref="IUpdateUserValidator"/>
    public class UpdateUserValidator : BaseValidator<UpdateUserRequestModel>, IUpdateUserValidator
    {
        /// <summary>
        /// The <see cref="UpdateUserValidator"/>'s constructor containing the model's validation rules.
        /// </summary>
        public UpdateUserValidator()
        {
            RuleFor(x => x.Id).NotEqual(Guid.Empty).WithMessage(BaseValidationErrorMessages.EmptyGuid);

            RuleFor(x => x.DisplayName).NotEmpty().WithMessage(BaseValidationErrorMessages.NotEmpty);
            RuleFor(x => x.DisplayName).MaximumLength(50).WithMessage(BaseValidationErrorMessages.MaximumLength);

            RuleFor(x => x.Status).InclusiveBetween(1, Enum.GetValues(typeof(UserStatus.EnumStatus)).Length).WithMessage(BaseValidationErrorMessages.InclusiveBetween);
        }
    }
}
