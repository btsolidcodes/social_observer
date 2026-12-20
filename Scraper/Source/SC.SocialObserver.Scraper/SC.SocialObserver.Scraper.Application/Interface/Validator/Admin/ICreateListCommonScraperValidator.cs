using SC.SocialObserver.BaseLibraries.Application.Validator;
using SC.SocialObserver.Scraper.Application.Model.Admin.Request;

namespace SC.SocialObserver.Scraper.Application.Interface.Validator.Admin
{
    /// <summary>
    /// The class that implements the <see cref="CreateCommonScraperRequestModel"/> model validations.
    /// </summary>
    public interface ICreateListCommonScraperValidator : IBaseValidator<CreateCommonScraperRequestModel>
    {
    }
}
