using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using SC.SocialObserver.Analytics.Application.Interface.AppService.Admin;
using SC.SocialObserver.Analytics.Application.Interface.Validator.Admin;
using SC.SocialObserver.Analytics.Application.Model.Admin.View;
using SC.SocialObserver.Analytics.Service.Utils;
using SC.SocialObserver.BaseLibraries.Application.Properties;
using SC.SocialObserver.BaseLibraries.Service.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Service.Areas.Admin.Controllers.V_1_0
{
    /// <summary>
    /// The controller for admin operations regarding the application's grouped data for Instagram.
    /// </summary>
    [Authorize(Policy = AdminPolicy)]
    [Area("Admin")]
    [OpenApiTag("Admin - Instagram Grouped Data")]
    [ApiVersion("1.0", Deprecated = false)]
    [Route("API/v{version:apiVersion}/[area]/[controller]")]
    [ApiController]
    public class InstagramGroupedDataController : CustomControllerBase
    {
        private readonly Lazy<IInstagramGroupedDataAppService> _instagramGroupedDataAppService;
        private readonly Lazy<IImportInstagramProfilesValidator> _importInstagramProfilesValidator;
        private readonly Lazy<IListInstagramGroupedDataValidator> _listInstagramGroupedDataValidator;

        /// <summary>
        /// The <see cref="InstagramGroupedDataController"/>'s constructor.
        /// </summary>
        /// <param name="instagramGroupedDataAppService">The interface surface of the <see cref="IInstagramGroupedDataAppService"/> registered service for distributed access across other services/classes.</param>
        /// <param name="importInstagramProfilesValidator">The interface surface of the <see cref="IImportInstagramProfilesValidator"/> registered service for distributed access across other services/classes.</param>
        /// <param name="listInstagramGroupedDataValidator">The interface surface of the <see cref="IListInstagramGroupedDataValidator"/> registered service for distributed access across other services/classes.</param>
        public InstagramGroupedDataController(Lazy<IInstagramGroupedDataAppService> instagramGroupedDataAppService, Lazy<IImportInstagramProfilesValidator> importInstagramProfilesValidator, Lazy<IListInstagramGroupedDataValidator> listInstagramGroupedDataValidator)
        {
            _instagramGroupedDataAppService = instagramGroupedDataAppService ?? throw new ArgumentNullException(nameof(instagramGroupedDataAppService));
            _importInstagramProfilesValidator = importInstagramProfilesValidator ?? throw new ArgumentNullException(nameof(importInstagramProfilesValidator));
            _listInstagramGroupedDataValidator = listInstagramGroupedDataValidator ?? throw new ArgumentNullException(nameof(listInstagramGroupedDataValidator));
        }

        /// <summary>
        /// The endpoint for importing Instagram Profiles from the Scraper database.
        /// </summary>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of InstagramProfileViewModel objects type for the listed objects;</description>
        /// </item>
        /// <item>
        /// <description>A NoContent object type, if no object is found, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpPost("[action]")]
        [ProducesResponseType(typeof(List<InstagramProfileViewModel>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ImportInstagramProfilesDataAsync()
        {
            List<InstagramProfileViewModel> result = await _instagramGroupedDataAppService.Value.ImportInstagramProfilesDataAsync();

            return result != null ? Created($"{RequestRoute()}/{result.FirstOrDefault().Id}", result) : StatusCode(500, new BaseErrorResponse(500, BaseExceptionMessages.HTTP_500));
        }

        /// <summary>
        /// The endpoint for importing all of the Instagram Data for the Instagram Profiles that were already imported.
        /// </summary>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of InstagramGroupedDataViewModel objects type for the listed objects;</description>
        /// </item>
        /// <item>
        /// <description>A NoContent object type, if no object is found, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpPost("[action]")]
        [ProducesResponseType(typeof(List<InstagramGroupedDataViewModel>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ImportInstagramDataAsync()
        {
            List<InstagramGroupedDataViewModel> result = await _instagramGroupedDataAppService.Value.ImportInstagramDataAsync();

            return result != null ? Created($"{RequestRoute()}/{result.FirstOrDefault().Id}", result) : NoContent();
        }

        /// <summary>
        /// The endpoint for listing the most recent Instagram Grouped Data filtered by full name, profile name, and status.
        /// </summary>
        /// <param name="fullName"></param>
        /// <param name="profileName"></param>
        /// <param name="status">The items' status id:
        /// <list type="bullet">
        /// <item>
        /// <description>1: Active;</description>
        /// </item>
        /// <item>
        /// <description>2: Inactive.</description>
        /// </item>
        /// </list>
        /// </param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of InstagramProfileViewModel objects type for the listed objects;</description>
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
        [ProducesResponseType(typeof(List<InstagramGroupedDataViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ListAsync([FromQuery] string fullName, [FromQuery] string profileName, [FromQuery] int? status)
        {
            if (!_listInstagramGroupedDataValidator.Value.Validate(status, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            List<InstagramGroupedDataViewModel> result = await _instagramGroupedDataAppService.Value.ListAsync(fullName, profileName, status);

            return result?.Count > 0 ? Ok(result) : NoContent();
        }
    }
}
