using FluentValidation;
using SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin;
using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Application.Validator;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using System;

namespace SC.SocialObserver.AuthManager.Application.Validator.Admin
{
    /// <inheritdoc cref="IUpdateApplicationValidator"/>
    public class UpdateApplicationValidator : BaseValidator<UpdateApplicationRequestModel>, IUpdateApplicationValidator
    {
        /// <summary>
        /// The <see cref="UpdateApplicationValidator"/>'s constructor containing the model's validation rules.
        /// </summary>
        public UpdateApplicationValidator()
        {
            RuleFor(x => x.Id).NotEqual(Guid.Empty).WithMessage(BaseValidationErrorMessages.EmptyGuid);

            RuleFor(x => x.Name).NotEmpty().WithMessage(BaseValidationErrorMessages.NotEmpty);
            RuleFor(x => x.Name).MaximumLength(150).WithMessage(BaseValidationErrorMessages.MaximumLength);

            RuleFor(x => x.Status).InclusiveBetween(1, Enum.GetValues(typeof(BaseStatus.EnumStatus)).Length).WithMessage(BaseValidationErrorMessages.InclusiveBetween);
        }
    }
}
