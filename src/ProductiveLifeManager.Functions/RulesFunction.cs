using Google.Cloud.Functions.Framework;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ProductiveLifeManager.Core.Models;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProductiveLifeManager.Functions
{
    public class RulesFunction : IHttpFunction
    {
        private readonly ILogger<RulesFunction> _logger;

        public RulesFunction(ILogger<RulesFunction> logger)
        {
            _logger = logger;
        }

        public async Task HandleAsync(HttpContext context)
        {
            _logger.LogInformation("Rules function invoked.");

            switch (context.Request.Method)
            {
                case "POST":
                    await HandlePost(context);
                    break;
                case "GET":
                    await HandleGet(context);
                    break;
                case "PUT":
                    // TODO: Implement PUT
                    break;
                case "DELETE":
                    // TODO: Implement DELETE
                    break;
                default:
                    context.Response.StatusCode = 405;
                    await context.Response.WriteAsync("Method Not Allowed");
                    break;
            }
        }

        private async Task HandleGet(HttpContext context)
        {
            _logger.LogInformation("Handling GET request.");

            // TODO: Replace with actual database retrieval
            var rules = new[]
            {
                new WeatherRule { RuleId = "1", RuleType = "weather", Location = "90210" },
                new WeatherRule { RuleId = "2", RuleType = "weather", Location = "10001" }
            };

            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(rules));
        }

        private async Task HandlePost(HttpContext context)
        {
            _logger.LogInformation("Handling POST request.");

            try
            {
                var rule = await JsonSerializer.DeserializeAsync<WeatherRule>(context.Request.Body);
                // TODO: Save the rule to the database.
                _logger.LogInformation($"Received rule: {JsonSerializer.Serialize(rule)}");

                context.Response.StatusCode = 201; // Created
                await context.Response.WriteAsync("Rule created successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating rule.");
                context.Response.StatusCode = 400; // Bad Request
                await context.Response.WriteAsync("Error creating rule.");
            }
        }
    }
}
