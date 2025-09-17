using System.Text.Json;
using System.Threading.Tasks;
using ProductiveLifeManager.Core.Clients;
using ProductiveLifeManager.Core.Models;

namespace ProductiveLifeManager.Core
{
    public class TaskUpdateService
    {
        private readonly TodoistClient _todoistClient;

        public TaskUpdateService(TodoistClient todoistClient)
        {
            _todoistClient = todoistClient;
        }

        public async Task UpdateTaskAsync(JsonElement task, Modification modification)
        {
            var taskId = task.GetProperty("id").GetString();
            // TODO: Implement the actual update logic
            // await _todoistClient.UpdateTaskAsync(taskId, modification);
        }
    }
}
