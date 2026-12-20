using FluentValidation;
using SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin;
using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Application.Validator;

namespace SC.SocialObserver.AuthManager.Application.Validator.Admin
{
    /// <inheritdoc cref="ICreateClientValidator"/>
    public class CreateClientValidator : BaseValidator<CreateClientRequestModel>, ICreateClientValidator
    {
        /// <summary>
        /// The constructor of the <see cref="CreateClientValidator"/> containing the model's validation rules.
        /// </summary>
        public CreateClientValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage(BaseValidationErrorMessages.NotEmpty);
            RuleFor(x => x.Name).MaximumLength(150).WithMessage(BaseValidationErrorMessages.MaximumLength);
        }
    }
}
