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
    /// <inheritdoc cref="IInstagramIndexAppService"/>
    public class InstagramIndexAppService : IInstagramIndexAppService
    {
        private readonly Lazy<IInstagramIndexService> _instagramIndexService;

        /// <summary>
        /// The <see cref="InstagramIndexAppService"/>'s constructor.
        /// </summary>
        /// <param name="instagramIndexService">The interface surface of the <see cref="IInstagramIndexService"/> registered service for distributed access across other services/classes.</param>
        public InstagramIndexAppService(Lazy<IInstagramIndexService> instagramIndexService)
        {
            _instagramIndexService = instagramIndexService ?? throw new ArgumentNullException(nameof(instagramIndexService));
        }

        /// <inheritdoc cref="IInstagramIndexAppService.ProcessByDateAsync(DateTimeOffset)"/>
        public async Task<List<InstagramIndexViewModel>> ProcessByDateAsync(DateTimeOffset processDate)
        {
            try
            {
                List<InstagramIndex> dataModel = await _instagramIndexService.Value.ProcessByDateAsync(processDate);

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new InstagramIndexViewModel(x))] : null;
            }
            finally
            {
                _instagramIndexService.Value.Dispose();
            }
        }

        /// <inheritdoc cref="IInstagramIndexAppService.ListAsync(DateTimeOffset)"/>
        public async Task<List<InstagramIndexViewModel>> ListAsync(DateTimeOffset processDate)
        {
            try
            {
                List<InstagramIndex> dataModel = await _instagramIndexService.Value.ListAsync(processDate);

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new InstagramIndexViewModel(x))] : null;
            }
            finally
            {
                _instagramIndexService.Value.Dispose();
            }
        }
    }
}
