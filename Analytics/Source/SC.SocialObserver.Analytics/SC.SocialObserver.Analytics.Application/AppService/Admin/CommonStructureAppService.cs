using SC.SocialObserver.Analytics.Application.Interface.AppService.Admin;
using SC.SocialObserver.Analytics.Application.Model.Admin.View;
using SC.SocialObserver.Analytics.Domain.Interface.Service;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Application.AppService.Admin
{
    /// <inheritdoc cref="ICommonStructureAppService"/>
    public class CommonStructureAppService : ICommonStructureAppService
    {
        private readonly Lazy<ICommonStructureService> _commonStructureService;

        /// <summary>
        /// The <see cref="CommonStructureAppService"/>'s constructor.
        /// </summary>
        /// <param name="commonStructureService">The interface surface of the <see cref="ICommonStructureService"/> registered service for distributed access across other services/classes.</param>
        public CommonStructureAppService(Lazy<ICommonStructureService> commonStructureService)
        {
            _commonStructureService = commonStructureService ?? throw new ArgumentNullException(nameof(commonStructureService));
        }

        /// <inheritdoc cref="ICommonStructureAppService.ImportScrapersAsync"/>
        public async Task<List<CommonScraperProcessViewModel>> ImportScrapersAsync()
        {
            try
            {
                List<CommonScraperProcess> dataModel = await _commonStructureService.Value.ImportScrapersAsync();

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new CommonScraperProcessViewModel(x))] : null;
            }
            finally
            {
                _commonStructureService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="ICommonStructureAppService.ListScrapersAsync(string, string)"/>
        public async Task<List<CommonScraperProcessViewModel>> ListScrapersAsync(string title, string name)
        {
            try
            {
                List<CommonScraperProcess> dataModel = await _commonStructureService.Value.ListScrapersAsync(title, name);

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new CommonScraperProcessViewModel(x))] : null;
            }
            finally
            {
                _commonStructureService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="ICommonStructureAppService.ImportScraperRunsAsync(Guid)"/>
        public async Task<List<ScraperRunProcessViewModel>> ImportScraperRunsAsync(Guid scraperId)
        {
            try
            {
                List<ScraperRunProcess> dataModel = await _commonStructureService.Value.ImportScraperRunsAsync(scraperId);

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new ScraperRunProcessViewModel(x))] : null;
            }
            finally
            {
                _commonStructureService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="ICommonStructureAppService.ListScraperRunsAsync(Guid)"/>
        public async Task<List<ScraperRunProcessViewModel>> ListScraperRunsAsync(Guid scraperId)
        {
            try
            {
                List<ScraperRunProcess> dataModel = await _commonStructureService.Value.ListScraperRunsAsync(scraperId);

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new ScraperRunProcessViewModel(x))] : null;
            }
            finally
            {
                _commonStructureService.Value.Dispose();
            }
        }
    }
}
