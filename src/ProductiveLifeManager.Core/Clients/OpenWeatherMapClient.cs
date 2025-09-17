using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProductiveLifeManager.Core.Clients
{
    public class OpenWeatherMapClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public OpenWeatherMapClient(HttpClient httpClient, string apiKey)
        {
            _httpClient = httpClient;
            _apiKey = apiKey;
        }

        public async Task<JsonDocument> GetWeatherDataAsync(double latitude, double longitude)
        {
            // TODO: Implement the actual API call.
            // For now, return a sample JSON response.
            var sampleResponse = @"
            {
                ""daily"": [
                    {
                        ""temp"": { ""max"": 75 },
                        ""pop"": 0.1,
                        ""wind_speed"": 5,
                        ""weather"": [{""main"": ""Clear""}]
                    }
                ]
            }";

            return JsonDocument.Parse(sampleResponse);
        }
    }
}
