using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.BaseLibraries.Application.Validator;

namespace SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin
{
    /// <summary>
    /// The class that implements the <see cref="UpdateApplicationRequestModel"/> model's validations.
    /// </summary>
    public interface IUpdateApplicationValidator : IBaseValidator<UpdateApplicationRequestModel>
    {
    }
}
