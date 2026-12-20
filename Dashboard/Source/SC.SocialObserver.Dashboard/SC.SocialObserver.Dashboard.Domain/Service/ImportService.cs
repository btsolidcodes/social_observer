using SC.SocialObserver.BaseLibraries.Domain.Interface;
using SC.SocialObserver.Dashboard.Domain.Entity;
using SC.SocialObserver.Dashboard.Domain.Interface.ExternalService;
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
    /// <inheritdoc cref="IImportService"/>
    public class ImportService : CommonService, IImportService
    {
        private readonly Lazy<IInstagramProcessedDataRepository> _instagramProcessedDataRepository;
        private readonly Lazy<ISCSocialObserverAnalyticsExternalService> _iSCSocialObserverAnalyticsExternalService;

        private readonly Lazy<InstagramProcessedDataStore> _instagramProcessedDataStore;

        /// <summary>
        /// The <see cref="ImportService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="instagramProcessedDataRepository">The interface surface of the <see cref="IInstagramProcessedDataRepository"/> registered service for distributed access across other services/classes.</param>
        /// <param name="iSCSocialObserverAnalyticsExternalService">The interface surface of the <see cref="ISCSocialObserverAnalyticsExternalService"/> registered service for distributed access across other services/classes.</param>
        /// <param name="instagramProcessedDataStore">The surface of the <see cref="InstagramProcessedDataStore"/> registered store for distributed access across other services/classes.</param>
        public ImportService(Lazy<IBaseUnitOfWork> baseUnitOfWork, Lazy<IInstagramProcessedDataRepository> instagramProcessedDataRepository, Lazy<ISCSocialObserverAnalyticsExternalService> iSCSocialObserverAnalyticsExternalService, Lazy<InstagramProcessedDataStore> instagramProcessedDataStore) : base(baseUnitOfWork)
        {
            _instagramProcessedDataRepository = instagramProcessedDataRepository ?? throw new ArgumentNullException(nameof(instagramProcessedDataRepository));
            _iSCSocialObserverAnalyticsExternalService = iSCSocialObserverAnalyticsExternalService ?? throw new ArgumentNullException(nameof(iSCSocialObserverAnalyticsExternalService));

            _instagramProcessedDataStore = instagramProcessedDataStore ?? throw new ArgumentNullException(nameof(instagramProcessedDataStore));
        }

        /// <inheritdoc cref="IImportService.ImportInstagramProcessedDataAsync(DateTimeOffset)"/>
        public async Task<List<InstagramProcessedData>> ImportInstagramProcessedDataAsync(DateTimeOffset processDate)
        {
            List<InstagramProcessedData> dataModel = await _iSCSocialObserverAnalyticsExternalService.Value.ListInstagramProcessedDataAsync(processDate);
            List<InstagramProcessedData> existingDataModel = await _instagramProcessedDataRepository.Value.ListAsync([x => x.Timestamp.Date == processDate.Date]);
            dataModel = [.. dataModel.Where(x => !existingDataModel.Any(y => y.InputUrl == x.InputUrl))];

            if (dataModel?.Count > 0)
            {
                dataModel = [.. await _instagramProcessedDataRepository.Value.AddRangeAsync(dataModel)];

                if (dataModel?.Count > 0)
                    await _baseUnitOfWork.Value.CommitAsync();

                _instagramProcessedDataStore.Value.AddRange(dataModel);
            }

            return dataModel;
        }
    }
}
