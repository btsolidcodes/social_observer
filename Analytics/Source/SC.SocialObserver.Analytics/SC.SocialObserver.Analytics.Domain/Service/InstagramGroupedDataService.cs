using SC.SocialObserver.Analytics.Domain.Interface.ExternalService;
using SC.SocialObserver.Analytics.Domain.Interface.Repository;
using SC.SocialObserver.Analytics.Domain.Interface.Service;
using SC.SocialObserver.Analytics.Domain.Properties;
using SC.SocialObserver.Analytics.Domain.Utils;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Domain.Service
{
    /// <inheritdoc cref="IInstagramGroupedDataService"/>
    public class InstagramGroupedDataService : CommonService, IInstagramGroupedDataService
    {
        private readonly Lazy<ICommonScraperProcessRepository> _commonScraperProcessRepository;
        private readonly Lazy<IInstagramGroupedDataRepository> _instagramGroupedDataRepository;
        private readonly Lazy<ISCSocialObserverScraperExternalService> _iSCSocialObserverScraperExternalService;
        private readonly Lazy<IScraperRunProcessRepository> _scraperRunProcessRepository;

        /// <summary>
        /// The <see cref="InstagramGroupedDataService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="commonScraperProcessRepository">The interface surface of the <see cref="ICommonScraperProcessRepository"/> registered service for distributed access across other services/classes.</param>
        /// <param name="instagramGroupedDataRepository">The interface surface of the <see cref="IInstagramGroupedDataRepository"/> registered service for distributed access across other services/classes.</param>
        /// <param name="iSCSocialObserverScraperExternalService">The interface surface of the <see cref="ISCSocialObserverScraperExternalService"/> registered service for distributed access across other services/classes.</param>
        /// <param name="scraperRunProcessRepository">The interface surface of the <see cref="IScraperRunProcessRepository"/> registered service for distributed access across other services/classes.</param>
        public InstagramGroupedDataService(Lazy<IBaseUnitOfWork> baseUnitOfWork,
            Lazy<ICommonScraperProcessRepository> commonScraperProcessRepository,
            Lazy<IInstagramGroupedDataRepository> instagramGroupedDataRepository,
            Lazy<ISCSocialObserverScraperExternalService> iSCSocialObserverScraperExternalService,
            Lazy<IScraperRunProcessRepository> scraperRunProcessRepository) : base(baseUnitOfWork)
        {
            _commonScraperProcessRepository = commonScraperProcessRepository ?? throw new ArgumentNullException(nameof(commonScraperProcessRepository));
            _instagramGroupedDataRepository = instagramGroupedDataRepository ?? throw new ArgumentNullException(nameof(instagramGroupedDataRepository));
            _iSCSocialObserverScraperExternalService = iSCSocialObserverScraperExternalService ?? throw new ArgumentNullException(nameof(iSCSocialObserverScraperExternalService));
            _scraperRunProcessRepository = scraperRunProcessRepository ?? throw new ArgumentNullException(nameof(scraperRunProcessRepository));
        }

        /// <inheritdoc cref="IInstagramGroupedDataService.ImportInstagramProfilesDataAsync()"/>
        public async Task<List<InstagramProfileScraperDataset>> ImportInstagramProfilesDataAsync()
        {
            List<CommonScraperProcess> existingScrapers = await CheckForExistingScrapers(Enum.GetName(DatasetType.EnumDatasetType.Instagram_Profile_Scraper).ToLower().Replace('_', '-'));

            List<InstagramProfileScraperDataset> scraperResult = [];

            foreach (var scraperItem in existingScrapers)
            {
                List<ScraperRunProcess> existingRuns = await CheckForExistingRuns(scraperItem.Id);

                for (int i = 0; i < existingRuns.Count; i++)
                {
                    List<InstagramProfileScraperDataset> partialResult = await _iSCSocialObserverScraperExternalService.Value.ListAllInstagramProfilesDataAsync(existingRuns[i].Id);
                    if (partialResult?.Count > 0)
                    {
                        scraperResult.AddRange(partialResult);
                        existingRuns[i].Imported = true;
                    }
                }
            }

            List<InstagramGroupedData> dataModel = [];

            foreach (InstagramProfileScraperDataset item in scraperResult)
            {
                foreach (int interval in Enum.GetValues(typeof(IndexInterval.EnumIndexInterval)))
                {
                    InstagramGroupedData newItem = new()
                    {
                        Created = item.Created,
                        Followers = item.FollowersCount.Value,
                        FullName = item.FullName,
                        InputUrl = item.InputUrl,
                        ProfileName = item.UserName,
                        Status = item.Status,
                        Timestamp = item.Timestamp,
                        InstagramProfileRunId = item.RunId
                    };
                    SetIntervalItem(ref newItem, interval);
                    dataModel.Add(newItem);
                }
            }

            dataModel = [.. await _instagramGroupedDataRepository.Value.AddRangeAsync(dataModel)];

            if (dataModel?.Count > 0)
            {
                await _baseUnitOfWork.Value.CommitAsync();
                return scraperResult;
            }

            return null;
        }

        /// <inheritdoc cref="IInstagramGroupedDataService.ImportInstagramDataAsync"/>
        public async Task<List<InstagramGroupedData>> ImportInstagramDataAsync()
        {
            List<CommonScraperProcess> existingScrapers = await CheckForExistingScrapers(Enum.GetName(DatasetType.EnumDatasetType.Instagram_Scraper).ToLower().Replace('_', '-'));

            List<InstagramScraperDataset> fullResult = [];

            foreach (var scraperItem in existingScrapers)
            {
                List<ScraperRunProcess> existingRuns = await CheckForExistingRuns(scraperItem.Id);

                for (int i = 0; i < existingRuns.Count; i++)
                {
                    List<InstagramScraperDataset> partialResult = await _iSCSocialObserverScraperExternalService.Value.ListAllInstagramDataAsync(existingRuns[i]);
                    if (partialResult?.Count > 0)
                    {
                        fullResult.AddRange(partialResult);
                        existingRuns[i].Imported = true;
                    }
                }
            }

            List<InstagramGroupedData> existingInstagramGroupedData = await _instagramGroupedDataRepository.Value.ListAsync();
            IEnumerable<IGrouping<string, InstagramScraperDataset>> groupedFullResult = fullResult.OrderBy(x => x.Timestamp).GroupBy(x => x.InputUrl);
            List<string> availableProfiles = [.. groupedFullResult.Select(x => x.Key)];
            List<DateTime> availableDates = [.. existingInstagramGroupedData.Select(x => x.Timestamp.Date).Distinct().OrderBy(x => x)];

            List<InstagramGroupedData> groupedDataResult = [];

            foreach (var inputUrl in availableProfiles)
            {
                foreach (var timestamp in availableDates)
                {
                    List<InstagramGroupedData> filteredExistingGroupedData = [.. existingInstagramGroupedData.Where(x => x.InputUrl == inputUrl && x.Timestamp.Date == timestamp.Date).OrderBy(x => x.Timestamp).ThenBy(x => x.Start)];

                    if (filteredExistingGroupedData?.Count > 0)
                    {
                        IGrouping<string, InstagramScraperDataset> filteredItems = groupedFullResult.Where(x => x.Key == inputUrl).FirstOrDefault();

                        CalculateFilteredGroupedData(filteredItems, ref filteredExistingGroupedData);
                        groupedDataResult.AddRange(filteredExistingGroupedData);
                    }
                }
            }

            if (groupedDataResult?.Count > 0)
            {
                groupedDataResult = [.. _instagramGroupedDataRepository.Value.UpdateRange(groupedDataResult)];
                await _baseUnitOfWork.Value.CommitAsync();
            }

            return groupedDataResult;
        }

        /// <summary>
        /// The method for checking if the scrapers of a given name exist.
        /// </summary>
        /// <param name="name">The name of the scrapers.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="CommonScraperProcess"/> for the result of the process.</returns>
        private async Task<List<CommonScraperProcess>> CheckForExistingScrapers(string name)
        {
            List<CommonScraperProcess> existingScrapers = await _commonScraperProcessRepository.Value.ListAsync([x => x.Name.ToLower().Equals(name)]);

            if (existingScrapers?.Count > 0)
                return existingScrapers;

            throw new Exception(BusinessErrorMessages.MissingScrapersForImportingDataset);
        }

        /// <summary>
        /// The method for checking if the runs of a given scraper exist.
        /// </summary>
        /// <param name="scraperId">The id of the scraper that owns the runs.</param>
        /// <returns>A <see cref="List{T}"/> of <see cref="ScraperRunProcess"/> for the result of the process.</returns>
        private async Task<List<ScraperRunProcess>> CheckForExistingRuns(Guid scraperId)
        {
            List<ScraperRunProcess> existingRuns = await _scraperRunProcessRepository.Value.ListAsync([x => x.ScraperId == scraperId && x.Imported == false]);

            if (existingRuns?.Count > 0)
                return existingRuns;

            throw new Exception(BusinessErrorMessages.MissingRunsForImportingDataset);
        }

        /// <summary>
        /// The method that sets the <see cref="InstagramGroupedData"/> object for each interval.
        /// </summary>
        /// <param name="dataModel">The object that is used as reference.</param>
        /// <param name="days">The amount of days of the interval.</param>
        /// <returns>A <see cref="InstagramGroupedData"/> for the result of the process.</returns>
        private InstagramGroupedData SetIntervalItem(ref InstagramGroupedData dataModel, int days)
        {
            dataModel.Start = dataModel.Timestamp.AddDays(-days).Date;
            dataModel.End = dataModel.Timestamp.Date;

            return dataModel;
        }

        /// <summary>
        /// The method that calculates the grouped data for an existing grouped data using the complete data that is available.
        /// </summary>
        /// <param name="instagramFullItems">The complete data for the grouped data.</param>
        /// <param name="existingGroupedData">The existing grouped data.</param>
        /// <param name="lastGroupedDataItem">The last grouped data item to be added to the new one.</param>
        private void CalculateFilteredGroupedData(IGrouping<string, InstagramScraperDataset> instagramFullItems, ref List<InstagramGroupedData> existingGroupedData)
        {
            List<InstagramScraperDataset> instagramItems = [.. instagramFullItems];

            for (int i = 0; i < existingGroupedData.Count; i++)
            {
                DateTime startingDate = existingGroupedData[i].Start.Date;
                DateTime endingDate = existingGroupedData[i].End.Date;
                DateTimeOffset timestamp = existingGroupedData[i].Timestamp.Date;
                List<InstagramScraperDataset> dateFilteredItems = [.. instagramItems.Where(x => x.Timestamp.Date <= timestamp.Date)];

                if (dateFilteredItems?.Count > 0)
                {
                    existingGroupedData[i].Comments = dateFilteredItems.Where(x => x.FullObjectStructured?.CommentsCount != null && x.Timestamp.Date > startingDate && x.Timestamp.Date <= endingDate).Sum(x => x.FullObjectStructured.CommentsCount.Value);
                    existingGroupedData[i].Likes = dateFilteredItems.Where(x => x.FullObjectStructured?.LikesCount != null && x.Timestamp.Date > startingDate && x.Timestamp.Date <= endingDate).Sum(x => x.FullObjectStructured.LikesCount.Value);
                    existingGroupedData[i].Play = dateFilteredItems.Where(x => x.FullObjectStructured?.VideoPlayCount != null && x.Timestamp.Date > startingDate && x.Timestamp.Date <= endingDate).Sum(x => x.FullObjectStructured.VideoPlayCount.Value);
                    existingGroupedData[i].Posts = dateFilteredItems.Where(x => x.Timestamp.Date > startingDate && x.Timestamp.Date <= endingDate).Count();
                    existingGroupedData[i].Modified = DateTimeOffset.Now;

                    List<ScraperRun> runs = [.. dateFilteredItems.Select(x => x.Run)];
                    ScraperRun run = runs.FirstOrDefault(x => x.FinishedAt.Date == timestamp.Date);

                    existingGroupedData[i].InstagramRunId = run.Id;
                }
            }
        }

        /// <inheritdoc cref="IInstagramGroupedDataService.ListAsync(string, string, int?)"/>
        public async Task<List<InstagramGroupedData>> ListAsync(string fullName, string profileName, int? status)
        {
            List<Expression<Func<InstagramGroupedData, bool>>> predicate = [];

            if (!string.IsNullOrWhiteSpace(fullName))
                predicate.Add(x => x.FullName.ToLower().Contains(fullName.ToLower()));

            if (!string.IsNullOrWhiteSpace(profileName))
                predicate.Add(x => x.ProfileName.ToLower().Contains(profileName.ToLower()));

            if (status.HasValue)
                predicate.Add(x => x.Status == status.Value);

            List<InstagramGroupedData> result = await _instagramGroupedDataRepository.Value.ListAsync(predicate);

            if (result?.Count > 0)
            {
                result = [.. result.OrderBy(x => x.ProfileName).ThenByDescending(x => x.Timestamp).ThenBy(x => x.Interval)];

                return result;
            }

            return null;
        }
    }
}
