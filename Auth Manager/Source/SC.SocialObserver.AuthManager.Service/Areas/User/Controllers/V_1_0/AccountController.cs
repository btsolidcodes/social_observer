using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using SC.SocialObserver.AuthManager.Application.Interface.AppService.User;
using SC.SocialObserver.AuthManager.Application.Interface.Validator.User;
using SC.SocialObserver.AuthManager.Application.Model.User.Request;
using SC.SocialObserver.AuthManager.Application.Model.User.View;
using SC.SocialObserver.AuthManager.Service.Utils;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Service.Utils;
using System;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Service.Areas.User.Controllers.V_1_0
{
    /// <summary>
    /// The common controller for account operations (login, password reset, etc).
    /// </summary>
    [Area("User")]
    [OpenApiTag("User - Account")]
    [ApiVersion("1.0", Deprecated = false)]
    [Route("API/v{version:apiVersion}/[area]/[controller]")]
    [ApiController]
    public class AccountController : CustomControllerBase
    {
        private readonly Lazy<IAccountAppService> _accountAppService;
        private readonly Lazy<ILoginValidator> _loginValidator;

        /// <summary>
        /// The <see cref="AccountController"/>'s constructor.
        /// </summary>
        /// <param name="accountAppService">The interface surface of the <see cref="IAccountAppService"/> registered service for distributed access across other services/classes.</param>
        /// <param name="loginValidator">The interface surface of the <see cref="ILoginValidator"/> registered service for distributed access across other services/classes.</param>
        public AccountController(Lazy<IAccountAppService> accountAppService, Lazy<ILoginValidator> loginValidator)
        {
            _accountAppService = accountAppService ?? throw new ArgumentNullException(nameof(accountAppService));
            _loginValidator = loginValidator ?? throw new ArgumentNullException(nameof(loginValidator));
        }

        /// <summary>
        /// The route for retrieving a user's access token.
        /// </summary>
        /// <param name="requestModel">The payload containing the user information for login.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A LoginViewModel object if the process is successful, and</description>
        /// </item>
        /// <item>
        /// <description>A BaseErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [AllowAnonymous]
        [HttpPost("[action]")]
        [ProducesResponseType(typeof(LoginViewModel), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequestModel requestModel)
        {
            if (!_loginValidator.Value.Validate(requestModel, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            LoginViewModel result = await _accountAppService.Value.LoginAsync(requestModel);

            return result != null ? Created($"{RequestRoute()}", result) : StatusCode(500, new BaseErrorResponse(500, BaseExceptionMessages.HTTP_500));
        }
    }
}
