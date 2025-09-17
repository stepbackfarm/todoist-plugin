using System.Threading.Tasks;

namespace ProductiveLifeManager.Core.Clients
{
    /// <summary>
    /// Client for converting zip codes to geographic coordinates.
    /// Used to get latitude and longitude for weather API calls.
    /// </summary>
    public class GeocodeClient
    {
        /// <summary>
        /// Converts a zip code to geographic coordinates (latitude and longitude).
        /// </summary>
        /// <param name="zipCode">The zip code to convert (e.g., "90210").</param>
        /// <returns>A tuple containing the latitude and longitude coordinates.</returns>
        /// <remarks>Currently returns hardcoded coordinates for testing. TODO: Implement real geocoding service integration.</remarks>
        public Task<(double Latitude, double Longitude)> GetCoordinatesAsync(string zipCode)
        {
            // TODO: Implement a real geocoding service.
            // For now, return a hardcoded value for a known zip code.
            if (zipCode == "90210")
            {
                return Task.FromResult((34.0901, -118.4065));
            }

            return Task.FromResult((0.0, 0.0));
        }
    }
}
