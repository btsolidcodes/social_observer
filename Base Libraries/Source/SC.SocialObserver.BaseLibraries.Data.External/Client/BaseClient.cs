using Newtonsoft.Json.Linq;
using System.Text;

namespace SC.SocialObserver.BaseLibraries.Data.External.Client
{
    /// <summary>
    /// The base Http Client class.
    /// </summary>
    public class BaseClient
    {
        private readonly HttpClient _httpClient;

        /// <summary>
        /// The <see cref="BaseClient"/>'s constructor.
        /// </summary>
        /// <param name="httpClient">The <see cref="HttpClient"/> surface of the registered Http Client Service.</param>
        public BaseClient(Lazy<IHttpClientFactory> httpClientFactory)
        {
            _httpClient = httpClientFactory != null ? httpClientFactory.Value.CreateClient() : throw new ArgumentNullException(nameof(httpClientFactory));
        }

        /// <summary>
        /// The async method for execution of Post Requests.
        /// </summary>
        /// <param name="uri">The URI to be requested.</param>
        /// <param name="headers">The request's headers.</param>
        /// <param name="body">The request's body object.</param>
        /// <returns>A <see cref="HttpResponseMessage"/> for the result of the request.</returns>
        public async Task<HttpResponseMessage> PostAsync(Uri uri, IDictionary<string, string> headers, JObject body)
        {
            if (headers?.Count > 0 && !_httpClient.DefaultRequestHeaders.Select(x => x.Key).ToList().Contains("Authorization"))
            {
                foreach (var item in headers)
                    _httpClient.DefaultRequestHeaders.Add(item.Key.ToString(), item.Value.ToString());
            }

            string mediaType = "application/json";
            string stringBody = body.ToString();
            StringContent stringContent = new(stringBody, Encoding.UTF8, mediaType);

            return await _httpClient.PostAsync(uri, stringContent);
        }

        /// <summary>
        /// The async method for execution of Get Requests.
        /// </summary>
        /// <param name="uri">The URI to be requested.</param>
        /// <param name="headers">The request's headers.</param>
        /// <returns>A <see cref="HttpResponseMessage"/> for the result of the request.</returns>
        public async Task<HttpResponseMessage> GetAsync(Uri uri, IDictionary<string, string> headers)
        {
            if (headers?.Count > 0 && !_httpClient.DefaultRequestHeaders.Select(x => x.Key).ToList().Contains("Authorization"))
            {
                foreach (var item in headers)
                {
                    _httpClient.DefaultRequestHeaders.Add(item.Key.ToString(), item.Value.ToString());
                }
            }

            return await _httpClient.GetAsync(uri);
        }
    }
}
