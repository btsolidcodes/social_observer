using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json.Linq;
using SC.SocialObserver.Analytics.Data.External.Settings;
using SC.SocialObserver.Analytics.Domain.Interface.ExternalService;
using SC.SocialObserver.Analytics.Domain.Properties;
using SC.SocialObserver.BaseLibraries.Data.External.Client;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SC.SocialObserver.Analytics.Data.External.Service
{
    /// <inheritdoc cref="ISCSocialObserverScraperExternalService"/>
    public class SCSocialObserverScraperExternalService : ISCSocialObserverScraperExternalService
    {
        private readonly Lazy<BaseClient> _baseClient;
        private readonly Lazy<SCSocialObserverScraperSettings> _SCSocialObserverScraperSettings;
        private readonly Lazy<IHttpContextAccessor> _httpContextAccessor;

        private IDictionary<string, string> Headers { get; set; }
        private readonly string _authToken;
        private readonly string _culture;

        /// <summary>
        /// The <see cref="SCSocialObserverScraperExternalService"/>'s constructor.
        /// </summary>
        /// <param name="baseClient">The surface of the <see cref="BaseClient"/> registered service.</param>
        /// <param name="SCSocialObserverScraperSettings">The surface of the <see cref="SCSocialObserverScraperSettings"/> registered service.</param>
        /// <param name="httpContextAccessor">The surface of the <see cref="IHttpContextAccessor"/> registered service.</param>
        public SCSocialObserverScraperExternalService(Lazy<BaseClient> baseClient, Lazy<SCSocialObserverScraperSettings> SCSocialObserverScraperSettings, Lazy<IHttpContextAccessor> httpContextAccessor)
        {
            _baseClient = baseClient ?? throw new ArgumentNullException(nameof(baseClient));
            _SCSocialObserverScraperSettings = SCSocialObserverScraperSettings ?? throw new ArgumentNullException(nameof(SCSocialObserverScraperSettings));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));

            if (_httpContextAccessor.Value.HttpContext.Request.Headers.TryGetValue("Authorization", out StringValues sbToken))
                _authToken = sbToken.ToString();
            if (_httpContextAccessor.Value.HttpContext.Request.Headers.TryGetValue("Culture", out StringValues sbCulture))
                _culture = sbCulture.ToString();

            if (!string.IsNullOrWhiteSpace(_authToken) && !string.IsNullOrWhiteSpace(_culture))
                Headers = new Dictionary<string, string>() { { "Authorization", _authToken }, { "Culture", _culture } };
            else if (!string.IsNullOrWhiteSpace(_authToken))
                Headers = new Dictionary<string, string>() { { "Authorization", _authToken }, { "Culture", "pt-BR" } };
            else
                throw new UnauthorizedAccessException();
        }

        /// <inheritdoc cref="ISCSocialObserverScraperExternalService.ListScrapersAsync"/>
        public async Task<List<CommonScraper>> ListScrapersAsync()
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverScraperSettings.Value.UrlBase}{_SCSocialObserverScraperSettings.Value.EndpointListScraper}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.GetAsync(uri, Headers);
                string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                List<CommonScraper> result = [];

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    if ((int)httpResponseMessage.StatusCode == StatusCodes.Status200OK)
                    {
                        JArray jResult = JArray.Parse(message);
                        foreach (JObject item in jResult)
                        {
                            result.Add(new()
                            {
                                Id = Guid.Parse(item.SelectToken("Id").ToString()),
                                Title = item.SelectToken("Title").ToString(),
                                Name = item.SelectToken("Name").ToString(),
                                Created = DateTimeOffset.Now,
                                Status = (int)BaseStatus.EnumStatus.Active,
                            });
                        }
                        return result;
                    }
                }
                else
                {
                    JObject errorResult = JObject.Parse(message);
                    JArray errorMessages = JArray.Parse(errorResult.SelectToken("ErrorMessages").ToString());
                    throw new Exception(errorMessages[0].ToString());
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverScraperFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverScraperExternalService.ListScraperRunsAsync(Guid)"/>
        public async Task<List<ScraperRun>> ListScraperRunsAsync(Guid scraperId)
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverScraperSettings.Value.UrlBase}{string.Format(_SCSocialObserverScraperSettings.Value.EndpointListScraperRun, scraperId)}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.GetAsync(uri, Headers);
                string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                List<ScraperRun> result = [];

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    if ((int)httpResponseMessage.StatusCode == StatusCodes.Status200OK)
                    {
                        JArray jResult = JArray.Parse(message);
                        foreach (JObject item in jResult)
                        {
                            result.Add(new()
                            {
                                Id = Guid.Parse(item.SelectToken("Id").ToString()),
                                Created = DateTimeOffset.Now,
                                Status = (int)BaseStatus.EnumStatus.Active,
                                FinishedAt = Convert.ToDateTime(item.SelectToken("FinishedAt").ToString()),
                                ScraperId = scraperId
                            });
                        }
                        return result;
                    }
                }
                else
                {
                    JObject errorResult = JObject.Parse(message);
                    JArray errorMessages = JArray.Parse(errorResult.SelectToken("ErrorMessages").ToString());
                    throw new Exception(errorMessages[0].ToString());
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverScraperFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverScraperExternalService.ListAllInstagramProfilesDataAsync(Guid)"/>
        public async Task<List<InstagramProfileScraperDataset>> ListAllInstagramProfilesDataAsync(Guid runId)
        {
            try
            {
                StringBuilder sbUrl = new($"{_SCSocialObserverScraperSettings.Value.UrlBase}{string.Format(_SCSocialObserverScraperSettings.Value.EndpointListInstagramProfileDataset, runId)}&");

                int page = 1;
                sbUrl.Append("pageSize=100&");

                int responseSize = 100;
                List<InstagramProfileScraperDataset> result = [];

                while (responseSize == 100)
                {
                    string currentUrl = $"{sbUrl}page={page}";
                    Uri uri = new(currentUrl);

                    HttpResponseMessage httpResponseMessage = await _baseClient.Value.GetAsync(uri, Headers);
                    string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        if ((int)httpResponseMessage.StatusCode == StatusCodes.Status200OK)
                        {
                            JObject jPartialResult = JObject.Parse(message);
                            JArray jPartialListResult = JArray.Parse(jPartialResult.SelectToken("DatasetItems").ToString());
                            List<InstagramProfileScraperDataset> partialResult = [];
                            foreach (JObject item in jPartialListResult)
                            {
                                partialResult.Add(new()
                                {
                                    Created = DateTimeOffset.Now,
                                    DataId = item.SelectToken("DataId").ToString(),
                                    FollowersCount = string.IsNullOrWhiteSpace(item.SelectToken("FollowersCount")?.ToString()) ? 0 : Convert.ToInt32(item.SelectToken("FollowersCount").ToString()),
                                    FullName = item.SelectToken("FullName").ToString(),
                                    Id = Guid.Parse(item.SelectToken("Id").ToString()),
                                    InputUrl = item.SelectToken("InputUrl").ToString(),
                                    Url = item.SelectToken("Url").ToString(),
                                    UserName = item.SelectToken("UserName").ToString(),
                                    Modified = string.IsNullOrWhiteSpace(item.SelectToken("Modified")?.ToString()) ? null : Convert.ToDateTime(item.SelectToken("Modified").ToString()),
                                    Status = Convert.ToInt16(item.SelectToken("StatusId").ToString()),
                                    Timestamp = Convert.ToDateTime(item.SelectToken("Timestamp").ToString()),
                                    RunId = runId
                                });
                            }

                            result.AddRange(partialResult);
                            responseSize = Convert.ToInt16(jPartialResult.SelectToken("Showing").ToString());
                            page++;
                        }
                        else
                            break;
                    }
                    else
                    {
                        JObject errorResult = JObject.Parse(message);
                        JArray errorMessages = JArray.Parse(errorResult.SelectToken("ErrorMessages").ToString());
                        throw new Exception(errorMessages[0].ToString());
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverScraperFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverScraperExternalService.ListAllInstagramDataAsync(ScraperRunProcess)"/>
        public async Task<List<InstagramScraperDataset>> ListAllInstagramDataAsync(ScraperRunProcess run)
        {
            try
            {
                StringBuilder sbUrl = new($"{_SCSocialObserverScraperSettings.Value.UrlBase}{string.Format(_SCSocialObserverScraperSettings.Value.EndpointListInstagramDataset, run.Id)}");

                int page = 1;
                sbUrl.Append("&pageSize=1000&");

                int responseSize = 1000;

                List<InstagramScraperDataset> result = [];

                while (responseSize == 1000)
                {
                    string currentUrl = $"{sbUrl}page={page}";
                    Uri uri = new Uri(currentUrl);

                    HttpResponseMessage httpResponseMessage = await _baseClient.Value.GetAsync(uri, Headers);
                    string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        if ((int)httpResponseMessage.StatusCode == StatusCodes.Status200OK)
                        {
                            JObject jPartialResult = JObject.Parse(message);
                            JArray jPartialListResult = JArray.Parse(jPartialResult.SelectToken("DatasetItems").ToString());
                            List<InstagramScraperDataset> partialResult = [];
                            foreach (JObject item in jPartialListResult)
                            {
                                partialResult.Add(new()
                                {
                                    Created = Convert.ToDateTime(item.SelectToken("Created").ToString()),
                                    DataId = item.SelectToken("DataId").ToString(),
                                    InputUrl = item.SelectToken("InputUrl").ToString(),
                                    Modified = string.IsNullOrWhiteSpace(item.SelectToken("Modified")?.ToString()) ? null : Convert.ToDateTime(item.SelectToken("Modified").ToString()),
                                    Status = Convert.ToInt16(item.SelectToken("StatusId").ToString()),
                                    Timestamp = Convert.ToDateTime(item.SelectToken("Timestamp").ToString()),
                                    FullObjectData = item.SelectToken("Data").ToString(),
                                    Run = new ScraperRun { FinishedAt = run.Timestamp, Id = run.Id },
                                    RunId = run.Id
                                });
                            }

                            result.AddRange(partialResult);
                            responseSize = Convert.ToInt16(jPartialResult.SelectToken("Showing").ToString());
                            page++;
                        }
                        else
                            break;
                    }
                    else
                    {
                        JObject errorResult = JObject.Parse(message);
                        JArray errorMessages = JArray.Parse(errorResult.SelectToken("ErrorMessages").ToString());
                        throw new Exception(errorMessages[0].ToString());
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverScraperFailedRequest, ex.Message));
            }
        }
    }
}
