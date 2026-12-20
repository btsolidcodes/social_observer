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
    /// <inheritdoc cref="ISCSocialObserverScraperExternalService"/>
    public class SCSocialObserverScraperExternalService : ISCSocialObserverScraperExternalService
    {
        private readonly Lazy<BaseClient> _baseClient;
        private readonly Lazy<SCSocialObserverAuthManagerSettings> _SCSocialObserverAuthManagerSettings;
        private readonly Lazy<SCSocialObserverScraperSettings> _SCSocialObserverScraperSettings;
        private readonly Lazy<IHttpContextAccessor> _httpContextAccessor;

        private IDictionary<string, string> Headers { get; set; }
        private readonly string _authToken;
        private readonly string _culture;

        /// <summary>
        /// The <see cref="SCSocialObserverScraperExternalService"/>'s constructor.
        /// </summary>
        /// <param name="baseClient">The surface of the <see cref="BaseClient"/> registered service.</param>
        /// <param name="SCSocialObserverAuthManagerSettings">The surface of the <see cref="SCSocialObserverAuthManagerSettings"/> registered service.</param>
        /// <param name="SCSocialObserverScraperSettings">The surface of the <see cref="SCSocialObserverScraperSettings"/> registered service.</param>
        /// <param name="httpContextAccessor">The surface of the <see cref="IHttpContextAccessor"/> registered service.</param>
        public SCSocialObserverScraperExternalService(Lazy<BaseClient> baseClient, Lazy<SCSocialObserverAuthManagerSettings> SCSocialObserverAuthManagerSettings, Lazy<SCSocialObserverScraperSettings> SCSocialObserverScraperSettings, Lazy<IHttpContextAccessor> httpContextAccessor)
        {
            _baseClient = baseClient ?? throw new ArgumentNullException(nameof(baseClient));
            _SCSocialObserverAuthManagerSettings = SCSocialObserverAuthManagerSettings ?? throw new ArgumentNullException(nameof(SCSocialObserverAuthManagerSettings));
            _SCSocialObserverScraperSettings = SCSocialObserverScraperSettings ?? throw new ArgumentNullException(nameof(SCSocialObserverScraperSettings));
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
                                DataId = item.SelectToken("DataId").ToString(),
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

        /// <inheritdoc cref="ISCSocialObserverScraperExternalService.ImportAllInstagramProfileDataAsync(Guid)"/>
        public async Task<List<ScraperRun>> ImportAllInstagramProfileDataAsync(Guid scraperId)
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverScraperSettings.Value.UrlBase}{string.Format(_SCSocialObserverScraperSettings.Value.EndpointImportAllInstagramProfileDataset, scraperId)}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.PostAsync(uri, Headers, []);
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
                                ScraperId = scraperId,
                                Imported = Convert.ToBoolean(item.SelectToken("Imported").ToString())
                            });
                        }
                    }
                }
                else
                {
                    if ((int)httpResponseMessage.StatusCode == StatusCodes.Status404NotFound)
                        return null;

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

        /// <inheritdoc cref="ISCSocialObserverScraperExternalService.ImportAllInstagramDataAsync(Guid)"/>
        public async Task<List<ScraperRun>> ImportAllInstagramDataAsync(Guid scraperId)
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverScraperSettings.Value.UrlBase}{string.Format(_SCSocialObserverScraperSettings.Value.EndpointImportAllInstagramDataset, scraperId)}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.PostAsync(uri, Headers, []);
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
                                ScraperId = scraperId,
                                Imported = Convert.ToBoolean(item.SelectToken("Imported").ToString())
                            });
                        }
                    }
                }
                else
                {
                    if ((int)httpResponseMessage.StatusCode == StatusCodes.Status404NotFound)
                        return null;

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

        /// <inheritdoc cref="ISCSocialObserverScraperExternalService.ListInstagramScrapersFromApiFyAsync"/>
        public async Task<List<CommonScraper>> ListInstagramScrapersFromApiFyAsync()
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverScraperSettings.Value.UrlBase}{string.Format(_SCSocialObserverScraperSettings.Value.EndpointListScraperFromApiFy, "instagram")}");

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
                                DataId = item.SelectToken("DataId").ToString(),
                                Title = item.SelectToken("Title").ToString(),
                                Name = item.SelectToken("Name").ToString(),
                                Description = item.SelectToken("Description").ToString(),
                                Created = DateTimeOffset.Now,
                                CreatedAt = Convert.ToDateTime(item.SelectToken("CreatedAt").ToString()),
                                ModifiedAt = Convert.ToDateTime(item.SelectToken("ModifiedAt").ToString()),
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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverScraperFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverScraperExternalService.CreateInstagramScrapersAsync(JObject)"/>
        public async Task<List<CommonScraper>> CreateInstagramScrapersAsync(JObject jScraper)
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverScraperSettings.Value.UrlBase}{_SCSocialObserverScraperSettings.Value.EndpointCreateScraper}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.PostAsync(uri, Headers, jScraper);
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
                                DataId = item.SelectToken("DataId").ToString(),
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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverScraperFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverScraperExternalService.ListScraperRunsFromApiFYAsync(string)"/>
        public async Task<List<ScraperRun>> ListScraperRunsFromApiFYAsync(string dataId)
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverScraperSettings.Value.UrlBase}{string.Format(_SCSocialObserverScraperSettings.Value.EndpointListScraperRunFromApiFy, dataId)}");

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
                                ScraperId = Guid.Parse(item.SelectToken("ScraperId").ToString()),
                                DataId = item.SelectToken("DataId").ToString(),
                                DataStatus = item.SelectToken("DataStatus").ToString(),
                                DatasetId = item.SelectToken("DatasetId").ToString(),
                                StartedAt = Convert.ToDateTime(item.SelectToken("StartedAt").ToString()),
                                FinishedAt = Convert.ToDateTime(item.SelectToken("FinishedAt").ToString()),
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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverScraperFailedRequest, ex.Message));
            }
        }

        /// <inheritdoc cref="ISCSocialObserverScraperExternalService.CreateInstagramScraperRunsAsync(JObject)"/>
        public async Task<List<ScraperRun>> CreateInstagramScraperRunsAsync(JObject jScraperRun)
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverScraperSettings.Value.UrlBase}{_SCSocialObserverScraperSettings.Value.EndpointCreateScraperRun}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.PostAsync(uri, Headers, jScraperRun);
                string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                List<ScraperRun> result = [];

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
                                Created = DateTimeOffset.Now,
                                Status = (int)BaseStatus.EnumStatus.Active,
                                FinishedAt = Convert.ToDateTime(item.SelectToken("FinishedAt").ToString()),
                                ScraperId = Guid.Parse(item.SelectToken("Scraper.Id").ToString())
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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverScraperFailedRequest, ex.Message));
            }
        }
    }
}
