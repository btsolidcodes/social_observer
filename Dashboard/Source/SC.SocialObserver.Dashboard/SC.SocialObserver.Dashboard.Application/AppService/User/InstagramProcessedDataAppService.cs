using SC.SocialObserver.Dashboard.Application.Interface.AppService.User;
using SC.SocialObserver.Dashboard.Application.Model.Admin.View;
using SC.SocialObserver.Dashboard.Domain.Entity;
using SC.SocialObserver.Dashboard.Domain.Interface.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.Dashboard.Application.AppService.User
{
    /// <inheritdoc cref="IInstagramProcessedDataAppService"/>
    public class InstagramProcessedDataAppService : IInstagramProcessedDataAppService
    {
        private readonly Lazy<IInstagramProcessedDataService> _instagramProcessedDataService;

        /// <summary>
        /// The <see cref="InstagramProcessedDataAppService"/>'s constructor.
        /// </summary>
        /// <param name="instagramProcessedDataService">The interface surface of the <see cref="IInstagramProcessedDataService"/> registered service for distributed access across other services/classes.</param>
        public InstagramProcessedDataAppService(Lazy<IInstagramProcessedDataService> instagramProcessedDataService)
        {
            _instagramProcessedDataService = instagramProcessedDataService ?? throw new ArgumentNullException(nameof(instagramProcessedDataService));
        }

        /// <inheritdoc cref="IInstagramProcessedDataAppService.ListAsync(string, string, int?, DateTimeOffset?)"/>
        public async Task<List<InstagramProcessedDataViewModel>> ListAsync(string fullName, string profileName, int? interval, DateTimeOffset? processedDate)
        {
            try
            {
                List<InstagramProcessedData> dataModel = await _instagramProcessedDataService.Value.ListAsync(fullName, profileName, interval, processedDate);

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new InstagramProcessedDataViewModel(x))] : null;
            }
            finally
            {
                _instagramProcessedDataService.Value.Dispose();
            }
        }
    }
}
