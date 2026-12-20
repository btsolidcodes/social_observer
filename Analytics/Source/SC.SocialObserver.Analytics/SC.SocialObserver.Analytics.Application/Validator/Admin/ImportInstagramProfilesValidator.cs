using FluentValidation;
using SC.SocialObserver.Analytics.Application.Interface.Validator.Admin;
using SC.SocialObserver.Analytics.Application.Model.Admin.Request;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Application.Validator;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using System;

namespace SC.SocialObserver.Analytics.Application.Validator.Admin
{
    /// <inheritdoc cref="IImportInstagramProfilesValidator"/>
    public class ImportInstagramProfilesValidator : BaseValidator<ImportInstagramProfilesRequestModel>, IImportInstagramProfilesValidator
    {
        /// <summary>
        /// The <see cref="ImportInstagramProfilesValidator"/>'s constructor containing the model's validations rules.
        /// </summary>
        public ImportInstagramProfilesValidator()
        {
            RuleFor(x => x.Status).InclusiveBetween(1, Enum.GetValues(typeof(BaseStatus.EnumStatus)).Length).When(x => x.Status.HasValue).WithMessage(BaseValidationErrorMessages.InclusiveBetween);
        }
    }
}
