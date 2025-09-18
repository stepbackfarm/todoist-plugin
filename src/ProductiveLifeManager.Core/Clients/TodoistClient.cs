using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using ProductiveLifeManager.Core.Exceptions;

namespace ProductiveLifeManager.Core.Clients
{
    /// <summary>
    /// Client for interacting with the Todoist REST API.
    /// Handles authentication and provides methods for task operations.
    /// </summary>
    public class TodoistClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiToken;

        /// <summary>
        /// Initializes a new instance of the TodoistClient.
        /// </summary>
        /// <param name="httpClient">The HTTP client for making API requests.</param>
        /// <param name="apiToken">The user's Todoist API token for authentication.</param>
        public TodoistClient(HttpClient httpClient, string apiToken)
        {
            _httpClient = httpClient;
            _apiToken = apiToken;
        }

        /// <summary>
        /// Retrieves all active tasks from the user's Todoist account.
        /// </summary>
        /// <returns>A JsonDocument containing the user's tasks.</returns>
        /// <remarks>Currently returns mock data. TODO: Implement actual API call.</remarks>
        public virtual async Task<JsonDocument> GetTasksAsync()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "https://api.todoist.com/rest/v2/tasks");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiToken);

            try
            {
                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonDocument.Parse(content);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new ApiException($"Todoist API request to get tasks failed with status code {response.StatusCode}.", response.StatusCode, errorContent, null);
                }
            }
            catch (HttpRequestException ex)
            {
                throw new ApiException("An error occurred while calling the Todoist API to get tasks.", System.Net.HttpStatusCode.InternalServerError, null, ex);
            }
        }

        /// <summary>
        /// Updates a specific task in the user's Todoist account.
        /// </summary>
        /// <param name="taskId">The unique identifier of the task to update.</param>
        /// <param name="modification">The modification object containing the changes to apply.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public virtual async Task UpdateTaskAsync(string taskId, object modification)
        {
            var jsonContent = new StringContent(JsonSerializer.Serialize(modification), System.Text.Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage(HttpMethod.Post, $"https://api.todoist.com/rest/v2/tasks/{taskId}");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiToken);
            request.Content = jsonContent;

            try
            {
                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new ApiException($"Todoist API request to update task {taskId} failed with status code {response.StatusCode}.", response.StatusCode, errorContent, null);
                }
            }
            catch (HttpRequestException ex)
            {
                throw new ApiException($"An error occurred while calling the Todoist API to update task {taskId}.", System.Net.HttpStatusCode.InternalServerError, null, ex);
            }
        }
    }
}
