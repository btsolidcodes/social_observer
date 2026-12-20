using FluentValidation;
using SC.SocialObserver.AuthManager.Application.Interface.Validator.User;
using SC.SocialObserver.AuthManager.Application.Model.User.Request;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Application.Validator;

namespace SC.SocialObserver.AuthManager.Application.Validator.User
{
    /// <summary>
    /// The class that implements the <see cref="LoginRequestModel"/> model validations.
    /// </summary>
    public class LoginValidator : BaseValidator<LoginRequestModel>, ILoginValidator
    {
        /// <summary>
        /// The <see cref="LoginValidator"/>'s containing the model's validations rules.
        /// </summary>
        public LoginValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage(BaseValidationErrorMessages.NotEmpty);
            RuleFor(x => x.UserName).MaximumLength(200).When(x => !string.IsNullOrWhiteSpace(x.UserName)).WithMessage(BaseValidationErrorMessages.MaximumLength);

            RuleFor(x => x.Password).NotEmpty().WithMessage(BaseValidationErrorMessages.NotEmpty);
            RuleFor(x => x.Password).MaximumLength(20).When(x => !string.IsNullOrWhiteSpace(x.Password)).WithMessage(BaseValidationErrorMessages.MaximumLength);
        }
    }
}
