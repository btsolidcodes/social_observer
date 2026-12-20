using SC.SocialObserver.Analytics.Domain.Interface.ExternalService;
using SC.SocialObserver.Analytics.Domain.Interface.Repository;
using SC.SocialObserver.Analytics.Domain.Interface.Service;
using SC.SocialObserver.Analytics.Domain.Properties;
using SC.SocialObserver.Analytics.Domain.Utils;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Domain.Service
{
    /// <inheritdoc cref="ICommonStructureService"/>
    public class CommonStructureService : CommonService, ICommonStructureService
    {
        private readonly Lazy<ICommonScraperProcessRepository> _commonScraperProcessRepository;
        private readonly Lazy<ISCSocialObserverScraperExternalService> _iSCSocialObserverScraperExternalService;
        private readonly Lazy<IScraperRunProcessRepository> _scraperRunProcessRepository;

        /// <summary>
        /// The <see cref="CommonStructureService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="commonScraperProcessRepository">The interface surface of the <see cref="ICommonScraperProcessRepository"/> registered service for distributed access across other services/classes.</param>
        /// <param name="iSCSocialObserverScraperExternalService">The interface surface of the <see cref="ISCSocialObserverScraperExternalService"/> registered service for distributed access across other services/classes.</param>
        /// <param name="scraperRunProcessRepository">The interface surface of the <see cref="IScraperRunProcessRepository"/> registered service for distributed access across other services/classes.</param>
        public CommonStructureService(Lazy<IBaseUnitOfWork> baseUnitOfWork,
            Lazy<ICommonScraperProcessRepository> commonScraperProcessRepository,
            Lazy<ISCSocialObserverScraperExternalService> iSCSocialObserverScraperExternalService,
            Lazy<IScraperRunProcessRepository> scraperRunProcessRepository) : base(baseUnitOfWork)
        {
            _commonScraperProcessRepository = commonScraperProcessRepository ?? throw new ArgumentNullException(nameof(commonScraperProcessRepository));
            _iSCSocialObserverScraperExternalService = iSCSocialObserverScraperExternalService ?? throw new ArgumentNullException(nameof(iSCSocialObserverScraperExternalService));
            _scraperRunProcessRepository = scraperRunProcessRepository ?? throw new ArgumentNullException(nameof(scraperRunProcessRepository));
        }

        /// <inheritdoc cref="ICommonStructureService.ImportScrapersAsync"/>
        public async Task<List<CommonScraperProcess>> ImportScrapersAsync()
        {
            List<CommonScraper> scrapersResult = await _iSCSocialObserverScraperExternalService.Value.ListScrapersAsync();

            List<CommonScraperProcess> dataModel = [..scrapersResult.Select(x => new CommonScraperProcess()
            {
                Title = x.Title,
                Name = x.Name,
                Created = x.Created,
                Status =x.Status,
                Id = x.Id
            })];

            List<CommonScraperProcess> existingScrapers = await _commonScraperProcessRepository.Value.ListAsync();

            dataModel = [.. dataModel.Where(x => !existingScrapers.Any(y => y.Id == x.Id))];

            if (dataModel?.Count > 0)
            {
                dataModel = [.. await _commonScraperProcessRepository.Value.AddRangeAsync(dataModel)];
                if (dataModel?.Count > 0)
                    await _baseUnitOfWork.Value.CommitAsync();
            }

            return dataModel;
        }

        /// <inheritdoc cref="ICommonStructureService.ListScrapersAsync"/>
        public async Task<List<CommonScraperProcess>> ListScrapersAsync(string title, string name)
        {
            List<Expression<Func<CommonScraperProcess, bool>>> predicate = [];

            if (!string.IsNullOrWhiteSpace(title))
                predicate.Add(x => x.Title.ToLower().Contains(title.ToLower()));

            if (!string.IsNullOrWhiteSpace(name))
                predicate.Add(x => x.Name.ToLower().Contains(name.ToLower()));

            List<CommonScraperProcess> result = await _commonScraperProcessRepository.Value.ListAsync(predicate);

            if (result?.Count > 0)
                result = [.. result.OrderBy(x => x.Title).ThenBy(x => x.Name).ThenByDescending(x => x.Created)];

            return result;
        }

        /// <inheritdoc cref="ICommonStructureService.ImportScraperRunsAsync(Guid)"/>
        public async Task<List<ScraperRunProcess>> ImportScraperRunsAsync(Guid scraperId)
        {
            await CheckIfCommonScraperProcessExists(scraperId);

            List<ScraperRun> runsResult = await _iSCSocialObserverScraperExternalService.Value.ListScraperRunsAsync(scraperId);

            List<ScraperRunProcess> dataModel = [..runsResult.Select(x => new ScraperRunProcess()
            {
                Created = x.Created,
                Id = x.Id,
                Processed=false,
                ScraperId=x.ScraperId,
                Status=x.Status,
                Timestamp = x.FinishedAt
            })];

            List<ScraperRunProcess> existingRuns = await _scraperRunProcessRepository.Value.ListAsync();

            dataModel = [.. dataModel.Where(x => !existingRuns.Any(y => y.Id == x.Id))];

            if (dataModel?.Count > 0)
            {
                dataModel = [.. await _scraperRunProcessRepository.Value.AddRangeAsync(dataModel)];
                if (dataModel?.Count > 0)
                    await _baseUnitOfWork.Value.CommitAsync();
            }

            return dataModel;
        }

        /// <inheritdoc cref="ICommonStructureService.ListScraperRunsAsync(Guid)"/>
        public async Task<List<ScraperRunProcess>> ListScraperRunsAsync(Guid scraperId)
        {
            return [.. (await _scraperRunProcessRepository.Value.ListAsync([x => x.ScraperId == scraperId])).OrderByDescending(x => x.Created)];
        }

        /// <summary>
        /// The method for checking if a given data model already exists in the database.
        /// </summary>
        /// <param name="scraperId">The id of the <see cref="CommonScraperProcess"/> to be found.</param>
        /// <returns>A <see cref="CommonScraperProcess"/> object for the result of the process.</returns>
        private async Task<CommonScraperProcess> CheckIfCommonScraperProcessExists(Guid scraperId)
        {
            CommonScraperProcess existingModel = await _commonScraperProcessRepository.Value.FindAsync(scraperId);

            if (existingModel == null)
                throw new KeyNotFoundException(string.Format(BusinessErrorMessages.ObjectIdNotFoundError, nameof(CommonScraperProcess), scraperId));

            return existingModel;
        }
    }
}
