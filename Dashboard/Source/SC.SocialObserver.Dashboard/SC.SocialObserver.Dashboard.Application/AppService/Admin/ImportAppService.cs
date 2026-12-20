using SC.SocialObserver.Dashboard.Application.Interface.AppService.Admin;
using SC.SocialObserver.Dashboard.Application.Model.Admin.View;
using SC.SocialObserver.Dashboard.Domain.Entity;
using SC.SocialObserver.Dashboard.Domain.Interface.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.Dashboard.Application.AppService.Admin
{
    /// <inheritdoc cref="IImportAppService"/>
    public class ImportAppService : IImportAppService
    {
        private readonly Lazy<IImportService> _importService;

        /// <summary>
        /// The <see cref="ImportAppService"/>'s constructor.
        /// </summary>
        /// <param name="importService">The interface surface of the <see cref="IImportService"/> registered service for distributed access across other services/classes.</param>
        public ImportAppService(Lazy<IImportService> importService)
        {
            _importService = importService ?? throw new ArgumentNullException(nameof(importService));
        }

        /// <inheritdoc cref="IImportAppService.ImportInstagramProcessedDataAsync(DateTimeOffset)"/>
        public async Task<List<InstagramProcessedDataViewModel>> ImportInstagramProcessedDataAsync(DateTimeOffset processDate)
        {
            try
            {
                List<InstagramProcessedData> dataModel = await _importService.Value.ImportInstagramProcessedDataAsync(processDate);

                return dataModel?.Count > 0 ? [.. dataModel.Select(x => new InstagramProcessedDataViewModel(x))] : null;
            }
            finally
            {
                _importService.Value.Dispose();
            }
        }
    }
}
