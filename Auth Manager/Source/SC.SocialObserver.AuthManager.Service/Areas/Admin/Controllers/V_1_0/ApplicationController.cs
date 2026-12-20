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
    /// The controller for admin operations regarding the application's applications.
    /// </summary>
    [Authorize(Policy = AdminPolicy)]
    [Area("Admin")]
    [OpenApiTag("Admin - Applications")]
    [ApiVersion("1.0", Deprecated = false)]
    [Route("API/v{version:apiVersion}/[area]/[controller]")]
    [ApiController]
    public class ApplicationController : CustomControllerBase
    {
        private readonly Lazy<IApplicationAppService> _applicationAppService;
        private readonly Lazy<ICreateApplicationValidator> _createApplicationValidator;
        private readonly Lazy<IListApplicationValidator> _listApplicationValidator;
        private readonly Lazy<IUpdateApplicationValidator> _updateApplicationValidator;

        /// <summary>
        /// The <see cref="ApplicationController"/>'s constructor.
        /// </summary>
        /// <param name="applicationAppService">The interface surface of the <see cref="IApplicationAppService"/> registered service for distributed access across other services/classes.</param>
        /// <param name="createApplicationValidator">The interface surface of the <see cref="ICreateApplicationValidator"/> registered service for distributed access across other services/classes.</param>
        /// <param name="listApplicationValidator">The interface surface of the <see cref="IListApplicationValidator"/> registered service for distributed access across other services/classes.</param>
        /// <param name="updateApplicationValidator">The interface surface of the <see cref="IUpdateApplicationValidator"/> registered service for distributed access across other services/classes.</param>
        public ApplicationController(Lazy<IApplicationAppService> applicationAppService, Lazy<ICreateApplicationValidator> createApplicationValidator, Lazy<IListApplicationValidator> listApplicationValidator, Lazy<IUpdateApplicationValidator> updateApplicationValidator)
        {
            _applicationAppService = applicationAppService ?? throw new ArgumentNullException(nameof(applicationAppService));
            _createApplicationValidator = createApplicationValidator ?? throw new ArgumentNullException(nameof(createApplicationValidator));
            _listApplicationValidator = listApplicationValidator ?? throw new ArgumentNullException(nameof(listApplicationValidator));
            _updateApplicationValidator = updateApplicationValidator ?? throw new ArgumentNullException(nameof(updateApplicationValidator));
        }

        /// <summary>
        /// The endpoint for creating a new application object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the creation process.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A ApplicationViewModel object if the process is successful, and</description>
        /// </item>
        /// <item>
        /// <description>A BaseErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApplicationViewModel), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateApplicationRequestModel requestModel)
        {
            if (!_createApplicationValidator.Value.Validate(requestModel, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            ApplicationViewModel result = await _applicationAppService.Value.CreateAsync(requestModel);

            return result != null ? Created($"{RequestRoute()}/{result.Id}", result) : StatusCode(500, new BaseErrorResponse(500, BaseExceptionMessages.HTTP_500));
        }

        /// <summary>
        /// The endpoint for obtaining a single application object.
        /// </summary>
        /// <param name="id">The id of the object to be retrieved.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A ApplicationViewModel object type for the found object, if there is an entry for the given id;</description>
        /// </item>
        /// <item>
        /// <description>A NotFound object type, if no object is found, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApplicationViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(NotFoundResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAsync([FromRoute] Guid id)
        {
            CheckEmptyGuid(nameof(id), id);

            ApplicationViewModel result = await _applicationAppService.Value.GetAsync(id);

            return result != null ? Ok(result) : NotFound(new BaseErrorResponse(404, string.Format(BaseExceptionMessages.HTTP_404_NotFound_Id, id)));
        }

        /// <summary>
        /// The endpoint for listing applications filtered by client, name, status, and created date.
        /// </summary>
        /// <param name="clientId">The id of the client that owns the applications.</param>
        /// <param name="name">The applications' name (or part of it).</param>
        /// <param name="status">The applications' status id:
        /// <list type="bullet">
        /// <item>
        /// <description>1: Active;</description>
        /// </item>
        /// <item>
        /// <description>2: Inactive.</description>
        /// </item>
        /// </list>
        /// </param>
        /// <param name="createdStart">The applications' starting date for creation.</param>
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
        [ProducesResponseType(typeof(List<ApplicationViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ListAsync([FromQuery] Guid? clientId, [FromQuery] string name, [FromQuery] int? status, [FromQuery] DateTime? createdStart)
        {
            if (!_listApplicationValidator.Value.Validate(clientId, status, createdStart, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            List<ApplicationViewModel> result = await _applicationAppService.Value.ListAsync(clientId, name, status, createdStart);

            return result?.Count > 0 ? Ok(result) : NoContent();
        }

        /// <summary>
        /// The endpoint for updating an application object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the update of the object.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A ApplicationViewModel object type for the updated object, if the process is successful, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpPut]
        [ProducesResponseType(typeof(ApplicationViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAsync([FromBody] UpdateApplicationRequestModel requestModel)
        {
            if (!_updateApplicationValidator.Value.Validate(requestModel, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            ApplicationViewModel result = await _applicationAppService.Value.UpdateAsync(requestModel);

            return result != null ? Ok(result) : StatusCode(500, new BaseErrorResponse(500, BaseExceptionMessages.HTTP_500));
        }

        /// <summary>
        /// The endpoint for deleting an application object.
        /// </summary>
        /// <param name="id">The id of the application object to be deleted.</param>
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

            bool result = await _applicationAppService.Value.DeleteAsync(id);

            return result ? Ok(result) : StatusCode(500, new BaseErrorResponse(500, BaseExceptionMessages.HTTP_500));
        }
    }
}
