using System.Threading.Tasks;

namespace ProductiveLifeManager.Core.Clients
{
    public class GeocodeClient
    {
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
