using SC.SocialObserver.Analytics.Domain.Interface.Repository;
using SC.SocialObserver.Analytics.Domain.Interface.Service;
using SC.SocialObserver.Analytics.Domain.Utils;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Domain.Service
{
    /// <inheritdoc cref="IInstagramIndexService"/>
    public class InstagramIndexService : CommonService, IInstagramIndexService
    {
        private readonly Lazy<IInstagramGroupedDataRepository> _instagramGroupedDataRepository;
        private readonly Lazy<IInstagramIndexRepository> _instagramIndexRepository;

        /// <summary>
        /// The <see cref="InstagramIndexService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="instagramGroupedDataRepository">The interface surface of the <see cref="IInstagramGroupedDataRepository"/> registered service for distributed access across other services/classes.</param>
        /// <param name="instagramIndexRepository">The interface surface of the <see cref="IInstagramIndexRepository"/> registered service for distributed access across other services/classes.</param>
        public InstagramIndexService(Lazy<IBaseUnitOfWork> baseUnitOfWork, Lazy<IInstagramGroupedDataRepository> instagramGroupedDataRepository, Lazy<IInstagramIndexRepository> instagramIndexRepository) : base(baseUnitOfWork)
        {
            _instagramGroupedDataRepository = instagramGroupedDataRepository ?? throw new ArgumentNullException(nameof(instagramGroupedDataRepository));
            _instagramIndexRepository = instagramIndexRepository ?? throw new ArgumentNullException(nameof(instagramIndexRepository));
        }

        /// <inheritdoc cref="IInstagramIndexService.ProcessByDateAsync(DateTimeOffset)"/>
        public async Task<List<InstagramIndex>> ProcessByDateAsync(DateTimeOffset processDate)
        {
            List<InstagramGroupedData> instagramGroupedData = await _instagramGroupedDataRepository.Value.ListAsync([x => x.Timestamp.Date == processDate.Date && x.InstagramRunId != null]);
            if (instagramGroupedData?.Count > 0)
            {
                List<ScraperRunProcess> instagramProfileScraperRuns = [.. instagramGroupedData.Select(x => x.InstagramProfileRun).Where(x => !x.Processed && x.Timestamp.Date == processDate.Date).Distinct()];
                if (instagramProfileScraperRuns?.Count > 0)
                {
                    List<ScraperRunProcess> instagramScraperRuns = [.. instagramGroupedData.Select(x => x.InstagramRun).Where(x => !x.Processed && x.Timestamp.Date == processDate.Date).Distinct()];
                    if (instagramScraperRuns?.Count > 0)
                    {
                        List<InstagramIndex> dataModel = [..instagramGroupedData.Select(x => new InstagramIndex()
                        {
                            Comments = x.Comments,
                            Created = DateTimeOffset.Now,
                            Followers = x.Followers,
                            FullName =x.FullName,
                            InputUrl = x.InputUrl,
                            Interval =x.Interval,
                            Likes = x.Likes,
                            Play =x.Play,
                            Posts =x.Posts,
                            ProfileName=x.ProfileName,
                            Status = (int)BaseStatus.EnumStatus.Active,
                            Timestamp = x.Timestamp,
                            InstagramGroupedData = x
                        })];

                        for (int i = 0; i < dataModel.Count; i++)
                        {
                            dataModel[i].Eₐ = CalculateAdjustedEngagement(dataModel[i]);
                            dataModel[i].TAₐ = CalculateAdjustedAudience(dataModel[i]);
                            dataModel[i].TF = CalculateFrequencyRate(dataModel[i]);
                        }

                        for (int i = 0; i < dataModel.Count; i++)
                        {
                            dataModel[i].TFⁿ = CalculateNormalizedFrequencyRate(dataModel, dataModel[i]);
                            dataModel[i].I = CalculateRelativeEngagement(dataModel, dataModel[i]);
                            dataModel[i].SCSocialObserverᵖ = CalculatePartialSCSocialObserverIndex(dataModel[i]);
                        }

                        for (int i = 0; i < instagramProfileScraperRuns.Count; i++)
                            instagramProfileScraperRuns[i].Processed = true;

                        for (int i = 0; i < instagramScraperRuns.Count; i++)
                            instagramScraperRuns[i].Processed = true;

                        dataModel = [.. await _instagramIndexRepository.Value.AddRangeAsync(dataModel)];

                        if (dataModel?.Count > 0)
                            await _baseUnitOfWork.Value.CommitAsync();

                        return dataModel;
                    }
                }
            }

            return null;
        }

        /// <inheritdoc cref="IInstagramIndexService.ListAsync(DateTimeOffset)"/>
        public async Task<List<InstagramIndex>> ListAsync(DateTimeOffset processDate)
        {
            List<InstagramIndex> result = await _instagramIndexRepository.Value.ListAsync([x => x.Timestamp.Date == processDate.Date && x.Status == (int)BaseStatus.EnumStatus.Active]);

            if (result?.Count > 0)
                result = [.. result.OrderBy(x => x.FullName).ThenByDescending(x => x.Timestamp).ThenByDescending(x => x.Interval)];

            return result;
        }

        /// <summary>
        /// The method that calculates the Adjusted Engagement.
        /// </summary>
        /// <param name="item">The idem for which the calculation is being done.</param>
        /// <returns>A <see cref="decimal"/> value for the result of the index.</returns>
        private decimal CalculateAdjustedEngagement(InstagramIndex item)
        {
            decimal commentsFactor = item.Comments * 5M;
            decimal likesFactor = item.Likes * 4M;
            decimal playFactor = item.Play * 0.2M;

            decimal index = (commentsFactor + likesFactor + playFactor) / 1000M;

            return Math.Round(index, 10);
        }

        /// <summary>
        /// The method that calculates the Adjusted Audience.
        /// </summary>
        /// <param name="item">The idem for which the calculation is being done.</param>
        /// <returns>A <see cref="decimal"/> value for the result of the index.</returns>
        private decimal CalculateAdjustedAudience(InstagramIndex item)
        {
            decimal followersFactor = item.Followers / 12001799M;
            decimal firstConstantFactor = 134600000M / 216000000M;

            decimal index = followersFactor * firstConstantFactor * 1000;

            return Math.Round(index, 10);
        }

        /// <summary>
        /// The method that calculates the Frequency Rate.
        /// </summary>
        /// <param name="item">The idem for which the calculation is being done.</param>
        /// <returns>A <see cref="decimal"/> value for the result of the index.</returns>
        private decimal CalculateFrequencyRate(InstagramIndex item)
        {
            decimal index = (decimal)item.Posts / item.Interval;

            return Math.Round(index, 10);
        }

        /// <summary>
        /// The method that calculates the Normalized Frequency Rate.
        /// </summary>
        /// <param name="allItems">The list of all items that will be used as reference.</param>
        /// <param name="item">The idem for which the calculation is being done.</param>
        /// <returns>A <see cref="decimal"/> value for the result of the index.</returns>
        private decimal CalculateNormalizedFrequencyRate(List<InstagramIndex> allItems, InstagramIndex item)
        {
            allItems = [.. allItems.Where(x => x.Interval == item.Interval && x.Timestamp == item.Timestamp)];

            decimal frequencyRateSum = allItems.Sum(x => x.TF);
            decimal frequencyRateAverage = frequencyRateSum / allItems.Count;

            decimal index = item.TF / frequencyRateAverage;

            return Math.Round(index, 10);
        }

        /// <summary>
        /// The method that calculates the Relative Engagement.
        /// </summary>
        /// <param name="allItems">The list of all items that will be used as reference.</param>
        /// <param name="item">The idem for which the calculation is being done.</param>
        /// <returns>A <see cref="decimal"/> value for the result of the index.</returns>
        private decimal CalculateRelativeEngagement(List<InstagramIndex> allItems, InstagramIndex item)
        {
            allItems = [.. allItems.Where(x => x.Interval == item.Interval && x.Timestamp == item.Timestamp)];

            decimal engagementFollowersFactor = 0.7M * (item.Eₐ / item.Followers);
            decimal likesCommentsFactor = 0.3M * (item.Likes + item.Comments);
            decimal likesCommentsSum = allItems.Sum(x => x.Likes) + allItems.Sum(x => x.Comments);

            decimal index = engagementFollowersFactor + (likesCommentsFactor / likesCommentsSum);

            return Math.Round(index, 10);
        }

        /// <summary>
        /// The method that calculates the Partial SC.SocialObserver Index.
        /// </summary>
        /// <param name="item">The idem for which the calculation is being done.</param>
        /// <returns>A <see cref="decimal"/> value for the result of the index.</returns>
        private decimal CalculatePartialSCSocialObserverIndex(InstagramIndex item)
        {
            decimal audienceFactor = item.TAₐ;
            decimal relativeEngagementFactor = item.Eₐ * item.I;
            decimal frequenceRateFactor = 0.5M * item.TFⁿ;

            decimal index = audienceFactor + relativeEngagementFactor + frequenceRateFactor;

            return Math.Round(index, 10);
        }
    }
}
