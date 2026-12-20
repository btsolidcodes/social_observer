using SC.SocialObserver.AuthManager.Application.Model.User.Request;
using SC.SocialObserver.BaseLibraries.Application.Validator;

namespace SC.SocialObserver.AuthManager.Application.Interface.Validator.User
{
    /// <summary>
    /// The interface of the class that implements the <see cref="LoginRequestModel"/> model validations.
    /// </summary>
    public interface ILoginValidator : IBaseValidator<LoginRequestModel>
    {
    }
}
