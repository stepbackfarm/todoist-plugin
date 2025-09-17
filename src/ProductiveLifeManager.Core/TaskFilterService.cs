using System.Collections.Generic;
using System.Text.Json;
using ProductiveLifeManager.Core.Models;

namespace ProductiveLifeManager.Core
{
    public class TaskFilterService
    {
        public IEnumerable<JsonElement> FilterTasks(JsonDocument tasks, TaskFilter filter)
        {
            var filteredTasks = new List<JsonElement>();
            foreach (var task in tasks.RootElement.EnumerateArray())
            {
                // TODO: Implement more robust filtering
                if (task.GetProperty("labels").EnumerateArray().Any(l => l.GetString() == filter.Value))
                {
                    filteredTasks.Add(task);
                }
            }
            return filteredTasks;
        }
    }
}
