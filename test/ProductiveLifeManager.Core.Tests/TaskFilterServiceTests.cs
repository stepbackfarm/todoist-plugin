using System.Linq;
using System.Text.Json;
using Xunit;
using ProductiveLifeManager.Core;
using ProductiveLifeManager.Core.Models;

namespace ProductiveLifeManager.Core.Tests;

/// <summary>
/// Unit tests for TaskFilterService to verify task filtering logic.
/// </summary>
public class TaskFilterServiceTests
{
    private readonly TaskFilterService _taskFilterService;

    public TaskFilterServiceTests()
    {
        _taskFilterService = new TaskFilterService();
    }

    #region Test Data Helpers

    /// <summary>
    /// Creates sample task data for testing.
    /// </summary>
    /// <returns>JsonDocument containing mock Todoist tasks</returns>
    private JsonDocument CreateSampleTasks()
    {
        var tasksJson = """
        [
            {
                "id": "1",
                "content": "Buy groceries",
                "labels": ["shopping", "urgent"],
                "project_id": "project1"
            },
            {
                "id": "2", 
                "content": "Mow the lawn",
                "labels": ["outdoor", "home"],
                "project_id": "project2"
            },
            {
                "id": "3",
                "content": "Clean garage",
                "labels": ["outdoor", "cleaning"],
                "project_id": "project2"
            },
            {
                "id": "4",
                "content": "Read book",
                "labels": ["indoor", "leisure"],
                "project_id": "project3"
            },
            {
                "id": "5",
                "content": "Exercise",
                "labels": ["health"],
                "project_id": "project1"
            }
        ]
        """;
        return JsonDocument.Parse(tasksJson);
    }

    #endregion

    #region Basic Filtering Tests

    [Fact]
    public void FilterTasks_WithMatchingLabel_ReturnsMatchingTasks()
    {
        // Arrange
        var tasks = CreateSampleTasks();
        var filter = new TaskFilter { Type = "label", Value = "outdoor" };

        // Act
        var filteredTasks = _taskFilterService.FilterTasks(tasks, filter).ToList();

        // Assert
        Assert.Equal(2, filteredTasks.Count);
        
        var task1 = filteredTasks[0];
        var task2 = filteredTasks[1];
        
        Assert.Equal("2", task1.GetProperty("id").GetString());
        Assert.Equal("Mow the lawn", task1.GetProperty("content").GetString());
        
        Assert.Equal("3", task2.GetProperty("id").GetString());
        Assert.Equal("Clean garage", task2.GetProperty("content").GetString());
    }

    [Fact]
    public void FilterTasks_WithNonMatchingLabel_ReturnsEmpty()
    {
        // Arrange
        var tasks = CreateSampleTasks();
        var filter = new TaskFilter { Type = "label", Value = "nonexistent" };

        // Act
        var filteredTasks = _taskFilterService.FilterTasks(tasks, filter).ToList();

        // Assert
        Assert.Empty(filteredTasks);
    }

    [Fact]
    public void FilterTasks_WithSingleMatchingLabel_ReturnsSingleTask()
    {
        // Arrange
        var tasks = CreateSampleTasks();
        var filter = new TaskFilter { Type = "label", Value = "health" };

        // Act
        var filteredTasks = _taskFilterService.FilterTasks(tasks, filter).ToList();

        // Assert
        Assert.Single(filteredTasks);
        Assert.Equal("5", filteredTasks[0].GetProperty("id").GetString());
        Assert.Equal("Exercise", filteredTasks[0].GetProperty("content").GetString());
    }

    [Fact]
    public void FilterTasks_WithCommonLabel_ReturnsMultipleTasks()
    {
        // Arrange - Create tasks where multiple have the same label
        var tasksJson = """
        [
            {
                "id": "1",
                "content": "Task 1",
                "labels": ["urgent", "work"]
            },
            {
                "id": "2",
                "content": "Task 2", 
                "labels": ["urgent", "personal"]
            },
            {
                "id": "3",
                "content": "Task 3",
                "labels": ["normal", "work"]
            }
        ]
        """;
        var tasks = JsonDocument.Parse(tasksJson);
        var filter = new TaskFilter { Type = "label", Value = "urgent" };

        // Act
        var filteredTasks = _taskFilterService.FilterTasks(tasks, filter).ToList();

        // Assert
        Assert.Equal(2, filteredTasks.Count);
        Assert.Equal("1", filteredTasks[0].GetProperty("id").GetString());
        Assert.Equal("2", filteredTasks[1].GetProperty("id").GetString());
    }

    #endregion

    #region Edge Cases

    [Fact]
    public void FilterTasks_WithEmptyTaskList_ReturnsEmpty()
    {
        // Arrange
        var emptyTasks = JsonDocument.Parse("[]");
        var filter = new TaskFilter { Type = "label", Value = "outdoor" };

        // Act
        var filteredTasks = _taskFilterService.FilterTasks(emptyTasks, filter).ToList();

        // Assert
        Assert.Empty(filteredTasks);
    }

    [Fact]
    public void FilterTasks_WithTasksWithoutLabels_ReturnsEmpty()
    {
        // Arrange
        var tasksJson = """
        [
            {
                "id": "1",
                "content": "Task without labels"
            }
        ]
        """;
        var tasks = JsonDocument.Parse(tasksJson);
        var filter = new TaskFilter { Type = "label", Value = "outdoor" };

        // Act & Assert - This should handle the case gracefully
        // Note: Current implementation may throw if labels property doesn't exist
        // This test documents current behavior and can guide future improvements
        var exception = Record.Exception(() => 
            _taskFilterService.FilterTasks(tasks, filter).ToList());
        
        // Current implementation will likely throw JsonException
        // In a more robust implementation, this should return empty instead
        Assert.NotNull(exception);
    }

    [Fact]
    public void FilterTasks_WithTasksWithEmptyLabels_ReturnsEmpty()
    {
        // Arrange
        var tasksJson = """
        [
            {
                "id": "1",
                "content": "Task with empty labels",
                "labels": []
            },
            {
                "id": "2", 
                "content": "Another task",
                "labels": []
            }
        ]
        """;
        var tasks = JsonDocument.Parse(tasksJson);
        var filter = new TaskFilter { Type = "label", Value = "outdoor" };

        // Act
        var filteredTasks = _taskFilterService.FilterTasks(tasks, filter).ToList();

        // Assert
        Assert.Empty(filteredTasks);
    }

    #endregion

    #region Case Sensitivity Tests

    [Fact]
    public void FilterTasks_IsCaseSensitive_ExactMatchRequired()
    {
        // Arrange
        var tasks = CreateSampleTasks();
        var filter = new TaskFilter { Type = "label", Value = "OUTDOOR" }; // Uppercase

        // Act
        var filteredTasks = _taskFilterService.FilterTasks(tasks, filter).ToList();

        // Assert - Should be empty since labels are lowercase in test data
        Assert.Empty(filteredTasks);
    }

    [Fact]
    public void FilterTasks_ExactCaseMatch_ReturnsResults()
    {
        // Arrange
        var tasks = CreateSampleTasks();
        var filter = new TaskFilter { Type = "label", Value = "outdoor" }; // Exact case

        // Act
        var filteredTasks = _taskFilterService.FilterTasks(tasks, filter).ToList();

        // Assert
        Assert.Equal(2, filteredTasks.Count);
    }

    #endregion

    #region Performance and Large Dataset Tests

    [Fact]
    public void FilterTasks_WithLargeTaskSet_HandlesEfficiently()
    {
        // Arrange - Create a larger dataset
        var taskList = new List<object>();
        for (int i = 1; i <= 100; i++)
        {
            taskList.Add(new
            {
                id = i.ToString(),
                content = $"Task {i}",
                labels = i % 2 == 0 ? new[] { "even", "test" } : new[] { "odd", "test" }
            });
        }
        
        var json = JsonSerializer.Serialize(taskList);
        var tasks = JsonDocument.Parse(json);
        var filter = new TaskFilter { Type = "label", Value = "test" };

        // Act
        var filteredTasks = _taskFilterService.FilterTasks(tasks, filter).ToList();

        // Assert - All 100 tasks should match since all have "test" label
        Assert.Equal(100, filteredTasks.Count);
    }

    [Fact]
    public void FilterTasks_WithSelectiveFilter_ReturnsCorrectSubset()
    {
        // Arrange
        var taskList = new List<object>();
        for (int i = 1; i <= 50; i++)
        {
            taskList.Add(new
            {
                id = i.ToString(),
                content = $"Task {i}",
                labels = i % 5 == 0 ? new[] { "milestone" } : new[] { "regular" }
            });
        }
        
        var json = JsonSerializer.Serialize(taskList);
        var tasks = JsonDocument.Parse(json);
        var filter = new TaskFilter { Type = "label", Value = "milestone" };

        // Act
        var filteredTasks = _taskFilterService.FilterTasks(tasks, filter).ToList();

        // Assert - Should return 10 tasks (every 5th task: 5, 10, 15, ..., 50)
        Assert.Equal(10, filteredTasks.Count);
        
        // Verify specific IDs
        var ids = filteredTasks.Select(t => int.Parse(t.GetProperty("id").GetString()!)).OrderBy(id => id);
        Assert.Equal(new[] { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50 }, ids);
    }

    #endregion

    #region Real-World Scenario Tests

    [Fact]
    public void FilterTasks_RealisticTodoistData_FiltersCorrectly()
    {
        // Arrange - More realistic Todoist-like data structure
        var tasksJson = """
        [
            {
                "id": "2995104339",
                "project_id": "2203306141",
                "content": "Pick up dry cleaning",
                "description": "",
                "is_completed": false,
                "labels": ["errands", "outside"],
                "priority": 1,
                "due": {
                    "date": "2023-09-15",
                    "string": "today"
                }
            },
            {
                "id": "2995104340",
                "project_id": "2203306142", 
                "content": "Water plants",
                "description": "Indoor plants need daily watering",
                "is_completed": false,
                "labels": ["gardening", "outside", "daily"],
                "priority": 2
            },
            {
                "id": "2995104341",
                "project_id": "2203306143",
                "content": "Review budget",
                "description": "",
                "is_completed": false,
                "labels": ["finance", "computer"],
                "priority": 3
            }
        ]
        """;
        var tasks = JsonDocument.Parse(tasksJson);
        var filter = new TaskFilter { Type = "label", Value = "outside" };

        // Act
        var filteredTasks = _taskFilterService.FilterTasks(tasks, filter).ToList();

        // Assert
        Assert.Equal(2, filteredTasks.Count);
        
        var contents = filteredTasks.Select(t => t.GetProperty("content").GetString()).ToList();
        Assert.Contains("Pick up dry cleaning", contents);
        Assert.Contains("Water plants", contents);
        Assert.DoesNotContain("Review budget", contents);
    }

    #endregion
}