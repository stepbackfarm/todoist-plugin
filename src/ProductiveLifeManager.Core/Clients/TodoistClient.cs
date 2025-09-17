using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ProductiveLifeManager.Core.Clients
{
    public class TodoistClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiToken;

        public TodoistClient(HttpClient httpClient, string apiToken)
        {
            _httpClient = httpClient;
            _apiToken = apiToken;
        }

        public async Task<JsonDocument> GetTasksAsync()
        {
            // TODO: Implement the actual API call.
            var sampleResponse = @"
            [
                { ""id"": ""1"", ""content"": ""Buy milk"", ""labels"": [""shopping""] },
                { ""id"": ""2"", ""content"": ""Walk the dog"", ""labels"": [""home""] }
            ]";
            return JsonDocument.Parse(sampleResponse);
        }

        public Task UpdateTaskAsync(string taskId, object modification)
        {
            // TODO: Implement the actual API call.
            return Task.CompletedTask;
        }
    }
}
