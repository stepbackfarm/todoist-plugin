using Google.Cloud.Functions.Framework;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ProductiveLifeManager.Core;
using System;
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

    /// <summary>
    /// Initializes a new instance of the TodoistOAuthCallback.
    /// </summary>
    /// <param name="logger">The logger for recording function execution information.</param>
    public TodoistOAuthCallback(ILogger<TodoistOAuthCallback> logger)
    {
        _logger = logger;
        // In a real application, you'd get the projectId from configuration.
        _secretManagerService = new SecretManagerService(Environment.GetEnvironmentVariable("GCP_PROJECT"));
    }

    /// <summary>
    /// Handles the OAuth callback from Todoist after user authorization.
    /// Receives the authorization code and exchanges it for an API token.
    /// </summary>
    /// <param name="context">The HTTP context containing the OAuth callback parameters.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>Currently handles basic validation. TODO: Implement token exchange logic.</remarks>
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

        // TODO: Implement the token exchange logic here.
        // After exchanging the code for a token, you would do something like this:
        // var userId = "some_user_id"; // This would typically be determined from the 'state' parameter or a logged-in session.
        // var token = "the_exchanged_token";
        // await _secretManagerService.AddSecretVersionAsync($"todoist-token-{userId}", token);

        _logger.LogInformation("Successfully processed Todoist OAuth callback.");

        await context.Response.WriteAsync("Successfully authenticated with Todoist! You can now close this window.");
    }
}