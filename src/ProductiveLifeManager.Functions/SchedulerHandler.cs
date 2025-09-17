using Google.Cloud.Firestore;
using Google.Cloud.Functions.Framework;
using Microsoft.Extensions.Logging;
using ProductiveLifeManager.Core;
using ProductiveLifeManager.Core.Clients;
using ProductiveLifeManager.Core.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ProductiveLifeManager.Functions
{
    /// <summary>
    /// Google Cloud Function triggered by Cloud Scheduler to process weather-based automation rules.
    /// Executes the main business logic for evaluating rules and updating tasks.
    /// </summary>
    public class SchedulerHandler : ICloudEventFunction
    {
        private readonly ILogger<SchedulerHandler> _logger;
        private readonly FirestoreDb _firestoreDb;
        private readonly SecretManagerService _secretManagerService;
        private readonly GeocodeClient _geocodeClient;
        private readonly OpenWeatherMapClient _openWeatherMapClient;
        private readonly TaskFilterService _taskFilterService;
        private readonly TaskUpdateService _taskUpdateService;
        private readonly RuleEngine _ruleEngine;

        public SchedulerHandler(
            ILogger<SchedulerHandler> logger,
            FirestoreDb firestoreDb,
            SecretManagerService secretManagerService,
            GeocodeClient geocodeClient,
            OpenWeatherMapClient openWeatherMapClient,
            TaskFilterService taskFilterService,
            TaskUpdateService taskUpdateService,
            RuleEngine ruleEngine)
        {
            _logger = logger;
            _firestoreDb = firestoreDb;
            _secretManagerService = secretManagerService;
            _geocodeClient = geocodeClient;
            _openWeatherMapClient = openWeatherMapClient;
            _taskFilterService = taskFilterService;
            _taskUpdateService = taskUpdateService;
            _ruleEngine = ruleEngine;
        }

        public async Task HandleAsync(CloudNative.CloudEvents.CloudEvent cloudEvent, System.Threading.CancellationToken cancellationToken)
        {
            _logger.LogInformation("Scheduler function triggered.");

            var usersSnapshot = await _firestoreDb.Collection("users").GetSnapshotAsync();
            foreach (var userDoc in usersSnapshot.Documents)
            {
                var user = userDoc.ConvertTo<User>();
                _logger.LogInformation($"Processing user {user.Id}");

                var rulesSnapshot = await _firestoreDb.Collection("rules").WhereEqualTo("UserId", user.Id).GetSnapshotAsync();
                foreach (var ruleDoc in rulesSnapshot.Documents)
                {
                    var rule = ruleDoc.ConvertTo<WeatherRule>();
                    if (!rule.IsEnabled) continue;

                    var apiToken = await _secretManagerService.GetSecretVersionAsync($"todoist-token-{user.Id}");
                    var todoistClient = new TodoistClient(new System.Net.Http.HttpClient(), apiToken);

                    var (latitude, longitude) = await _geocodeClient.GetCoordinatesAsync(rule.Location);
                    var weatherData = await _openWeatherMapClient.GetWeatherDataAsync(latitude, longitude);

                    if (_ruleEngine.Evaluate(rule, weatherData))
                    {
                        var tasks = await todoistClient.GetTasksAsync();
                        var filteredTasks = _taskFilterService.FilterTasks(tasks, rule.Action.TaskFilter);
                        foreach (var task in filteredTasks)
                        {
                            await _taskUpdateService.UpdateTaskAsync(task, rule.Action.Modification);
                        }
                    }
                }
            }
        }
    }
}
