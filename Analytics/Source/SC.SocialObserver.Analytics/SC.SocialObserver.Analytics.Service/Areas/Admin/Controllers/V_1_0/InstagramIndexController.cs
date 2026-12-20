using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using SC.SocialObserver.Analytics.Application.Interface.AppService.Admin;
using SC.SocialObserver.Analytics.Application.Model.Admin.View;
using SC.SocialObserver.Analytics.Service.Utils;
using SC.SocialObserver.BaseLibraries.Service.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Service.Areas.Admin.Controllers.V_1_0
{
    /// <summary>
    /// The controller for admin operations regarding the application' Instagram Indexes.
    /// </summary>
    [Authorize(Policy = AdminPolicy)]
    [Area("Admin")]
    [OpenApiTag("Admin - Instagram Indexes")]
    [ApiVersion("1.0", Deprecated = false)]
    [Route("API/v{version:apiVersion}/[area]/[controller]")]
    [ApiController]
    public class InstagramIndexController : CustomControllerBase
    {
        private readonly Lazy<IInstagramIndexAppService> _instagramIndexAppService;

        /// <summary>
        /// The <see cref="InstagramIndexController"/>'s constructor.
        /// </summary>
        /// <param name="instagramIndexAppService">The interface surface of the <see cref="IInstagramIndexAppService"/> registered service for distributed access across other services/classes.</param>
        public InstagramIndexController(Lazy<IInstagramIndexAppService> instagramIndexAppService)
        {
            _instagramIndexAppService = instagramIndexAppService ?? throw new ArgumentNullException(nameof(instagramIndexAppService));
        }

        /// <summary>
        /// The endpoint for processing the Instagram Indexes by date.
        /// </summary>
        /// <param name="processDate">The date for the Indexes to be processed.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of InstagramIndexViewModel objects type for the listed objects;</description>
        /// </item>
        /// <item>
        /// <description>A NoContent object type, if no object is found, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpPost("[action]/{processDate}")]
        [ProducesResponseType(typeof(List<InstagramIndexViewModel>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ProcessByDateAsync([FromRoute] DateTimeOffset processDate)
        {
            CheckFutureDate(nameof(processDate), processDate);

            List<InstagramIndexViewModel> result = await _instagramIndexAppService.Value.ProcessByDateAsync(processDate);

            return result != null ? Created($"{RequestRoute()}/{result.FirstOrDefault().Id}", result) : NoContent();
        }

        /// <summary>
        /// The endpoint for listing the Instagram Indexes.
        /// </summary>
        /// <param name="processDate">The process date of the Instagram Indexes.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of InstagramIndexViewModel objects type for the listed objects;</description>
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
        [ProducesResponseType(typeof(List<InstagramIndexViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ListAsync([FromQuery] DateTimeOffset processDate)
        {
            CheckFutureDate(nameof(processDate), processDate.DateTime);

            List<InstagramIndexViewModel> result = await _instagramIndexAppService.Value.ListAsync(processDate);

            return result?.Count > 0 ? Ok(result) : NoContent();
        }
    }
}
