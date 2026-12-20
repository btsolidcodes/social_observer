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
    /// <inheritdoc cref="IInstagramGroupedDataAppService"/>
    public class InstagramGroupedDataAppService : IInstagramGroupedDataAppService
    {
        private readonly Lazy<IInstagramGroupedDataService> _instagramGroupedDataService;

        /// <summary>
        /// The <see cref="InstagramGroupedDataAppService"/>'s constructor.
        /// </summary>
        /// <param name="instagramGroupedDataService">The interface surface of the <see cref="IInstagramGroupedDataService"/> registered service for distributed access across other services/classes.</param>
        public InstagramGroupedDataAppService(Lazy<IInstagramGroupedDataService> instagramGroupedDataService)
        {
            _instagramGroupedDataService = instagramGroupedDataService ?? throw new ArgumentNullException(nameof(instagramGroupedDataService));
        }

        /// <inheritdoc cref="IInstagramGroupedDataAppService.ImportInstagramProfilesDataAsync()"/>
        public async Task<List<InstagramProfileViewModel>> ImportInstagramProfilesDataAsync()
        {
            try
            {
                List<InstagramProfileScraperDataset> dataModel = await _instagramGroupedDataService.Value.ImportInstagramProfilesDataAsync();

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new InstagramProfileViewModel(x))] : null;
            }
            finally
            {
                _instagramGroupedDataService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IInstagramGroupedDataAppService.ImportInstagramDataAsync"/>
        public async Task<List<InstagramGroupedDataViewModel>> ImportInstagramDataAsync()
        {
            try
            {
                List<InstagramGroupedData> dataModel = await _instagramGroupedDataService.Value.ImportInstagramDataAsync();

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new InstagramGroupedDataViewModel(x))] : null;
            }
            finally
            {
                _instagramGroupedDataService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IInstagramGroupedDataAppService.ListAsync(string, string, int?)"/>
        public async Task<List<InstagramGroupedDataViewModel>> ListAsync(string fullName, string profileName, int? status)
        {
            try
            {
                List<InstagramGroupedData> dataModel = await _instagramGroupedDataService.Value.ListAsync(fullName, profileName, status);

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new InstagramGroupedDataViewModel(x))] : null;
            }
            finally
            {
                _instagramGroupedDataService.Value.Dispose();
            }
        }
    }
}
