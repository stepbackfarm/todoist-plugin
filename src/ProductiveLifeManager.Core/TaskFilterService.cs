using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using ProductiveLifeManager.Core.Models;

namespace ProductiveLifeManager.Core
{
    /// <summary>
    /// Service for filtering Todoist tasks based on rule criteria.
    /// Applies task filter conditions to identify which tasks should be modified.
    /// </summary>
    public class TaskFilterService
    {
        /// <summary>
        /// Filters a collection of tasks based on the specified filter criteria.
        /// </summary>
        /// <param name="tasks">The JSON document containing all user tasks from Todoist API.</param>
        /// <param name="filter">The filter criteria specifying which tasks to select.</param>
        /// <returns>An enumerable collection of JsonElement objects representing the filtered tasks.</returns>
        /// <remarks>Currently implements basic label filtering. TODO: Expand to support more robust filtering conditions.</remarks>
        public IEnumerable<JsonElement> FilterTasks(JsonDocument tasks, TaskFilter filter)
        {
            var filteredTasks = new List<JsonElement>();
            foreach (var task in tasks.RootElement.EnumerateArray())
            {
                switch (filter.Type)
                {
                    case "tag":
                        if (task.GetProperty("labels").EnumerateArray().Any(l => l.GetString() == filter.Value))
                        {
                            filteredTasks.Add(task);
                        }
                        break;
                    case "project":
                        if (task.GetProperty("project_id").GetString() == filter.Value)
                        {
                            filteredTasks.Add(task);
                        }
                        break;
                }
            }
            return filteredTasks;
        }
    }
}
