using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using SC.SocialObserver.AuthManager.Application.Interface.AppService.Admin;
using SC.SocialObserver.AuthManager.Application.Interface.Validator.Admin;
using SC.SocialObserver.AuthManager.Application.Model.Admin.Request;
using SC.SocialObserver.AuthManager.Application.Model.Admin.View;
using SC.SocialObserver.AuthManager.Service.Utils;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Service.Utils;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Service.Areas.Admin.Controllers.V_1_0
{
    /// <summary>
    /// The controller for admin operations regarding the application's users.
    /// </summary>
    [Authorize(Policy = AdminPolicy)]
    [Area("Admin")]
    [OpenApiTag("Admin - Users")]
    [ApiVersion("1.0", Deprecated = false)]
    [Route("API/v{version:apiVersion}/[area]/[controller]")]
    [ApiController]
    public class UserController : CustomControllerBase
    {
        private readonly Lazy<ICreateUserValidator> _createUserValidator;
        private readonly Lazy<IListUserValidator> _listUserValidator;
        private readonly Lazy<IUpdateUserValidator> _updateUserValidator;
        private readonly Lazy<IUserAppService> _userAppService;

        /// <summary>
        /// The <see cref="UserController"/>'s constructor
        /// </summary>
        /// <param name="createUserValidator">The interface surface of the <see cref="ICreateUserValidator"/> registered service for distributed access across other services/classes.</param>
        /// <param name="listUserValidator">The interface surface of the <see cref="IListUserValidator"/> registered service for distributed access across other services/classes.</param>
        /// <param name="updateUserValidator">The interface surface of the <see cref="IUpdateUserValidator"/> registered service for distributed access across other services/classes.</param>
        /// <param name="userAppService">The interface surface of the <see cref="IUserAppService"/> registered service for distributed access across other services/classes.</param>
        public UserController(Lazy<ICreateUserValidator> createUserValidator, Lazy<IListUserValidator> listUserValidator, Lazy<IUpdateUserValidator> updateUserValidator, Lazy<IUserAppService> userAppService)
        {
            _createUserValidator = createUserValidator ?? throw new ArgumentNullException(nameof(createUserValidator));
            _listUserValidator = listUserValidator ?? throw new ArgumentNullException(nameof(listUserValidator));
            _updateUserValidator = updateUserValidator ?? throw new ArgumentNullException(nameof(updateUserValidator));
            _userAppService = userAppService ?? throw new ArgumentNullException(nameof(userAppService));
        }

        /// <summary>
        /// The endpoint for creating a new user object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the creation process.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A UserViewModel object if the process is successful, and</description>
        /// </item>
        /// <item>
        /// <description>A BaseErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpPost]
        [ProducesResponseType(typeof(UserViewModel), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateUserRequestModel requestModel)
        {
            if (!_createUserValidator.Value.Validate(requestModel, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            UserViewModel result = await _userAppService.Value.CreateAsync(requestModel);

            return result != null ? Created($"{RequestRoute()}/{result.Id}", result) : StatusCode(500, new BaseErrorResponse(500, BaseExceptionMessages.HTTP_500));
        }

        /// <summary>
        /// The endpoint for obtaining a single user object.
        /// </summary>
        /// <param name="id">The id of the object to be retrieved.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A UserViewModel object type for the found object, if there is an entry for the given id;</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UserViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(NotFoundResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAsync([FromRoute] Guid id)
        {
            CheckEmptyGuid(nameof(id), id);

            UserViewModel result = await _userAppService.Value.GetAsync(id);

            return result != null ? Ok(result) : NotFound(new BaseErrorResponse(404, string.Format(BaseExceptionMessages.HTTP_404_NotFound_Id, id)));
        }

        /// <summary>
        /// The endpoint for listing users filtered by application, client, e-mail, status, and created date.
        /// </summary>
        /// <param name="applicationId">The id of the application that owns the users.</param>
        /// <param name="clientId">The id of the client that owns the users.</param>
        /// <param name="email">The users' e-mail (or part of it).</param>
        /// <param name="status">The users' status id:
        /// <list type="bullet">
        /// <item>
        /// <description>1: Active;</description>
        /// </item>
        /// <item>
        /// <description>2: Inactive;</description>
        /// </item>
        /// <item>
        /// <description>3: Blocked;</description>
        /// </item>
        /// <item>
        /// <description>4: Removed;</description>
        /// </item>
        /// <item>
        /// <description>5: Deleted.</description>
        /// </item>
        /// </list>
        /// </param>
        /// <param name="createdStart">The users' starting date for creation.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of ApplicationViewModel objects type for the listed objects;</description>
        /// </item>
        /// <item>
        /// <description>A NoContent object type, if no object is found, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<UserViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ListAsync([FromQuery] Guid? applicationId, [FromQuery] Guid? clientId, [FromQuery] string email, [FromQuery] int? status, [FromQuery] DateTime? createdStart)
        {
            if (!_listUserValidator.Value.Validate(applicationId, clientId, status, createdStart, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            List<UserViewModel> result = await _userAppService.Value.ListAsync(applicationId, clientId, email, status, createdStart);

            return result?.Count > 0 ? Ok(result) : NoContent();
        }

        /// <summary>
        /// The endpoint for updating a user object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the update of the object.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A UserViewModel object type for the updated object, if the process is successful, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpPut]
        [ProducesResponseType(typeof(UserViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAsync([FromBody] UpdateUserRequestModel requestModel)
        {
            if (!_updateUserValidator.Value.Validate(requestModel, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            UserViewModel result = await _userAppService.Value.UpdateAsync(requestModel);

            return result != null ? Ok(result) : StatusCode(500, new BaseErrorResponse(500, BaseExceptionMessages.HTTP_500));
        }

        /// <summary>
        /// The endpoint for deleting a user object.
        /// </summary>
        /// <param name="id">The id of the user object to be deleted.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A NoContent object type, if the process is successful, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(OkResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid id)
        {
            CheckEmptyGuid(nameof(id), id);

            bool result = await _userAppService.Value.DeleteAsync(id);

            return result ? Ok(result) : StatusCode(500, new BaseErrorResponse(500, BaseExceptionMessages.HTTP_500));
        }
    }
}
