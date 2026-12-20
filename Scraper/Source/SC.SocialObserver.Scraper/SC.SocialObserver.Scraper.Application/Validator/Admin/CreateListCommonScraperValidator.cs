using FluentValidation;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Application.Validator;
using SC.SocialObserver.Scraper.Application.Interface.Validator.Admin;
using SC.SocialObserver.Scraper.Application.Model.Admin.Request;
using SC.SocialObserver.Scraper.Application.Properties;
using System.Globalization;

namespace SC.SocialObserver.Scraper.Application.Validator.Admin
{
    /// <inheritdoc cref="ICreateListCommonScraperValidator"/>
    public class CreateListCommonScraperValidator : BaseValidator<CreateCommonScraperRequestModel>, ICreateListCommonScraperValidator
    {
        /// <summary>
        /// The <see cref="CreateListCommonScraperValidator"/>'s constructor containing the model's validations rules.
        /// </summary>
        public CreateListCommonScraperValidator()
        {
            ValidationErrors.Culture = CultureInfo.CurrentCulture;

            RuleFor(x => x.Scrapers).NotEmpty().WithMessage(BaseValidationErrorMessages.NotEmpty);
            RuleForEach(x => x.Scrapers).SetValidator(new CommonScraperValidator());
        }
    }
}
