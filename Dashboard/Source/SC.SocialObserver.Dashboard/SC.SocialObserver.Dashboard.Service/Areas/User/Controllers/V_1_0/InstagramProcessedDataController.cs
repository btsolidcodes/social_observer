using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSwag.Annotations;
using SC.SocialObserver.BaseLibraries.Service.Utils;
using SC.SocialObserver.Dashboard.Application.Interface.AppService.User;
using SC.SocialObserver.Dashboard.Application.Interface.Validator.User;
using SC.SocialObserver.Dashboard.Application.Model.Admin.View;
using SC.SocialObserver.Dashboard.Service.Utils;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SC.SocialObserver.Dashboard.Service.Areas.User.Controllers.V_1_0
{
    /// <summary>
    /// The controller for users operations regarding the application' Instagram Processed Data.
    /// </summary>
    [Authorize(Policy = UserPolicy)]
    [Area("User")]
    [OpenApiTag("User - Instagram Processed Data")]
    [ApiVersion("1.0", Deprecated = false)]
    [Route("API/v{version:apiVersion}/[area]/[controller]")]
    [ApiController]
    public class InstagramProcessedDataController : CustomControllerBase
    {
        private readonly Lazy<IInstagramProcessedDataAppService> _instagramProcessedDataAppService;
        private readonly Lazy<IListInstagramProcessedDataValidator> _listInstagramProcessedDataValidator;

        /// <summary>
        /// The <see cref="InstagramProcessedDataController"/>'s constructor.
        /// </summary>
        /// <param name="instagramProcessedDataAppService">The interface surface of the <see cref="IInstagramProcessedDataAppService"/> registered service for distributed access across other services/classes.</param>
        /// <param name="listInstagramProcessedDataValidator">The interface surface of the <see cref="IListInstagramProcessedDataValidator"/> registered service for distributed access across other services/classes.</param>
        public InstagramProcessedDataController(Lazy<IInstagramProcessedDataAppService> instagramProcessedDataAppService, Lazy<IListInstagramProcessedDataValidator> listInstagramProcessedDataValidator)
        {
            _instagramProcessedDataAppService = instagramProcessedDataAppService ?? throw new ArgumentNullException(nameof(instagramProcessedDataAppService));
            _listInstagramProcessedDataValidator = listInstagramProcessedDataValidator ?? throw new ArgumentNullException(nameof(listInstagramProcessedDataValidator));
        }

        /// <summary>
        /// The endpoint for listing the Instagram Processed Data filtered by full name, profile name, interval, and/or processed date.
        /// </summary>
        /// <param name="fullName">The full name of the profiler's owner.</param>
        /// <param name="profileName">The profile name.</param>
        /// <param name="interval">The interval of the data that will be listed:
        /// <list type="bullet">
        /// <item>
        /// <description>5: Five days;</description>
        /// </item>
        /// <item>
        /// <description>10: Ten days;</description>
        /// </item>
        /// <item>
        /// <description>15: Fifteen days;</description>
        /// </item>
        /// <item>
        /// <description>30: Thirty days (01 month);</description>
        /// </item>
        /// <item>
        /// <description>45: Forty-five days;</description>
        /// </item>
        /// <item>
        /// <description>60: Sixty days;</description>
        /// </item>
        /// <item>
        /// <description>90: Ninety days;</description>
        /// </item>
        /// <item>
        /// <description>120: One hundred and twenty days (02 months);</description>
        /// </item>
        /// <item>
        /// <description>180: One hundred and eighty days (06 months);</description>
        /// </item>
        /// <item>
        /// <description>365: Three hundred and sixty-five days (01 year).</description>
        /// </item>
        /// </list>
        /// </param>
        /// <param name="processedDate">The date of the processed data.</param>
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
        [HttpGet]
        [ProducesResponseType(typeof(List<InstagramProcessedDataViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BaseErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ListAsync([FromQuery] string fullName, [FromQuery] string profileName, [FromQuery] int? interval, [FromQuery] DateTimeOffset? processedDate)
        {
            if (!_listInstagramProcessedDataValidator.Value.Validate(interval, processedDate, out ValidationErrors))
                return UnprocessableEntity(new BaseErrorResponse(ValidationErrors));

            List<InstagramProcessedDataViewModel> result = await _instagramProcessedDataAppService.Value.ListAsync(fullName, profileName, interval, processedDate);

            return result?.Count > 0 ? Ok(result) : NoContent();
        }
    }
}
