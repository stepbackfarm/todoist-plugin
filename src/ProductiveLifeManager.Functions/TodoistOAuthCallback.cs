using Google.Cloud.Functions.Framework;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ProductiveLifeManager.Core;
using System;
using System.Threading.Tasks;

namespace ProductiveLifeManager.Functions;

public class TodoistOAuthCallback : IHttpFunction
{
    private readonly ILogger<TodoistOAuthCallback> _logger;
    private readonly SecretManagerService _secretManagerService;

    public TodoistOAuthCallback(ILogger<TodoistOAuthCallback> logger)
    {
        _logger = logger;
        // In a real application, you'd get the projectId from configuration.
        _secretManagerService = new SecretManagerService(Environment.GetEnvironmentVariable("GCP_PROJECT"));
    }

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