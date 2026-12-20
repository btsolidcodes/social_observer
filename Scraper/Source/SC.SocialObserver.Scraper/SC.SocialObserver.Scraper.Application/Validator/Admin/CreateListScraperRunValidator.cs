using FluentValidation;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Application.Validator;
using SC.SocialObserver.Scraper.Application.Interface.Validator.Admin;
using SC.SocialObserver.Scraper.Application.Model.Admin.Request;
using SC.SocialObserver.Scraper.Application.Properties;
using System.Globalization;

namespace SC.SocialObserver.Scraper.Application.Validator.Admin
{
    /// <inheritdoc cref="ICreateListScraperRunValidator"/>
    public class CreateListScraperRunValidator : BaseValidator<CreateScraperRunRequestModel>, ICreateListScraperRunValidator
    {
        /// <summary>
        /// The <see cref="CreateListScraperRunValidator"/>'s constructor containing the model's validations rules.
        /// </summary>
        public CreateListScraperRunValidator()
        {
            ValidationErrors.Culture = CultureInfo.CurrentCulture;

            RuleFor(x => x.Runs).NotEmpty().WithMessage(BaseValidationErrorMessages.NotEmpty);
            RuleForEach(x => x.Runs).SetValidator(new ScraperRunValidator());
        }
    }
}
