using Google.Cloud.Firestore;
using Google.Cloud.Functions.Framework;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ProductiveLifeManager.Core.Models;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProductiveLifeManager.Functions
{
    /// <summary>
    /// Google Cloud Function for managing weather automation rules.
    /// Provides CRUD operations for user-defined rules via HTTP endpoints.
    /// </summary>
    public class RulesFunction : IHttpFunction
    {
        private readonly ILogger<RulesFunction> _logger;
        private readonly FirestoreDb _firestoreDb;

        /// <summary>
        /// Initializes a new instance of the RulesFunction.
        /// </summary>
        /// <param name="logger">The logger for recording function execution information.</param>
        /// <param name="firestoreDb">The Firestore database instance.</param>
        public RulesFunction(ILogger<RulesFunction> logger, FirestoreDb firestoreDb)
        {
            _logger = logger;
            _firestoreDb = firestoreDb;
        }

        /// <summary>
        /// Handles HTTP requests for rule management operations.
        /// Supports GET (retrieve rules), POST (create rules), PUT (update rules), and DELETE (remove rules).
        /// </summary>
        /// <param name="context">The HTTP context containing request and response information.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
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
                    await HandlePut(context);
                    break;
                case "DELETE":
                    await HandleDelete(context);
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
            var snapshot = await _firestoreDb.Collection("rules").GetSnapshotAsync();
            var rules = snapshot.Documents.Select(doc => doc.ConvertTo<WeatherRule>()).ToList();
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(rules));
        }

        private async Task HandlePost(HttpContext context)
        {
            _logger.LogInformation("Handling POST request.");

            try
            {
                var rule = await JsonSerializer.DeserializeAsync<WeatherRule>(context.Request.Body);
                var docRef = await _firestoreDb.Collection("rules").AddAsync(rule);
                rule.RuleId = docRef.Id;
                await docRef.SetAsync(rule, SetOptions.MergeAll);

                context.Response.StatusCode = 201; // Created
                await context.Response.WriteAsync(JsonSerializer.Serialize(rule));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating rule.");
                context.Response.StatusCode = 400; // Bad Request
                await context.Response.WriteAsync("Error creating rule.");
            }
        }

        private async Task HandlePut(HttpContext context)
        {
            _logger.LogInformation("Handling PUT request.");
            string ruleId = context.Request.Query["id"];
            if (string.IsNullOrEmpty(ruleId))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Rule ID is required.");
                return;
            }

            try
            {
                var rule = await JsonSerializer.DeserializeAsync<WeatherRule>(context.Request.Body);
                rule.RuleId = ruleId;
                await _firestoreDb.Collection("rules").Document(ruleId).SetAsync(rule, SetOptions.MergeAll);

                context.Response.StatusCode = 200;
                await context.Response.WriteAsync("Rule updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating rule.");
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Error updating rule.");
            }
        }

        private async Task HandleDelete(HttpContext context)
        {
            _logger.LogInformation("Handling DELETE request.");
            string ruleId = context.Request.Query["id"];
            if (string.IsNullOrEmpty(ruleId))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Rule ID is required.");
                return;
            }

            try
            {
                await _firestoreDb.Collection("rules").Document(ruleId).DeleteAsync();
                context.Response.StatusCode = 200;
                await context.Response.WriteAsync("Rule deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting rule.");
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Error deleting rule.");
            }
        }
    }
}
