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
    /// The controller for dealing with common structures: Common Scrapers and Scrapers' Runs.
    /// </summary>
    [Authorize(Policy = AdminPolicy)]
    [Area("Admin")]
    [OpenApiTag("Admin - Common Structures")]
    [ApiVersion("1.0", Deprecated = false)]
    [Route("API/v{version:apiVersion}/[area]/[controller]")]
    [ApiController]
    public class CommonStructureController : CustomControllerBase
    {
        private readonly Lazy<ICommonStructureAppService> _commonStructureAppService;

        /// <summary>
        /// The <see cref="CommonStructureController"/>'s constructor.
        /// </summary>
        /// <param name="commonStructureAppService">The interface surface of the <see cref="ICommonStructureAppService"/> registered service for distributed access across other services/classes.</param>
        public CommonStructureController(Lazy<ICommonStructureAppService> commonStructureAppService)
        {
            _commonStructureAppService = commonStructureAppService ?? throw new ArgumentNullException(nameof(commonStructureAppService));
        }

        /// <summary>
        /// The endpoint for importing the active scrapers.
        /// </summary>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of CommonScraperProcessViewModel objects type for the listed objects;</description>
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
        [ProducesResponseType(typeof(List<CommonScraperProcessViewModel>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ImportScrapersAsync()
        {
            List<CommonScraperProcessViewModel> result = await _commonStructureAppService.Value.ImportScrapersAsync();

            return result != null ? Created($"{RequestRoute()}/{result.FirstOrDefault().Id}", result) : NoContent();
        }

        /// <summary>
        /// The endpoint for listing the imported Common Scraper Process objects.
        /// </summary>
        /// <param name="title">The title of the scraper (or part of it).</param>
        /// <param name="name">The name of the scraper (or part of it).</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of CommonScraperProcessViewModel objects type for the listed objects;</description>
        /// </item>
        /// <item>
        /// <description>A NoContent object type, if no object is found, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpGet("[action]")]
        [ProducesResponseType(typeof(List<CommonScraperProcessViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ListScrapersAsync([FromQuery] string title, [FromQuery] string name)
        {
            List<CommonScraperProcessViewModel> result = await _commonStructureAppService.Value.ListScrapersAsync(title, name);

            return result?.Count > 0 ? Ok(result) : NoContent();
        }

        /// <summary>
        /// The endpoint for importing the Scraper Runs for a given Common Scraper.
        /// </summary>
        /// <param name="scraperId">The scraper id.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of ScraperRunProcessViewModel objects type for the listed objects;</description>
        /// </item>
        /// <item>
        /// <description>A NoContent object type, if no object is found, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpPost("[action]/{scraperId}")]
        [ProducesResponseType(typeof(List<ScraperRunProcessViewModel>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ImportScraperRunsAsync([FromRoute] Guid scraperId)
        {
            CheckEmptyGuid(nameof(scraperId), scraperId);

            List<ScraperRunProcessViewModel> result = await _commonStructureAppService.Value.ImportScraperRunsAsync(scraperId);

            return result != null ? Created($"{RequestRoute()}/{result.FirstOrDefault().Id}", result) : NoContent();
        }

        /// <summary>
        /// The endpoint for listing the Scraper Runs for a given Common Scraper.
        /// </summary>
        /// <param name="scraperId">The scraper id.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of ScraperRunProcessViewModel objects type for the listed objects;</description>
        /// </item>
        /// <item>
        /// <description>A NoContent object type, if no object is found, and</description>
        /// </item>
        /// <item>
        /// <description>An ErrorResponse object if the process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        [HttpGet("[action]/{scraperId}")]
        [ProducesResponseType(typeof(List<ScraperRunProcessViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ListScraperRunsAsync([FromRoute] Guid scraperId)
        {
            CheckEmptyGuid(nameof(scraperId), scraperId);

            List<ScraperRunProcessViewModel> result = await _commonStructureAppService.Value.ListScraperRunsAsync(scraperId);

            return result?.Count > 0 ? Ok(result) : NoContent();
        }
    }
}
