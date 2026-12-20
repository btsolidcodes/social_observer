using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json.Linq;
using SC.SocialObserver.BaseLibraries.Data.External.Client;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using SC.SocialObserver.Dashboard.Data.External.Settings;
using SC.SocialObserver.Dashboard.Domain.Entity;
using SC.SocialObserver.Dashboard.Domain.Interface.ExternalService;
using SC.SocialObserver.Dashboard.Domain.Properties;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace SC.SocialObserver.Dashboard.Data.External.Service
{
    /// <inheritdoc cref="ISCSocialObserverAnalyticsExternalService"/>
    public class SCSocialObserverAnalyticsExternalService : ISCSocialObserverAnalyticsExternalService
    {
        private readonly Lazy<BaseClient> _baseClient;
        private readonly Lazy<SCSocialObserverAnalyticsSettings> _SCSocialObserverAnalyticsSettings;
        private readonly Lazy<IHttpContextAccessor> _httpContextAccessor;

        private IDictionary<string, string> Headers { get; set; }
        private readonly string _authToken;
        private readonly string _culture;

        /// <summary>
        /// The <see cref="SCSocialObserverAnalyticsExternalService"/>'s constructor.
        /// </summary>
        /// <param name="baseClient">The surface of the <see cref="BaseClient"/> registered service.</param>
        /// <param name="SCSocialObserverAnalyticsSettings">The surface of the <see cref="SCSocialObserverAnalyticsSettings"/> registered service.</param>
        /// <param name="httpContextAccessor">The surface of the <see cref="IHttpContextAccessor"/> registered service.</param>
        public SCSocialObserverAnalyticsExternalService(Lazy<BaseClient> baseClient, Lazy<SCSocialObserverAnalyticsSettings> SCSocialObserverAnalyticsSettings, Lazy<IHttpContextAccessor> httpContextAccessor)
        {
            _baseClient = baseClient ?? throw new ArgumentNullException(nameof(baseClient));
            _SCSocialObserverAnalyticsSettings = SCSocialObserverAnalyticsSettings ?? throw new ArgumentNullException(nameof(SCSocialObserverAnalyticsSettings));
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

        /// <inheritdoc cref="ISCSocialObserverAnalyticsExternalService.ListInstagramProcessedDataAsync(DateTimeOffset)"/>
        public async Task<List<InstagramProcessedData>> ListInstagramProcessedDataAsync(DateTimeOffset processDate)
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverAnalyticsSettings.Value.UrlBase}{string.Format(_SCSocialObserverAnalyticsSettings.Value.EndpointListInstagramIndexes, processDate.ToString("yyyy-MM-dd"))}");

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.GetAsync(uri, Headers);
                string message = httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                List<InstagramProcessedData> result = [];

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    if ((int)httpResponseMessage.StatusCode == StatusCodes.Status200OK)
                    {
                        JArray jResult = JArray.Parse(message);
                        foreach (JObject item in jResult)
                        {
                            result.Add(new()
                            {
                                Comments = Convert.ToInt32(item.SelectToken("Comments").ToString()),
                                Created = DateTimeOffset.Now,
                                Eₐ = Convert.ToDecimal(item.SelectToken("Eₐ").ToString()),
                                Followers = Convert.ToInt32(item.SelectToken("Followers").ToString()),
                                FullName = item.SelectToken("FullName").ToString(),
                                I = Convert.ToDecimal(item.SelectToken("I").ToString()),
                                InputUrl = item.SelectToken("InputUrl").ToString(),
                                Interval = Convert.ToInt32(item.SelectToken("Interval").ToString()),
                                Likes = Convert.ToInt32(item.SelectToken("Likes").ToString()),
                                Play = Convert.ToInt32(item.SelectToken("Play").ToString()),
                                Posts = Convert.ToInt32(item.SelectToken("Posts").ToString()),
                                ProfileName = item.SelectToken("ProfileName").ToString(),
                                SCSocialObserverᵖ = Convert.ToDecimal(item.SelectToken("SCSocialObserverᵖ").ToString()),
                                Status = (int)BaseStatus.EnumStatus.Active,
                                TAₐ = Convert.ToDecimal(item.SelectToken("TAₐ").ToString()),
                                TF = Convert.ToDecimal(item.SelectToken("TF").ToString()),
                                TFⁿ = Convert.ToDecimal(item.SelectToken("TFⁿ").ToString()),
                                Timestamp = Convert.ToDateTime(item.SelectToken("Timestamp").ToString())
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
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverAnalyticsFailedRequest, ex.Message));
            }
        }
    }
}
