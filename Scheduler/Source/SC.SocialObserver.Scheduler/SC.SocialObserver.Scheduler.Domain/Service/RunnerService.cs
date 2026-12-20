using Microsoft.Extensions.Configuration;
﻿using Newtonsoft.Json.Linq;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using SC.SocialObserver.Scheduler.Domain.Entity;
using SC.SocialObserver.Scheduler.Domain.Enumerator;
using SC.SocialObserver.Scheduler.Domain.Interface.ExternalService;
using SC.SocialObserver.Scheduler.Domain.Interface.Repository;
using SC.SocialObserver.Scheduler.Domain.Interface.Service;
using SC.SocialObserver.Scheduler.Domain.Properties;
using SC.SocialObserver.Scheduler.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Domain.Service
{
    /// <inheritdoc cref="IRunnerService"/>
    public class RunnerService : CommonService, IRunnerService
    {
        private readonly Lazy<IProcessRunRepository> _processRunRepository;
        private readonly Lazy<ISCSocialObserverAnalyticsExternalService> _iSCSocialObserverAnalyticsExternalService;
        private readonly Lazy<ISCSocialObserverScraperExternalService> _iSCSocialObserverScraperExternalService;

        private bool IsAnalyticsInstagramProfileDataAvailable = false;
        private bool IsAnalyticsInstagramDataAvailable = false;
        private bool IsAnalyticsInstagramGroupedProfileDataAvailable = false;
        private bool IsAnalyticsInstagramGroupedPostDataAvailable = false;
        private bool ScraperRunsImported = false;

        /// <summary>
        /// The <see cref="RunnerService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="processRunRepository">The interface surface of the <see cref="IProcessRunRepository"/> registered service for distributed access across other services/classes.</param>
        /// <param name="iSCSocialObserverAnalyticsExternalService">The interface surface of the <see cref="ISCSocialObserverAnalyticsExternalService"/> registered service for distributed access across other services/classes.</param>
        /// <param name="iSCSocialObserverScraperExternalService">The interface surface of the <see cref="ISCSocialObserverScraperExternalService"/> registered service for distributed access across other services/classes.</param>
        /// <param name="configuration">The scheduler application configuration.</param>
        public RunnerService(Lazy<IBaseUnitOfWork> baseUnitOfWork, Lazy<IProcessRunRepository> processRunRepository, Lazy<ISCSocialObserverAnalyticsExternalService> iSCSocialObserverAnalyticsExternalService, Lazy<ISCSocialObserverScraperExternalService> iSCSocialObserverScraperExternalService, IConfiguration configuration) : base(baseUnitOfWork, configuration)
        {
            _processRunRepository = processRunRepository ?? throw new ArgumentNullException(nameof(processRunRepository));
            _iSCSocialObserverAnalyticsExternalService = iSCSocialObserverAnalyticsExternalService ?? throw new ArgumentNullException(nameof(iSCSocialObserverAnalyticsExternalService));
            _iSCSocialObserverScraperExternalService = iSCSocialObserverScraperExternalService ?? throw new ArgumentNullException(nameof(iSCSocialObserverScraperExternalService));
        }

        /// <inheritdoc cref="IRunnerService.RunSCSocialObserverInstagramProcesses(DateTime)"/>
        public async Task RunSCSocialObserverInstagramProcesses(DateTime dateTime)
        {
            await SendAlert(BusinessInfoMessages.InstagramProcessStarted);

            await RunSCSocialObserverScraperProcesses(dateTime);

            if (IsAnalyticsInstagramProfileDataAvailable && IsAnalyticsInstagramDataAvailable)
                await RunSCSocialObserverAnalyticsProcesses(dateTime);

            await SendAlert(BusinessInfoMessages.InstagramProcessEnded);
        }

        /// <summary>
        /// The method that executes the SC.SocialObserver Scraper part of the processes.
        /// </summary>
        /// <param name="dateTime">The given date.</param>
        /// <returns>A <see cref="Task{TResult}"/> for the completion of the process.</returns>
        private async Task RunSCSocialObserverScraperProcesses(DateTime dateTime)
        {
            try
            {
                await CheckIfDateIsProcessedAsync(dateTime, (int)ProcessType.EnumProcessTypes.SCSocialObserverScraperImportScrapers);
                ProcessRun scraperProcessRun = new()
                {
                    Created = DateTime.Now,
                    ProcessedDate = dateTime,
                    ProcessTypeId = (int)ProcessType.EnumProcessTypes.SCSocialObserverScraperImportScrapers,
                    Status = (int)BaseStatus.EnumStatus.Active
                };

                CommonScraper instagramProfileScraper = null;
                CommonScraper instagramScraper = null;
                List<CommonScraper> scrapers = [];
                List<ScraperRun> scraperRuns = [];

                scrapers = await _iSCSocialObserverScraperExternalService.Value.ListScrapersAsync();

                if (scrapers?.Count > 0)
                    await SendAlert(string.Format(BusinessInfoMessages.ScraperScrapersWereFound, scrapers.Count));
                else
                {
                    scrapers = await _iSCSocialObserverScraperExternalService.Value.ListInstagramScrapersFromApiFyAsync();

                    if (scrapers?.Count > 0)
                    {
                        scrapers = await CreateInstagramScrapersAsync(scrapers);
                        await SendAlert(string.Format(BusinessInfoMessages.ScraperScrapersWereImported, scrapers.Count));
                    }
                    else
                    {
                        await SendAlert(BusinessInfoMessages.ScraperScrapersMissing);
                        return;
                    }
                }

                await _processRunRepository.Value.AddAsync(scraperProcessRun);
                await _processRunRepository.Value.CommitAsync();

                await CheckIfDateIsProcessedAsync(dateTime, (int)ProcessType.EnumProcessTypes.SCSocialObserverScraperImportRuns);
                ProcessRun scraperRunProcessRun = new()
                {
                    Created = DateTime.Now,
                    ProcessedDate = dateTime,
                    ProcessTypeId = (int)ProcessType.EnumProcessTypes.SCSocialObserverScraperImportRuns,
                    Status = (int)BaseStatus.EnumStatus.Active
                };

                foreach (CommonScraper item in scrapers)
                {
                    List<ScraperRun> tempScrapersRun = await _iSCSocialObserverScraperExternalService.Value.ListScraperRunsAsync(item.Id);
                    if (tempScrapersRun?.Count > 0)
                    {
                        scraperRuns.AddRange(tempScrapersRun);
                        await SendAlert(string.Format(BusinessInfoMessages.ScraperRunsWereFound, tempScrapersRun.Count, item.Title));
                    }
                    else
                    {
                        tempScrapersRun = await _iSCSocialObserverScraperExternalService.Value.ListScraperRunsFromApiFYAsync(item.DataId);
                        if (tempScrapersRun?.Count > 0)
                        {
                            scraperRuns.AddRange(tempScrapersRun);
                            await SendAlert(string.Format(BusinessInfoMessages.ScraperRunsWereFoundInAPIFY, tempScrapersRun.Count, item.Title));

                            ScraperRunsImported = true;
                        }
                    }
                }

                if (scraperRuns?.Count > 0 && ScraperRunsImported)
                {
                    scraperRuns = await CreateInstagramScrapersRunsAsync(scraperRuns);
                    await SendAlert(string.Format(BusinessInfoMessages.ScraperRunsWereImported, scraperRuns.Count));
                }
                else if (scraperRuns?.Count == 0)
                {
                    await SendAlert(BusinessInfoMessages.ScraperRunsMissing);
                    return;
                }

                await _processRunRepository.Value.AddAsync(scraperRunProcessRun);
                await _processRunRepository.Value.CommitAsync();

                await CheckIfDateIsProcessedAsync(dateTime, (int)ProcessType.EnumProcessTypes.SCSocialObserverScraperImportInstagramProfileData);
                ProcessRun instragramProfileProcessRun = new()
                {
                    Created = DateTime.Now,
                    ProcessedDate = dateTime,
                    ProcessTypeId = (int)ProcessType.EnumProcessTypes.SCSocialObserverScraperImportInstagramProfileData,
                    Status = (int)BaseStatus.EnumStatus.Active
                };

                instagramProfileScraper = scrapers.Where(x => x.Name.ToLower() == Enum.GetName(DatasetType.EnumDatasetType.Instagram_Profile_Scraper).Replace('_', '-').ToLower()).FirstOrDefault();
                await ImportInstagramProfileDataAsync(instagramProfileScraper, scraperRuns);

                await _processRunRepository.Value.AddAsync(instragramProfileProcessRun);
                await _processRunRepository.Value.CommitAsync();

                await CheckIfDateIsProcessedAsync(dateTime, (int)ProcessType.EnumProcessTypes.SCSocialObserverScraperImportInstagramData);
                ProcessRun instagramProcessRun = new()
                {
                    Created = DateTime.Now,
                    ProcessedDate = dateTime,
                    ProcessTypeId = (int)ProcessType.EnumProcessTypes.SCSocialObserverScraperImportInstagramData,
                    Status = (int)BaseStatus.EnumStatus.Active
                };

                instagramScraper = scrapers.Where(x => x.Name.ToLower() == Enum.GetName(DatasetType.EnumDatasetType.Instagram_Scraper).Replace('_', '-').ToLower()).FirstOrDefault();
                await ImportInstagramDataAsync(instagramScraper, scraperRuns);

                await _processRunRepository.Value.AddAsync(instagramProcessRun);
                await _processRunRepository.Value.CommitAsync();
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// The method for commanding the creation Instagram Scrapers in the SC.SocialObserver Scraper.
        /// </summary>
        /// <param name="scrapers">The Scrapers that will be created.</param>
        /// <returns>A <see cref="List{T}"/> of<see cref="CommonScraper"/> objects for the result of the process.</returns>
        private async Task<List<CommonScraper>> CreateInstagramScrapersAsync(List<CommonScraper> scrapers)
        {
            JArray jScrapers = [];
            foreach (CommonScraper item in scrapers)
            {
                jScrapers.Add(new JObject()
                {
                    { "DataId", item.DataId},
                    { "Title", item.Title},
                    { "Name", item.Name },
                    { "Description", item.Description },
                    { "CreatedAt", item.CreatedAt },
                    { "ModifiedAt", item.ModifiedAt }
                });
            }
            JObject jScraper = new() { { "Scrapers", jScrapers } };

            return await _iSCSocialObserverScraperExternalService.Value.CreateInstagramScrapersAsync(jScraper);
        }

        /// <summary>
        /// The method for commanding the creation Instagram Scrapers Runs in the SC.SocialObserver Scraper.
        /// </summary>
        /// <param name="scraperRuns">The Scrapers Runs that will be created.</param>
        /// <returns>A <see cref="List{T}"/> of<see cref="CommonScraper"/> objects for the result of the process.</returns>
        private async Task<List<ScraperRun>> CreateInstagramScrapersRunsAsync(List<ScraperRun> scraperRuns)
        {
            JArray jScrapersRuns = [];
            foreach (ScraperRun item in scraperRuns)
            {
                jScrapersRuns.Add(new JObject()
                {
                    { "ScraperId", item.ScraperId},
                    { "DataId", item.DataId},
                    { "DataStatus", item.DataStatus },
                    { "DatasetId", item.DatasetId },
                    { "StartedAt", item.StartedAt},
                    { "FinishedAt", item.FinishedAt}
                });
            }
            JObject jScraperRun = new() { { "Runs", jScrapersRuns } };

            return await _iSCSocialObserverScraperExternalService.Value.CreateInstagramScraperRunsAsync(jScraperRun);
        }

        /// <summary>
        /// The method for commanding the importing of all Instagram Profile Data Available.
        /// </summary>
        /// <param name="instagramProfileScraper">The Instagram Profile Scraper object.</param>
        /// <param name="scraperRuns">The Scraper Runs.</param>
        /// <returns>A <see cref="Task{Result}"/> for the result of the process.</returns>
        private async Task ImportInstagramProfileDataAsync(CommonScraper instagramProfileScraper, List<ScraperRun> scraperRuns)
        {
            scraperRuns = [.. scraperRuns.Where(x => x.ScraperId == instagramProfileScraper.Id && !x.Imported)];

            if (scraperRuns?.Count > 0)
                scraperRuns = await _iSCSocialObserverScraperExternalService.Value.ImportAllInstagramProfileDataAsync(instagramProfileScraper.Id);

            if (scraperRuns?.Where(x => x.Imported)?.Count() > 0)
            {
                IsAnalyticsInstagramProfileDataAvailable = true;
                await SendAlert(BusinessInfoMessages.ScraperAvailableInstagramProfileDataImported);
            }
            else
                await SendAlert(BusinessInfoMessages.ScraperInstagramProfileDataUnavailable);
        }

        /// <summary>
        /// The method for commanding the importing of all Instagram Data Available.
        /// </summary>
        /// <param name="instagramScraper">The Instagram Profile Scraper object.</param>
        /// <param name="scraperRuns">The Scraper Runs.</param>
        /// <returns>A <see cref="Task{Result}"/> for the result of the process.</returns>
        private async Task ImportInstagramDataAsync(CommonScraper instagramScraper, List<ScraperRun> scraperRuns)
        {
            scraperRuns = [.. scraperRuns.Where(x => x.ScraperId == instagramScraper.Id && !x.Imported)];

            if (scraperRuns?.Count > 0)
                scraperRuns = await _iSCSocialObserverScraperExternalService.Value.ImportAllInstagramDataAsync(instagramScraper.Id);

            if (scraperRuns?.Where(x => x.Imported)?.Count() > 0)
            {
                IsAnalyticsInstagramDataAvailable = true;
                await SendAlert(BusinessInfoMessages.ScraperAvailableInstagramDataImported);
            }
            else
                await SendAlert(BusinessInfoMessages.ScraperInstagramDataUnavailable);
        }

        /// <summary>
        /// The method that executes the SC.SocialObserver Analytics part of the processes.
        /// </summary>
        /// <param name="dateTime">The given date.</param>
        /// <returns>A <see cref="Task{Result}"/> for the completion of the process.</returns>
        private async Task RunSCSocialObserverAnalyticsProcesses(DateTime dateTime)
        {
            try
            {
                await CheckIfDateIsProcessedAsync(dateTime, (int)ProcessType.EnumProcessTypes.SCSocialObserverAnalyticsImportScrapers);
                ProcessRun scrapersProcessRun = new()
                {
                    Created = DateTime.Now,
                    ProcessedDate = dateTime,
                    ProcessTypeId = (int)ProcessType.EnumProcessTypes.SCSocialObserverAnalyticsImportScrapers,
                    Status = (int)BaseStatus.EnumStatus.Active
                };

                List<CommonScraper> scrapers = [];

                scrapers = await _iSCSocialObserverAnalyticsExternalService.Value.ListScrapersAsync();

                if (scrapers?.Count > 0)
                    await SendAlert(string.Format(BusinessInfoMessages.AnalyticsScrapersWereFound, scrapers.Count));
                else
                {
                    scrapers = await _iSCSocialObserverAnalyticsExternalService.Value.ImportScrapersAsync();

                    if (scrapers?.Count > 0)
                        await SendAlert(string.Format(BusinessInfoMessages.AnalyticsScrapersWereImported, scrapers.Count));
                    else
                    {
                        await SendAlert(BusinessInfoMessages.AnalyticsScrapersMissing);
                        return;
                    }
                }

                await _processRunRepository.Value.AddAsync(scrapersProcessRun);
                await _processRunRepository.Value.CommitAsync();

                await CheckIfDateIsProcessedAsync(dateTime, (int)ProcessType.EnumProcessTypes.SCSocialObserverAnalyticsImportScraperRunProcess);
                ProcessRun scraperRunProcessRun = new()
                {
                    Created = DateTime.Now,
                    ProcessedDate = dateTime,
                    ProcessTypeId = (int)ProcessType.EnumProcessTypes.SCSocialObserverAnalyticsImportScraperRunProcess,
                    Status = (int)BaseStatus.EnumStatus.Active
                };

                foreach (CommonScraper item in scrapers)
                {
                    List<ScraperRunProcess> scraperRunProcesses = await _iSCSocialObserverAnalyticsExternalService.Value.ListScraperRunProcessAsync(item.Id);
                    if (scraperRunProcesses?.Where(x => x.Processed == false)?.Count() > 0)
                        await SendAlert(string.Format(BusinessInfoMessages.AnalyticsScraperRunsProcessesWereFound, scraperRunProcesses.Count, item.Title));
                    else
                    {
                        scraperRunProcesses = await _iSCSocialObserverAnalyticsExternalService.Value.ImportScraperRunProcessAsync(item.Id);

                        if (scraperRunProcesses?.Where(x => x.Processed == false)?.Count() > 0)
                            await SendAlert(string.Format(BusinessInfoMessages.AnalyticsScraperRunProcessesWereImported, scraperRunProcesses.Count, item.Title));
                        else
                        {
                            await SendAlert(BusinessInfoMessages.AnalyticsScraperRunProcessesMissing);
                            return;
                        }
                    }
                }

                await _processRunRepository.Value.AddAsync(scraperRunProcessRun);
                await _processRunRepository.Value.CommitAsync();

                await CheckIfDateIsProcessedAsync(dateTime, (int)ProcessType.EnumProcessTypes.SCSocialObserverAnalyticsImportInstagramGroupedProfileData);
                ProcessRun instagramGroupedProfileDataProcessRun = new()
                {
                    Created = DateTime.Now,
                    ProcessedDate = dateTime,
                    ProcessTypeId = (int)ProcessType.EnumProcessTypes.SCSocialObserverAnalyticsImportInstagramGroupedProfileData,
                    Status = (int)BaseStatus.EnumStatus.Active
                };

                await ImportInstagramGroupedProfileDataAsync();

                await _processRunRepository.Value.AddAsync(instagramGroupedProfileDataProcessRun);
                await _processRunRepository.Value.CommitAsync();

                await CheckIfDateIsProcessedAsync(dateTime, (int)ProcessType.EnumProcessTypes.SCSocialObserverAnalyticsImportInstagramGroupedPostData);
                ProcessRun instagramGroupedPostDataProcessRun = new()
                {
                    Created = DateTime.Now,
                    ProcessedDate = dateTime,
                    ProcessTypeId = (int)ProcessType.EnumProcessTypes.SCSocialObserverAnalyticsImportInstagramGroupedPostData,
                    Status = (int)BaseStatus.EnumStatus.Active
                };

                await ImportInstagramGroupedPostDataAsync();

                await _processRunRepository.Value.AddAsync(instagramGroupedPostDataProcessRun);
                await _processRunRepository.Value.CommitAsync();

                if (IsAnalyticsInstagramGroupedProfileDataAvailable && IsAnalyticsInstagramGroupedPostDataAvailable)
                {
                    await CheckIfDateIsProcessedAsync(dateTime, (int)ProcessType.EnumProcessTypes.SCSocialObserverAnalyticsImportInstagramGroupedPostData);
                    ProcessRun instagramIndexProcessRun = new()
                    {
                        Created = DateTime.Now,
                        ProcessedDate = dateTime,
                        ProcessTypeId = (int)ProcessType.EnumProcessTypes.SCSocialObserverAnalyticsImportInstagramGroupedPostData,
                        Status = (int)BaseStatus.EnumStatus.Active
                    };

                    await ProcessInstagramIndexAsync(scrapers);

                    await _processRunRepository.Value.AddAsync(instagramIndexProcessRun);
                    await _processRunRepository.Value.CommitAsync();
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// The method for importing, in the SC.SocialObserver Analytics, the Instagram Grouped Profile Data from the SC.SocialObserver Scraper.
        /// </summary>
        /// <returns>A <see cref="Task{Result}"/> for the result of the process.</returns>
        private async Task ImportInstagramGroupedProfileDataAsync()
        {
            List<InstagramGroupedData> instagramGroupedProfileData = await _iSCSocialObserverAnalyticsExternalService.Value.ImportInstagramGroupedProfileDataAsync();

            if (instagramGroupedProfileData?.Count > 0)
            {
                IsAnalyticsInstagramGroupedProfileDataAvailable = true;
                await SendAlert(string.Format(BusinessInfoMessages.AnalyticsInstagramGroupedProfileDataWereImported, instagramGroupedProfileData.Count));
            }
            else
                await SendAlert(BusinessInfoMessages.AnalyticsInstagramGroupedProfileDataWereMissing);
        }

        /// <summary>
        /// The method for importing, in the SC.SocialObserver Analytics, the Instagram Grouped Post Data from the SC.SocialObserver Scraper.
        /// </summary>
        /// <returns>A <see cref="Task{Result}"/> for the result of the process.</returns>
        private async Task ImportInstagramGroupedPostDataAsync()
        {
            List<InstagramGroupedData> instagramGroupedPostData = await _iSCSocialObserverAnalyticsExternalService.Value.ImportInstagramGroupedPostDataAsync();

            if (instagramGroupedPostData?.Count > 0)
            {
                IsAnalyticsInstagramGroupedPostDataAvailable = true;
                await SendAlert(string.Format(BusinessInfoMessages.AnalyticsInstagramGroupedPostDataWereImported, instagramGroupedPostData.Count / 10));
            }
            else
                await SendAlert(BusinessInfoMessages.AnalyticsInstagramGroupedPostDataWereMissing);
        }

        /// <summary>
        /// The method for processing, in the SC.SocialObserver Analytics, the Instagram Indexes.
        /// </summary>
        /// <param name="scrapers">The Scrapers that have runs to be processed.</param>
        /// <returns>A <see cref="Task{Result}"/> for the result of the process.</returns>
        private async Task ProcessInstagramIndexAsync(List<CommonScraper> scrapers)
        {
            List<DateTimeOffset> datesToProcess = [];
            List<ScraperRunProcess> runsToProcess = [];
            List<InstagramIndex> indexes = [];

            foreach (var scraper in scrapers)
                runsToProcess.AddRange(await _iSCSocialObserverAnalyticsExternalService.Value.ListScraperRunProcessAsync(scraper.Id));

            if (runsToProcess?.Count > 0)
            {
                runsToProcess = [.. runsToProcess.Where(x => !x.Processed).OrderBy(x => x.Timestamp)];

                if (runsToProcess?.Count() > 0)
                {
                    datesToProcess = [.. runsToProcess.Select(x => x.Timestamp.Date).Distinct()];

                    foreach (var date in datesToProcess)
                        indexes.AddRange(await _iSCSocialObserverAnalyticsExternalService.Value.ProcessIndexesByDateAsync(date));

                    if (indexes.Count() > 0)
                        await SendAlert(string.Format(BusinessInfoMessages.AnalyticsInstagramIndexesProcessed, indexes.Count));
                    else
                        await SendAlert(BusinessInfoMessages.AnalyticsInstagramIndexesMissing);
                }
            }
        }

        /// <summary>
        /// The method that checks if the given date is already processed.
        /// </summary>
        /// <param name="dateTime">The given date.</param>
        /// <param name="processType">The type of the process that is being checked.</param>
        private async Task CheckIfDateIsProcessedAsync(DateTime dateTime, int processType)
        {
            ProcessRun existingModel = await _processRunRepository.Value.GetAsync([
                x => x.ProcessedDate.Date == dateTime.Date
                && x.ProcessedDate.Hour==dateTime.Hour
                && x.ProcessTypeId == processType]);

            if (existingModel != null)
                throw new Exception(string.Format(BusinessErrorMessages.DateAlreadyProcessed, dateTime.ToString("yyyy-MM-dd hh:mm")));
        }
    }
}
