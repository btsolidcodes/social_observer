using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.BaseLibraries.Application.Validator;

namespace SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin
{
    /// <summary>
    /// The class that implements the <see cref="CreateApplicationRequestModel"/> model validations.
    /// </summary>
    public interface ICreateApplicationValidator : IBaseValidator<CreateApplicationRequestModel>
    {
    }
}
