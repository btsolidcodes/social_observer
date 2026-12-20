using FluentValidation;
using SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin;
using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.AuthManager.Domain.Enumerator;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Application.Validator;
using System;

namespace SC.SocialObserver.AuthManager.Application.Validator.Admin
{
    /// <inheritdoc cref="ICreateUserValidator"/>
    public class CreateUserValidator : BaseValidator<CreateUserRequestModel>, ICreateUserValidator
    {
        /// <summary>
        /// The <see cref="CreateUserValidator"/>'s constructor containing the model's validation rules.
        /// </summary>
        public CreateUserValidator()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage(BaseValidationErrorMessages.NotEmpty);
            RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email)).WithMessage(BaseValidationErrorMessages.InvalidEmail);
            RuleFor(x => x.Email).MaximumLength(256).WithMessage(BaseValidationErrorMessages.MaximumLength);

            RuleFor(x => x.DisplayName).NotEmpty().WithMessage(BaseValidationErrorMessages.NotEmpty);
            RuleFor(x => x.DisplayName).MaximumLength(50).WithMessage(BaseValidationErrorMessages.MaximumLength);

            RuleFor(x => x.PhoneNumber).Matches(BrazilianFormattedPhoneNumberRegex).When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber) && x.PhoneNumber.Contains('(') || x.PhoneNumber.Contains('-')).WithMessage(BaseValidationErrorMessages.InvalidPhoneNumber);
            RuleFor(x => x.PhoneNumber).Matches(BrazilianPhoneNumberRegex).When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber) && !x.PhoneNumber.Contains('(')).WithMessage(BaseValidationErrorMessages.InvalidPhoneNumber);

            RuleFor(x => x.Role).InclusiveBetween(1, Enum.GetValues(typeof(UserRoles.EnumRoles)).Length).WithMessage(BaseValidationErrorMessages.InclusiveBetween);

            RuleFor(x => x.ApplicationId).NotEqual(Guid.Empty).WithMessage(BaseValidationErrorMessages.EmptyGuid);
        }
    }
}
