using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using SC.SocialObserver.BaseLibraries.Service.Utils;
using SC.SocialObserver.Dashboard.Application.Interface.AppService.Admin;
using SC.SocialObserver.Dashboard.Application.Model.Admin.View;
using SC.SocialObserver.Dashboard.Service.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.Dashboard.Service.Areas.Admin.Controllers.V_1_0
{
    /// <summary>
    /// The controller for dealing with common structures: Common Scrapers and Scrapers' Runs.
    /// </summary>
    [Authorize(Policy = AdminPolicy)]
    [Area("Admin")]
    [OpenApiTag("Admin - Importing Processes")]
    [ApiVersion("1.0", Deprecated = false)]
    [Route("API/v{version:apiVersion}/[area]/[controller]")]
    [ApiController]
    public class ImportController : CustomControllerBase
    {
        private readonly Lazy<IImportAppService> _importAppService;

        /// <summary>
        /// The <see cref="ImportController"/>'s constructor.
        /// </summary>
        /// <param name="importAppService">The interface surface of the <see cref="IImportAppService"/> registered service for distributed access across other services/classes.</param>
        public ImportController(Lazy<IImportAppService> importAppService)
        {
            _importAppService = importAppService ?? throw new ArgumentNullException(nameof(importAppService));
        }

        /// <summary>
        /// The endpoint for importing the Instagram Processed Data from SC.SocialObserver Analytics.
        /// </summary>
        /// <param name="processDate">The date of the processed data.</param>
        /// <returns>
        /// <list type="number">
        /// <item>
        /// <description>A List of InstagramProcessedDataViewModel objects type for the listed objects;</description>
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
        [ProducesResponseType(typeof(List<InstagramProcessedDataViewModel>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ImportInstagramProcessedDataAsync([FromRoute] DateTimeOffset processDate)
        {
            CheckFutureDate(nameof(processDate), processDate);

            List<InstagramProcessedDataViewModel> result = await _importAppService.Value.ImportInstagramProcessedDataAsync(processDate);

            return result != null ? Created($"{RequestRoute()}/{result.FirstOrDefault().Id}", result) : NoContent();
        }
    }
}
