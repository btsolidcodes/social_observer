using SC.SocialObserver.BaseLibraries.Domain.Interface;
using SC.SocialObserver.Dashboard.Domain.Entity;
using SC.SocialObserver.Dashboard.Domain.Interface.Repository;
using SC.SocialObserver.Dashboard.Domain.Interface.Service;
using SC.SocialObserver.Dashboard.Domain.Store;
using SC.SocialObserver.Dashboard.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.Dashboard.Domain.Service
{
    /// <inheritdoc cref="IInstagramProcessedDataService"/>
    public class InstagramProcessedDataService : CommonService, IInstagramProcessedDataService
    {
        private readonly Lazy<IInstagramProcessedDataRepository> _instagramProcessedDataRepository;

        private readonly Lazy<InstagramProcessedDataStore> _instagramProcessedDataStore;

        /// <summary>
        /// The <see cref="InstagramProcessedDataService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="instagramProcessedDataRepository">The interface surface of the <see cref="IInstagramProcessedDataRepository"/> registered service for distributed access across other services/classes.</param>
        /// <param name="instagramProcessedDataStore">The surface of the <see cref="InstagramProcessedDataStore"/> registered store for distributed access across other services/classes.</param>
        public InstagramProcessedDataService(Lazy<IBaseUnitOfWork> baseUnitOfWork, Lazy<IInstagramProcessedDataRepository> instagramProcessedDataRepository, Lazy<InstagramProcessedDataStore> instagramProcessedDataStore) : base(baseUnitOfWork)
        {
            _instagramProcessedDataRepository = instagramProcessedDataRepository ?? throw new ArgumentNullException(nameof(instagramProcessedDataRepository));

            _instagramProcessedDataStore = instagramProcessedDataStore ?? throw new ArgumentNullException(nameof(instagramProcessedDataStore));
        }

        /// <inheritdoc cref="IInstagramProcessedDataService.ListAsync(string, string, int?, DateTimeOffset?)"/>
        public Task<List<InstagramProcessedData>> ListAsync(string fullName, string profileName, int? interval, DateTimeOffset? processedDate)
        {
            List<InstagramProcessedData> result = _instagramProcessedDataStore.Value.InstagramProcessedData;

            if (!string.IsNullOrWhiteSpace(fullName))
                result = [.. result.Where(x => x.FullName.Contains(fullName, StringComparison.CurrentCultureIgnoreCase))];

            if (!string.IsNullOrWhiteSpace(profileName))
                result = [.. result.Where(x => x.ProfileName.Contains(profileName, StringComparison.CurrentCultureIgnoreCase))];

            if (interval.HasValue)
                result = [.. result.Where(x => x.Interval == interval.Value)];

            if (processedDate.HasValue)
                result = [.. result.Where(x => x.Timestamp.Date == processedDate.Value.Date)];

            if (result?.Count > 0)
                result = [.. result.OrderBy(x => x.FullName).ThenByDescending(x => x.Timestamp).ThenByDescending(x => x.Interval)];

            return Task.FromResult(result);
        }
    }
}
