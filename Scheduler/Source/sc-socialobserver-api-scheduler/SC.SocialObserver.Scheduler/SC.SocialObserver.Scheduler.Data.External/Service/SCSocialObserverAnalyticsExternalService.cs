using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json.Linq;
using SC.SocialObserver.BaseLibraries.Data.External.Client;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using SC.SocialObserver.Scheduler.Data.External.Settings;
using SC.SocialObserver.Scheduler.Domain.Interface.ExternalService;
using SC.SocialObserver.Scheduler.Domain.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Data.External.Service
{
    /// <inheritdoc cref="ISCSocialObserverAnalyticsExternalService"/>
    public class SCSocialObserverAnalyticsExternalService : ISCSocialObserverAnalyticsExternalService
    {
        private readonly Lazy<BaseClient> _baseClient;
        private readonly Lazy<SCSocialObserverAuthManagerSettings> _SCSocialObserverAuthManagerSettings;
        private readonly Lazy<SCSocialObserverAnalyticsSettings> _SCSocialObserverAnalyticsSettings;
        private readonly Lazy<IHttpContextAccessor> _httpContextAccessor;

        private IDictionary<string, string> Headers { get; set; }
        private readonly string _authToken;
        private readonly string _culture;

        /// <summary>
        /// The <see cref="SCSocialObserverAnalyticsExternalService"/>'s constructor.
        /// </summary>
        /// <param name="baseClient">The surface of the <see cref="BaseClient"/> registered service.</param>
        /// <param name="SCSocialObserverAuthManagerSettings">The surface of the <see cref="SCSocialObserverAuthManagerSettings"/> registered service.</param>
        /// <param name="SCSocialObserverAnalyticsSettings">The surface of the <see cref="SCSocialObserverAnalyticsSettings"/> registered service.</param>
        /// <param name="httpContextAccessor">The surface of the <see cref="IHttpContextAccessor"/> registered service.</param>
        public SCSocialObserverAnalyticsExternalService(Lazy<BaseClient> baseClient, Lazy<SCSocialObserverAuthManagerSettings> SCSocialObserverAuthManagerSettings, Lazy<SCSocialObserverAnalyticsSettings> SCSocialObserverAnalyticsSettings, Lazy<IHttpContextAccessor> httpContextAccessor)
        {
            _baseClient = baseClient ?? throw new ArgumentNullException(nameof(baseClient));
            _SCSocialObserverAuthManagerSettings = SCSocialObserverAuthManagerSettings ?? throw new ArgumentNullException(nameof(SCSocialObserverAuthManagerSettings));
            _SCSocialObserverAnalyticsSettings = SCSocialObserverAnalyticsSettings ?? throw new ArgumentNullException(nameof(SCSocialObserverAnalyticsSettings));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));

            if (_httpContextAccessor.Value.HttpContext != null)
            {
                if (_httpContextAccessor.Value.HttpContext.Request.Headers.TryGetValue("Authorization", out StringValues sbToken))
                    _authToken = sbToken.ToString().Replace("Bearer ", "");
                if (_httpContextAccessor.Value.HttpContext.Request.Headers.TryGetValue("Culture", out StringValues sbCulture))
                    _culture = sbCulture.ToString();
            }
            else
            {
                if (DateTime.Now < _SCSocialObserverAuthManagerSettings.Value.Expires)
                    _authToken = _SCSocialObserverAuthManagerSettings.Value.AccessToken;

                _culture = CultureInfo.CurrentCulture.ToString();
            }

            if (!string.IsNullOrWhiteSpace(_authToken) && !string.IsNullOrWhiteSpace(_culture))
                Headers = new Dictionary<string, string>() { { "Authorization", $"Bearer {_authToken}" }, { "Culture", _culture } };
            else if (!string.IsNullOrWhiteSpace(_authToken))
                Headers = new Dictionary<string, string>() { { "Authorization", $"Bearer {_authToken}" }, { "Culture", "pt-BR" } };
            else
                throw new UnauthorizedAccessException();
        }

        /// <inheritdoc cref="ISCSocialObserverAnalyticsExternalService.ListScrapersAsync"/>
        public async Task<List<CommonScraper>> ListScrapersAsync()
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverAnalyticsSettings.Value.UrlBase}{_SCSocialObserverAnalyticsSettings.Value.EndpointListScraper}");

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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverAnalyticsFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverAnalyticsExternalService.ImportScrapersAsync"/>
        public async Task<List<CommonScraper>> ImportScrapersAsync()
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverAnalyticsSettings.Value.UrlBase}{_SCSocialObserverAnalyticsSettings.Value.EndpointImportScrapers}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.PostAsync(uri, Headers, []);
                string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                List<CommonScraper> result = [];

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    if ((int)httpResponseMessage.StatusCode == StatusCodes.Status201Created)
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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverAnalyticsFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverAnalyticsExternalService.ListScraperRunProcessAsync(Guid)"/>
        public async Task<List<ScraperRunProcess>> ListScraperRunProcessAsync(Guid scraperId)
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverAnalyticsSettings.Value.UrlBase}{string.Format(_SCSocialObserverAnalyticsSettings.Value.EndpointListScraperRuns, scraperId)}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.GetAsync(uri, Headers);
                string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                List<ScraperRunProcess> result = [];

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
                                Imported = Convert.ToBoolean(item.SelectToken("Imported")),
                                Processed = Convert.ToBoolean(item.SelectToken("Processed")),
                                Created = DateTimeOffset.Now,
                                Status = (int)BaseStatus.EnumStatus.Active,
                                ScraperId = scraperId,
                                Timestamp = Convert.ToDateTime(item.SelectToken("Timestamp"))
                            });
                        }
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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverAnalyticsFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverAnalyticsExternalService.ImportScraperRunProcessAsync(Guid)"/>
        public async Task<List<ScraperRunProcess>> ImportScraperRunProcessAsync(Guid scraperId)
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverAnalyticsSettings.Value.UrlBase}{string.Format(_SCSocialObserverAnalyticsSettings.Value.EndpointImportScraperRuns, scraperId)}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.PostAsync(uri, Headers, []);
                string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                List<ScraperRunProcess> result = [];

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    if ((int)httpResponseMessage.StatusCode == StatusCodes.Status201Created)
                    {
                        JArray jResult = JArray.Parse(message);
                        foreach (JObject item in jResult)
                        {
                            result.Add(new()
                            {
                                Id = Guid.Parse(item.SelectToken("Id").ToString()),
                                Imported = Convert.ToBoolean(item.SelectToken("Imported")),
                                Processed = Convert.ToBoolean(item.SelectToken("Processed")),
                                Created = DateTimeOffset.Now,
                                Status = (int)BaseStatus.EnumStatus.Active,
                                ScraperId = scraperId
                            });
                        }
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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverAnalyticsFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverAnalyticsExternalService.ImportInstagramGroupedProfileDataAsync"/>
        public async Task<List<InstagramGroupedData>> ImportInstagramGroupedProfileDataAsync()
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverAnalyticsSettings.Value.UrlBase}{_SCSocialObserverAnalyticsSettings.Value.EndpointImportInstagramProfileData}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.PostAsync(uri, Headers, []);
                string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                List<InstagramGroupedData> result = [];

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    if ((int)httpResponseMessage.StatusCode == StatusCodes.Status201Created)
                    {
                        JArray jResult = JArray.Parse(message);
                        foreach (JObject item in jResult)
                        {
                            result.Add(new()
                            {
                                FullName = item.SelectToken("FullName").ToString(),
                                InputUrl = item.SelectToken("InputUrl").ToString(),
                                Followers = Convert.ToInt32(item.SelectToken("Followers")),
                                Timestamp = Convert.ToDateTime(item.SelectToken("Timestamp"))
                            });
                        }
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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverAnalyticsFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverAnalyticsExternalService.ImportInstagramGroupedPostDataAsync"/>
        public async Task<List<InstagramGroupedData>> ImportInstagramGroupedPostDataAsync()
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverAnalyticsSettings.Value.UrlBase}{_SCSocialObserverAnalyticsSettings.Value.EndpointImportInstagramData}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.PostAsync(uri, Headers, []);
                string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                List<InstagramGroupedData> result = [];

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    if ((int)httpResponseMessage.StatusCode == StatusCodes.Status201Created)
                    {
                        JArray jResult = JArray.Parse(message);
                        foreach (JObject item in jResult)
                        {
                            result.Add(new()
                            {
                                FullName = item.SelectToken("FullName").ToString(),
                                ProfileName = item.SelectToken("ProfileName").ToString(),
                                InputUrl = item.SelectToken("InputUrl").ToString(),
                                Followers = Convert.ToInt32(item.SelectToken("Followers")),
                                Likes = Convert.ToInt32(item.SelectToken("Likes")),
                                Comments = Convert.ToInt32(item.SelectToken("Comments")),
                                Play = Convert.ToInt32(item.SelectToken("Play")),
                                Posts = Convert.ToInt32(item.SelectToken("Posts")),
                                Timestamp = Convert.ToDateTime(item.SelectToken("Timestamp"))
                            });
                        }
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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverAnalyticsFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverAnalyticsExternalService.ProcessIndexesByDateAsync(DateTimeOffset)"/>
        public async Task<List<InstagramIndex>> ProcessIndexesByDateAsync(DateTimeOffset date)
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverAnalyticsSettings.Value.UrlBase}{string.Format(_SCSocialObserverAnalyticsSettings.Value.EndpointProcessInstagramIndexByDate, date.Date.ToString("yyyy-MM-dd"))}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.PostAsync(uri, Headers, []);
                string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                List<InstagramIndex> result = [];

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    if ((int)httpResponseMessage.StatusCode == StatusCodes.Status201Created)
                    {
                        JArray jResult = JArray.Parse(message);
                        foreach (JObject item in jResult)
                        {
                            result.Add(new()
                            {
                                Comments = Convert.ToInt32(item.SelectToken("Comments")),
                                Eₐ = Convert.ToDecimal(item.SelectToken("Eₐ")),
                                Followers = Convert.ToInt32(item.SelectToken("Followers")),
                                FullName = item.SelectToken("FullName").ToString(),
                                I = Convert.ToDecimal(item.SelectToken("I")),
                                InputUrl = item.SelectToken("InputUrl").ToString(),
                                Interval = Convert.ToInt32(item.SelectToken("Interval")),
                                Likes = Convert.ToInt32(item.SelectToken("Likes")),
                                Play = Convert.ToInt32(item.SelectToken("Play")),
                                Posts = Convert.ToInt32(item.SelectToken("Posts")),
                                ProfileName = item.SelectToken("ProfileName").ToString(),
                                SCSocialObserverᵖ = Convert.ToDecimal(item.SelectToken("SCSocialObserverᵖ")),
                                TAₐ = Convert.ToDecimal(item.SelectToken("TAₐ")),
                                TF = Convert.ToDecimal(item.SelectToken("TF")),
                                TFⁿ = Convert.ToDecimal(item.SelectToken("TFⁿ")),
                                Timestamp = Convert.ToDateTime(item.SelectToken("Timestamp"))
                            });
                        }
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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverAnalyticsFailedRequest, ex.Message));
            }
        }
    }
}
