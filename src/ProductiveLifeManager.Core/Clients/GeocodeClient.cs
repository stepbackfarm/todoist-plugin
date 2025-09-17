using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProductiveLifeManager.Core.Clients
{
    /// <summary>
    /// Client for converting zip codes to geographic coordinates.
    /// Used to get latitude and longitude for weather API calls.
    /// </summary>
    public class GeocodeClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GeocodeClient(HttpClient httpClient, string apiKey)
        {
            _httpClient = httpClient;
            _apiKey = apiKey;
        }

        /// <summary>
        /// Converts a zip code to geographic coordinates (latitude and longitude).
        /// </summary>
        /// <param name="zipCode">The zip code to convert (e.g., "90210").</param>
        /// <returns>A tuple containing the latitude and longitude coordinates.</returns>
        public async Task<(double Latitude, double Longitude)> GetCoordinatesAsync(string zipCode)
        {
            var requestUri = $"http://api.openweathermap.org/geo/1.0/zip?zip={zipCode},US&appid={_apiKey}";

            try
            {
                var response = await _httpClient.GetAsync(requestUri);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    using (var jsonDoc = JsonDocument.Parse(content))
                    {
                        var root = jsonDoc.RootElement;
                        if (root.TryGetProperty("lat", out var latElement) && root.TryGetProperty("lon", out var lonElement))
                        {
                            return (latElement.GetDouble(), lonElement.GetDouble());
                        }
                    }
                    // If parsing fails or properties are not found, throw an exception.
                    throw new ApiException("Failed to parse coordinates from geocoding response.", response.StatusCode, content, null);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new ApiException($"Geocoding API request failed with status code {response.StatusCode}.", response.StatusCode, errorContent, null);
                }
            }
            catch (HttpRequestException ex)
            {
                // Wrap lower-level exception in our custom exception
                throw new ApiException("An error occurred while calling the geocoding API.", System.Net.HttpStatusCode.InternalServerError, null, ex);
            }
        }
    }
}
