using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProductiveLifeManager.Core.Clients
{
    /// <summary>
    /// Client for interacting with the OpenWeatherMap One Call API 3.0.
    /// Provides weather data including current conditions and forecasts.
    /// </summary>
    public class OpenWeatherMapClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        /// <summary>
        /// Initializes a new instance of the OpenWeatherMapClient.
        /// </summary>
        /// <param name="httpClient">The HTTP client for making API requests.</param>
        /// <param name="apiKey">The OpenWeatherMap API key for authentication.</param>
        public OpenWeatherMapClient(HttpClient httpClient, string apiKey)
        {
            _httpClient = httpClient;
            _apiKey = apiKey;
        }

        /// <summary>
        /// Retrieves weather data for the specified coordinates.
        /// </summary>
        /// <param name="latitude">The latitude coordinate.</param>
        /// <param name="longitude">The longitude coordinate.</param>
        /// <returns>A JsonDocument containing weather data with daily forecasts.</returns>
        /// <remarks>Currently returns mock data. TODO: Implement actual API call to OpenWeatherMap One Call API 3.0.</remarks>
        public async Task<JsonDocument> GetWeatherDataAsync(double latitude, double longitude)
        {
            var requestUri = $"https://api.openweathermap.org/data/3.0/onecall?lat={latitude}&lon={longitude}&exclude=minutely,hourly,alerts&appid={_apiKey}&units=imperial";

            try
            {
                var response = await _httpClient.GetAsync(requestUri);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonDocument.Parse(content);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new ApiException($"OpenWeatherMap API request failed with status code {response.StatusCode}.", response.StatusCode, errorContent, null);
                }
            }
            catch (HttpRequestException ex)
            {
                throw new ApiException("An error occurred while calling the OpenWeatherMap API.", System.Net.HttpStatusCode.InternalServerError, null, ex);
            }
        }
    }
}
