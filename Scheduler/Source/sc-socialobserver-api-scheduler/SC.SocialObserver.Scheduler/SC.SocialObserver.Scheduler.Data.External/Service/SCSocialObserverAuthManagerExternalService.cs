using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using SC.SocialObserver.BaseLibraries.Data.External.Client;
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
    /// <inheritdoc cref="ISCSocialObserverAuthManagerExternalService"/>
    public class SCSocialObserverAuthManagerExternalService : ISCSocialObserverAuthManagerExternalService
    {
        private readonly Lazy<BaseClient> _baseClient;
        private readonly Lazy<SCSocialObserverAuthManagerSettings> _SCSocialObserverAuthManagerSettings;

        private readonly string _culture;

        private IDictionary<string, string> Headers { get; set; }

        /// <summary>
        /// The <see cref="SCSocialObserverAuthManagerExternalService"/>'s constructor.
        /// </summary>
        /// <param name="baseClient">The surface of the <see cref="BaseClient"/> registered service.</param>
        /// <param name="SCSocialObserverAuthManagerSettings">The surface of the <see cref="SCSocialObserverAuthManagerSettings"/> registered service.</param>
        public SCSocialObserverAuthManagerExternalService(Lazy<BaseClient> baseClient, Lazy<SCSocialObserverAuthManagerSettings> SCSocialObserverAuthManagerSettings)
        {
            _baseClient = baseClient ?? throw new ArgumentNullException(nameof(baseClient));
            _SCSocialObserverAuthManagerSettings = SCSocialObserverAuthManagerSettings ?? throw new ArgumentNullException(nameof(SCSocialObserverAuthManagerSettings));

            _culture = CultureInfo.CurrentCulture.ToString();

            Headers = new Dictionary<string, string>() { { "Culture", _culture } };
        }

        /// <inheritdoc cref="ISCSocialObserverAuthManagerExternalService.LoginAsync(string, string)"/>
        public async Task<Tuple<string, DateTime>> LoginAsync(string userName, string password)
        {
            try
            {
                Uri uri = new($"{_SCSocialObserverAuthManagerSettings.Value.UrlBase}{_SCSocialObserverAuthManagerSettings.Value.UrlEndpointAccountLogin}");

                JObject jPayload = new() { { "UserName", userName }, { "Password", password } };

                HttpResponseMessage httpResponseMessage = await _baseClient.Value.PostAsync(uri, Headers, jPayload);
                string message = await httpResponseMessage.Content.ReadAsStringAsync();

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    if ((int)httpResponseMessage.StatusCode == StatusCodes.Status201Created)
                    {
                        JObject jResult = JObject.Parse(message);
                        string accessToken = jResult.SelectToken("AccessToken").ToString();
                        DateTime expires = Convert.ToDateTime(jResult.SelectToken("Expires").ToString());

                        _SCSocialObserverAuthManagerSettings.Value.AccessToken = accessToken;
                        _SCSocialObserverAuthManagerSettings.Value.Expires = expires;

                        return new(accessToken, expires);
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(BusinessErrorMessages.SCSocialObserverAuthManagerFailedRequest, ex.Message));
            }
        }
    }
}
