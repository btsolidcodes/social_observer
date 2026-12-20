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
    /// The controller for admin operations regarding the application's clients.
    /// </summary>
    [Authorize(Policy = AdminPolicy)]
    [Area("Admin")]
    [OpenApiTag("Admin - Clients")]
    [ApiVersion("1.0", Deprecated = false)]
    [Route("API/v{version:apiVersion}/[area]/[controller]")]
    [ApiController]
    public class ClientController : CustomControllerBase
    {
        private readonly Lazy<IClientAppService> _clientAppService;
        private readonly Lazy<ICreateClientValidator> _createClientValidator;
        private readonly Lazy<IListClientValidator> _listClientValidator;
        private readonly Lazy<IUpdateClientValidator> _updateClientValidator;

        /// <summary>
        /// The <see cref="ClientController"/>'s constructor.
        /// </summary>
        /// <param name="clientAppService">The interface surface of the <see cref="IClientAppService"/> registered service for distributed access across other services/classes.</param>
        /// <param name="createClientValidator">The interface surface of the <see cref="ICreateClientValidator"/> registered service for distributed access across other services/classes.</param>
        /// <param name="listClientValidator">The interface surface of the <see cref="IListClientValidator"/> registered service for distributed access across other services/classes.</param>
        /// <param name="updateClientValidator">The interface surface of the <see cref="IUpdateClientValidator"/> registered service for distributed access across other services/classes.</param>
        public ClientController(Lazy<IClientAppService> clientAppService, Lazy<ICreateClientValidator> createClientValidator, Lazy<IListClientValidator> listClientValidator, Lazy<IUpdateClientValidator> updateClientValidator)
        {
            _clientAppService = clientAppService ?? throw new ArgumentNullException(nameof(clientAppService));
            _createClientValidator = createClientValidator ?? throw new ArgumentNullException(nameof(createClientValidator));
            _listClientValidator = listClientValidator ?? throw new ArgumentNullException(nameof(listClientValidator));
            _updateClientValidator = updateClientValidator ?? throw new ArgumentNullException(nameof(updateClientValidator));
        }

        /// <summary>
        /// The endpoint for creating a new client object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the creation process.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A ClientViewModel object if the process is successful, and</description>
        /// </item>
        /// <item>
        /// <description>A BaseErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpPost]
        [ProducesResponseType(typeof(ClientViewModel), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateClientRequestModel requestModel)
        {
            if (!_createClientValidator.Value.Validate(requestModel, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            ClientViewModel result = await _clientAppService.Value.CreateAsync(requestModel);

            return result != null ? Created($"{RequestRoute()}/{result.Id}", result) : StatusCode(500, new BaseErrorResponse(500, BaseExceptionMessages.HTTP_500));
        }

        /// <summary>
        /// The endpoint for obtaining a single client object.
        /// </summary>
        /// <param name="id">The id of the object to be retrieved.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A ClientViewModel object type for the found object, if there is an entry for the given id;</description>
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
        [ProducesResponseType(typeof(ClientViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(NotFoundResult), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAsync([FromRoute] Guid id)
        {
            CheckEmptyGuid(nameof(id), id);

            ClientViewModel result = await _clientAppService.Value.GetAsync(id);

            return result != null ? Ok(result) : NotFound(new BaseErrorResponse(404, string.Format(BaseExceptionMessages.HTTP_404_NotFound_Id, id)));
        }

        /// <summary>
        /// The endpoint for listing clients filtered by name, status, and created date.
        /// </summary>
        /// <param name="name">The clients' name (or part of it).</param>
        /// <param name="status">The clients' status id:
        /// <list type="bullet">
        /// <item>
        /// <description>1: Active;</description>
        /// </item>
        /// <item>
        /// <description>2: Inactive.</description>
        /// </item>
        /// </list>
        /// </param>
        /// <param name="createdStart">The clients' starting date for creation.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of ClientViewModel objects type for the listed objects;</description>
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
        [ProducesResponseType(typeof(List<ClientViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ListAsync([FromQuery] string name, [FromQuery] int? status, [FromQuery] DateTime? createdStart)
        {
            if (!_listClientValidator.Value.Validate(status, createdStart, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            List<ClientViewModel> result = await _clientAppService.Value.ListAsync(name, status, createdStart);

            return result?.Count > 0 ? Ok(result) : NoContent();
        }

        /// <summary>
        /// The endpoint for updating a client object.
        /// </summary>
        /// <param name="requestModel">The model containing the information for the update of the object.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A ClientViewModel object type for the updated object, if the process is successful, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpPut]
        [ProducesResponseType(typeof(ClientViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAsync([FromBody] UpdateClientRequestModel requestModel)
        {
            if (!_updateClientValidator.Value.Validate(requestModel, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            ClientViewModel result = await _clientAppService.Value.UpdateAsync(requestModel);

            return result != null ? Ok(result) : StatusCode(500, new BaseErrorResponse(500, BaseExceptionMessages.HTTP_500));
        }

        /// <summary>
        /// The endpoint for deleting a client object.
        /// </summary>
        /// <param name="id">The id of the client object to be deleted.</param>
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

            bool result = await _clientAppService.Value.DeleteAsync(id);

            return result ? Ok(result) : StatusCode(500, new BaseErrorResponse(500, BaseExceptionMessages.HTTP_500));
        }
    }
}
