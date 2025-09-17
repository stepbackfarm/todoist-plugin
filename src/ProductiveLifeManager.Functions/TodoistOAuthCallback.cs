using Google.Cloud.Functions.Framework;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ProductiveLifeManager.Core;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProductiveLifeManager.Functions;

/// <summary>
/// Google Cloud Function that handles the OAuth callback from Todoist authentication.
/// Processes the authorization code and exchanges it for an API token.
/// </summary>
public class TodoistOAuthCallback : IHttpFunction
{
    private readonly ILogger<TodoistOAuthCallback> _logger;
    private readonly SecretManagerService _secretManagerService;
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the TodoistOAuthCallback.
    /// </summary>
    /// <param name="logger">The logger for recording function execution information.</param>
    /// <param name="httpClient">The HTTP client for making API requests.</param>
    public TodoistOAuthCallback(ILogger<TodoistOAuthCallback> logger, HttpClient httpClient)
    {
        _logger = logger;
        _httpClient = httpClient;
        // In a real application, you'd get the projectId from configuration.
        _secretManagerService = new SecretManagerService(Environment.GetEnvironmentVariable("GCP_PROJECT"));
    }

    /// <summary>
    /// Handles the OAuth callback from Todoist after user authorization.
    /// Receives the authorization code and exchanges it for an API token.
    /// </summary>
    /// <param name="context">The HTTP context containing the OAuth callback parameters.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task HandleAsync(HttpContext context)
    {
        var code = context.Request.Query["code"];
        var state = context.Request.Query["state"];

        _logger.LogInformation($"Received Todoist OAuth callback with code: {code} and state: {state}");

        if (string.IsNullOrEmpty(code))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("Error: Missing authorization code.");
            return;
        }

        // TODO: Move to configuration
        var clientId = "YOUR_CLIENT_ID";
        var clientSecret = "YOUR_CLIENT_SECRET";

        var requestBody = new Dictionary<string, string>
        {
            { "client_id", clientId },
            { "client_secret", clientSecret },
            { "code", code }
        };

        var response = await _httpClient.PostAsync("https://todoist.com/oauth/access_token", new FormUrlEncodedContent(requestBody));

        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            using (var jsonDoc = JsonDocument.Parse(responseContent))
            {
                var root = jsonDoc.RootElement;
                if (root.TryGetProperty("access_token", out var accessTokenElement))
                {
                    var accessToken = accessTokenElement.GetString();
                    _logger.LogInformation("Successfully exchanged code for access token.");

                    // TODO: This would typically be determined from the 'state' parameter or a logged-in session.
                    var userId = "some_user_id"; 
                    await _secretManagerService.AddSecretVersionAsync($"todoist-token-{userId}", accessToken);

                    await context.Response.WriteAsync("Successfully authenticated with Todoist! You can now close this window.");
                    return;
                }
            }
        }

        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("Error: Failed to exchange authorization code for an access token.");
    }
}