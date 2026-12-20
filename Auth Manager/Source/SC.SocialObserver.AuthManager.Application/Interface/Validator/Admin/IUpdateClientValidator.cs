using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.BaseLibraries.Application.Validator;

namespace SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin
{
    /// <summary>
    /// The interface of the class that implements the <see cref="UpdateClientRequestModel"/> model's validations.
    /// </summary>
    public interface IUpdateClientValidator : IBaseValidator<UpdateClientRequestModel>
    {
    }
}
