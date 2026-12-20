using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.BaseLibraries.Application.Validator;

namespace SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin
{
    /// <summary>
    /// The class that implements the <see cref="CreateClientRequestModel"/> model validations.
    /// </summary>
    public interface ICreateClientValidator : IBaseValidator<CreateClientRequestModel>
    {
    }
}
