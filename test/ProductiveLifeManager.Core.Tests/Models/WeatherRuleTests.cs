using System.Text.Json;
using Xunit;
using ProductiveLifeManager.Core.Models;

namespace ProductiveLifeManager.Core.Tests.Models;

/// <summary>
/// Unit tests for WeatherRule and related model classes to ensure proper serialization and validation.
/// </summary>
public class WeatherRuleTests
{
    #region Serialization Tests

    [Fact]
    public void WeatherRule_JsonSerialization_RoundTrip_PreservesData()
    {
        // Arrange
        var originalRule = CreateCompleteWeatherRule();

        // Act - Serialize to JSON and back
        var json = JsonSerializer.Serialize(originalRule);
        var deserializedRule = JsonSerializer.Deserialize<WeatherRule>(json);

        // Assert
        Assert.NotNull(deserializedRule);
        Assert.Equal(originalRule.RuleId, deserializedRule.RuleId);
        Assert.Equal(originalRule.UserId, deserializedRule.UserId);
        Assert.Equal(originalRule.RuleType, deserializedRule.RuleType);
        Assert.Equal(originalRule.IsEnabled, deserializedRule.IsEnabled);
        Assert.Equal(originalRule.Location, deserializedRule.Location);
        
        // Verify Trigger
        Assert.NotNull(deserializedRule.Trigger);
        Assert.Equal(originalRule.Trigger.LogicalOperator, deserializedRule.Trigger.LogicalOperator);
        Assert.NotNull(deserializedRule.Trigger.Conditions);
        Assert.Equal(originalRule.Trigger.Conditions.Length, deserializedRule.Trigger.Conditions.Length);
        
        // Verify first condition
        var originalCondition = originalRule.Trigger.Conditions[0];
        var deserializedCondition = deserializedRule.Trigger.Conditions[0];
        Assert.Equal(originalCondition.Metric, deserializedCondition.Metric);
        Assert.Equal(originalCondition.Operator, deserializedCondition.Operator);
        Assert.Equal(originalCondition.Value, deserializedCondition.Value);
        Assert.Equal(originalCondition.Unit, deserializedCondition.Unit);
        
        // Verify Action
        Assert.NotNull(deserializedRule.Action);
        Assert.NotNull(deserializedRule.Action.TaskFilter);
        Assert.Equal(originalRule.Action.TaskFilter.Type, deserializedRule.Action.TaskFilter.Type);
        Assert.Equal(originalRule.Action.TaskFilter.Value, deserializedRule.Action.TaskFilter.Value);
        
        Assert.NotNull(deserializedRule.Action.Modification);
        Assert.Equal(originalRule.Action.Modification.Type, deserializedRule.Action.Modification.Type);
    }

    [Fact]
    public void WeatherRule_EmptyRule_SerializesWithNullProperties()
    {
        // Arrange
        var emptyRule = new WeatherRule();

        // Act
        var json = JsonSerializer.Serialize(emptyRule);
        var deserializedRule = JsonSerializer.Deserialize<WeatherRule>(json);

        // Assert
        Assert.NotNull(deserializedRule);
        Assert.Null(deserializedRule.RuleId);
        Assert.Null(deserializedRule.UserId);
        Assert.Null(deserializedRule.RuleType);
        Assert.False(deserializedRule.IsEnabled);
        Assert.Null(deserializedRule.Location);
        Assert.Null(deserializedRule.Trigger);
        Assert.Null(deserializedRule.Action);
    }

    #endregion

    #region Property Assignment Tests

    [Fact]
    public void WeatherRule_PropertyAssignments_WorkCorrectly()
    {
        // Arrange & Act
        var rule = new WeatherRule
        {
            RuleId = "test-123",
            UserId = "user-456",
            RuleType = "weather",
            IsEnabled = true,
            Location = "90210"
        };

        // Assert
        Assert.Equal("test-123", rule.RuleId);
        Assert.Equal("user-456", rule.UserId);
        Assert.Equal("weather", rule.RuleType);
        Assert.True(rule.IsEnabled);
        Assert.Equal("90210", rule.Location);
    }

    [Fact]
    public void Trigger_PropertyAssignments_WorkCorrectly()
    {
        // Arrange & Act
        var trigger = new Trigger
        {
            LogicalOperator = "AND",
            Conditions = new[]
            {
                new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" }
            }
        };

        // Assert
        Assert.Equal("AND", trigger.LogicalOperator);
        Assert.NotNull(trigger.Conditions);
        Assert.Single(trigger.Conditions);
        Assert.Equal("temperature", trigger.Conditions[0].Metric);
    }

    [Fact]
    public void Condition_PropertyAssignments_WorkCorrectly()
    {
        // Arrange & Act
        var condition = new Condition
        {
            Metric = "wind_speed",
            Operator = "lt",
            Value = 15.5,
            Unit = "mph"
        };

        // Assert
        Assert.Equal("wind_speed", condition.Metric);
        Assert.Equal("lt", condition.Operator);
        Assert.Equal(15.5, condition.Value);
        Assert.Equal("mph", condition.Unit);
    }

    [Fact]
    public void Action_PropertyAssignments_WorkCorrectly()
    {
        // Arrange & Act
        var action = new ProductiveLifeManager.Core.Models.Action
        {
            TaskFilter = new TaskFilter { Type = "label", Value = "outdoor" },
            Modification = new Modification { Type = "set_priority", Value = 4 }
        };

        // Assert
        Assert.NotNull(action.TaskFilter);
        Assert.Equal("label", action.TaskFilter.Type);
        Assert.Equal("outdoor", action.TaskFilter.Value);
        
        Assert.NotNull(action.Modification);
        Assert.Equal("set_priority", action.Modification.Type);
        Assert.Equal(4, action.Modification.Value);
    }

    [Fact]
    public void TaskFilter_PropertyAssignments_WorkCorrectly()
    {
        // Arrange & Act
        var filter = new TaskFilter
        {
            Type = "project",
            Value = "home-maintenance"
        };

        // Assert
        Assert.Equal("project", filter.Type);
        Assert.Equal("home-maintenance", filter.Value);
    }

    [Fact]
    public void Modification_PropertyAssignments_WorkCorrectly()
    {
        // Arrange & Act
        var modification = new Modification
        {
            Type = "reschedule",
            Value = "tomorrow"
        };

        // Assert
        Assert.Equal("reschedule", modification.Type);
        Assert.Equal("tomorrow", modification.Value);
    }

    #endregion

    #region Inheritance Tests

    [Fact]
    public void WeatherRule_InheritsFromRule_HasBaseProperties()
    {
        // Arrange
        var weatherRule = new WeatherRule
        {
            RuleId = "weather-1",
            UserId = "user-1",
            RuleType = "weather",
            IsEnabled = true
        };

        // Act - Cast to base type
        Rule baseRule = weatherRule;

        // Assert
        Assert.Equal("weather-1", baseRule.RuleId);
        Assert.Equal("user-1", baseRule.UserId);
        Assert.Equal("weather", baseRule.RuleType);
        Assert.True(baseRule.IsEnabled);
    }

    [Fact]
    public void WeatherRule_CanBeStoredAsRule_MaintainsSpecificProperties()
    {
        // Arrange
        var weatherRule = new WeatherRule
        {
            RuleId = "weather-1",
            Location = "12345",
            Trigger = new Trigger { LogicalOperator = "OR" }
        };

        // Act - Store as base type and cast back
        Rule baseRule = weatherRule;
        var castBackRule = (WeatherRule)baseRule;

        // Assert
        Assert.Equal("12345", castBackRule.Location);
        Assert.NotNull(castBackRule.Trigger);
        Assert.Equal("OR", castBackRule.Trigger.LogicalOperator);
    }

    #endregion

    #region Complex Object Tests

    [Fact]
    public void WeatherRule_WithMultipleConditions_HandlesComplexity()
    {
        // Arrange
        var rule = new WeatherRule
        {
            RuleId = "complex-rule",
            Trigger = new Trigger
            {
                LogicalOperator = "AND",
                Conditions = new[]
                {
                    new Condition { Metric = "temperature", Operator = "gt", Value = 70, Unit = "F" },
                    new Condition { Metric = "temperature", Operator = "lt", Value = 90, Unit = "F" },
                    new Condition { Metric = "precipitation_probability", Operator = "lt", Value = 30, Unit = "%" },
                    new Condition { Metric = "wind_speed", Operator = "lt", Value = 20, Unit = "mph" }
                }
            }
        };

        // Act & Assert
        Assert.Equal("complex-rule", rule.RuleId);
        Assert.NotNull(rule.Trigger);
        Assert.Equal("AND", rule.Trigger.LogicalOperator);
        Assert.NotNull(rule.Trigger.Conditions);
        Assert.Equal(4, rule.Trigger.Conditions.Length);
        
        // Verify each condition
        var conditions = rule.Trigger.Conditions;
        Assert.Equal("temperature", conditions[0].Metric);
        Assert.Equal("gt", conditions[0].Operator);
        Assert.Equal(70, conditions[0].Value);
        
        Assert.Equal("temperature", conditions[1].Metric);
        Assert.Equal("lt", conditions[1].Operator);
        Assert.Equal(90, conditions[1].Value);
        
        Assert.Equal("precipitation_probability", conditions[2].Metric);
        Assert.Equal("wind_speed", conditions[3].Metric);
    }

    [Fact]
    public void Modification_WithObjectValue_HandlesComplexValues()
    {
        // Arrange & Act
        var modification = new Modification
        {
            Type = "update_multiple",
            Value = new { priority = 4, due_date = "tomorrow", labels = new[] { "urgent", "outdoor" } }
        };

        // Assert
        Assert.Equal("update_multiple", modification.Type);
        Assert.NotNull(modification.Value);
        
        // Serialize to verify complex object handling
        var json = JsonSerializer.Serialize(modification);
        Assert.Contains("priority", json);
        Assert.Contains("due_date", json);
        Assert.Contains("labels", json);
    }

    #endregion

    #region Edge Cases

    [Fact]
    public void WeatherRule_WithNullValues_HandlesGracefully()
    {
        // Arrange & Act
        var rule = new WeatherRule
        {
            RuleId = null,
            UserId = null,
            RuleType = null,
            Location = null,
            Trigger = null,
            Action = null
        };

        // Assert - Should not throw exceptions
        Assert.Null(rule.RuleId);
        Assert.Null(rule.UserId);
        Assert.Null(rule.RuleType);
        Assert.Null(rule.Location);
        Assert.Null(rule.Trigger);
        Assert.Null(rule.Action);
        Assert.False(rule.IsEnabled); // Default value
    }

    [Fact]
    public void Condition_WithZeroValue_HandlesCorrectly()
    {
        // Arrange & Act
        var condition = new Condition
        {
            Metric = "precipitation_probability",
            Operator = "eq",
            Value = 0,
            Unit = "%"
        };

        // Assert
        Assert.Equal(0, condition.Value);
        Assert.Equal("eq", condition.Operator);
    }

    [Fact]
    public void Condition_WithNegativeValue_HandlesCorrectly()
    {
        // Arrange & Act
        var condition = new Condition
        {
            Metric = "temperature",
            Operator = "gt",
            Value = -10,
            Unit = "F"
        };

        // Assert
        Assert.Equal(-10, condition.Value);
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Creates a complete WeatherRule with all properties populated for testing.
    /// </summary>
    /// <returns>A fully populated WeatherRule</returns>
    private static WeatherRule CreateCompleteWeatherRule()
    {
        return new WeatherRule
        {
            RuleId = "rule-12345",
            UserId = "user-67890",
            RuleType = "weather",
            IsEnabled = true,
            Location = "90210",
            Trigger = new Trigger
            {
                LogicalOperator = "AND",
                Conditions = new[]
                {
                    new Condition
                    {
                        Metric = "temperature",
                        Operator = "gt",
                        Value = 85,
                        Unit = "F"
                    },
                    new Condition
                    {
                        Metric = "precipitation_probability",
                        Operator = "lt",
                        Value = 20,
                        Unit = "%"
                    }
                }
            },
            Action = new ProductiveLifeManager.Core.Models.Action
            {
                TaskFilter = new TaskFilter
                {
                    Type = "tag",
                    Value = "outdoor"
                },
                Modification = new Modification
                {
                    Type = "set_priority",
                    Value = 4
                }
            }
        };
    }

    #endregion
}