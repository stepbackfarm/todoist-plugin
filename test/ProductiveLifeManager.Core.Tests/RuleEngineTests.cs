using System.Text.Json;
using Xunit;
using ProductiveLifeManager.Core;
using ProductiveLifeManager.Core.Models;

namespace ProductiveLifeManager.Core.Tests;

/// <summary>
/// Unit tests for the RuleEngine class that evaluates weather-based automation rules.
/// </summary>
public class RuleEngineTests
{
    private readonly RuleEngine _ruleEngine;

    public RuleEngineTests()
    {
        _ruleEngine = new RuleEngine();
    }

    #region Test Data Helpers

    /// <summary>
    /// Creates sample weather data for testing.
    /// </summary>
    /// <param name="maxTemp">Maximum temperature in Fahrenheit</param>
    /// <param name="precipitationProbability">Precipitation probability (0-1)</param>
    /// <param name="windSpeed">Wind speed in mph</param>
    /// <param name="weatherCondition">Weather condition (e.g., "Clear", "Rain")</param>
    /// <returns>JsonDocument containing weather data</returns>
    private JsonDocument CreateWeatherData(double maxTemp = 75, double precipitationProbability = 0.1, double windSpeed = 5, string weatherCondition = "Clear")
    {
        var weatherJson = $$"""
        {
            "daily": [
                {
                    "temp": { "max": {{maxTemp}} },
                    "pop": {{precipitationProbability}},
                    "wind_speed": {{windSpeed}},
                    "weather": [{"main": "{{weatherCondition}}"}]
                }
            ]
        }
        """;
        return JsonDocument.Parse(weatherJson);
    }

    /// <summary>
    /// Creates a weather rule with specified conditions.
    /// </summary>
    /// <param name="logicalOperator">AND or OR</param>
    /// <param name="conditions">Array of conditions</param>
    /// <returns>WeatherRule for testing</returns>
    private WeatherRule CreateWeatherRule(string logicalOperator, params Condition[] conditions)
    {
        return new WeatherRule
        {
            RuleId = "test-rule",
            UserId = "test-user",
            RuleType = "weather",
            IsEnabled = true,
            Location = "90210",
            Trigger = new Trigger
            {
                LogicalOperator = logicalOperator,
                Conditions = conditions
            },
            Action = new ProductiveLifeManager.Core.Models.Action
            {
                TaskFilter = new TaskFilter { Type = "tag", Value = "outdoor" },
                Modification = new Modification { Type = "set_priority", Value = 4 }
            }
        };
    }

    #endregion

    #region Single Condition Tests

    [Fact]
    public void Evaluate_TemperatureGreaterThan_WhenTempIsHigher_ReturnsTrue()
    {
        // Arrange
        var weatherData = CreateWeatherData(maxTemp: 90);
        var rule = CreateWeatherRule("AND", 
            new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Evaluate_TemperatureGreaterThan_WhenTempIsLower_ReturnsFalse()
    {
        // Arrange
        var weatherData = CreateWeatherData(maxTemp: 80);
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Evaluate_TemperatureLessThan_WhenTempIsLower_ReturnsTrue()
    {
        // Arrange
        var weatherData = CreateWeatherData(maxTemp: 60);
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "temperature", Operator = "lt", Value = 70, Unit = "F" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Evaluate_TemperatureEquals_WhenTempMatches_ReturnsTrue()
    {
        // Arrange
        var weatherData = CreateWeatherData(maxTemp: 75);
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "temperature", Operator = "eq", Value = 75, Unit = "F" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Evaluate_PrecipitationProbability_ConvertsToPercentage()
    {
        // Arrange - API returns 0.2 (20%), rule checks for > 15%
        var weatherData = CreateWeatherData(precipitationProbability: 0.2);
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "precipitation_probability", Operator = "gt", Value = 15, Unit = "%" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Evaluate_WindSpeed_WorksCorrectly()
    {
        // Arrange
        var weatherData = CreateWeatherData(windSpeed: 15);
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "wind_speed", Operator = "gt", Value = 10, Unit = "mph" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Evaluate_UnknownMetric_ReturnsZero_FailsCondition()
    {
        // Arrange
        var weatherData = CreateWeatherData();
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "unknown_metric", Operator = "gt", Value = 1, Unit = "units" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.False(result); // Unknown metrics return 0, so 0 > 1 = false
    }

    [Fact]
    public void Evaluate_UnknownOperator_ReturnsFalse()
    {
        // Arrange
        var weatherData = CreateWeatherData(maxTemp: 80);
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "temperature", Operator = "unknown", Value = 70, Unit = "F" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.False(result);
    }

    #endregion

    #region Multiple Conditions with AND Logic

    [Fact]
    public void Evaluate_AND_AllConditionsTrue_ReturnsTrue()
    {
        // Arrange - Hot and low precipitation probability
        var weatherData = CreateWeatherData(maxTemp: 90, precipitationProbability: 0.05);
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" },
            new Condition { Metric = "precipitation_probability", Operator = "lt", Value = 20, Unit = "%" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Evaluate_AND_OneConditionFalse_ReturnsFalse()
    {
        // Arrange - Hot but high precipitation probability
        var weatherData = CreateWeatherData(maxTemp: 90, precipitationProbability: 0.8);
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" },
            new Condition { Metric = "precipitation_probability", Operator = "lt", Value = 20, Unit = "%" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Evaluate_AND_AllConditionsFalse_ReturnsFalse()
    {
        // Arrange - Cool and high precipitation probability
        var weatherData = CreateWeatherData(maxTemp: 70, precipitationProbability: 0.8);
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" },
            new Condition { Metric = "precipitation_probability", Operator = "lt", Value = 20, Unit = "%" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.False(result);
    }

    #endregion

    #region Multiple Conditions with OR Logic

    [Fact]
    public void Evaluate_OR_OneConditionTrue_ReturnsTrue()
    {
        // Arrange - Hot but high precipitation (one condition true)
        var weatherData = CreateWeatherData(maxTemp: 90, precipitationProbability: 0.8);
        var rule = CreateWeatherRule("OR",
            new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" },
            new Condition { Metric = "precipitation_probability", Operator = "lt", Value = 20, Unit = "%" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Evaluate_OR_AllConditionsTrue_ReturnsTrue()
    {
        // Arrange - Hot and low precipitation (all conditions true)
        var weatherData = CreateWeatherData(maxTemp: 90, precipitationProbability: 0.05);
        var rule = CreateWeatherRule("OR",
            new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" },
            new Condition { Metric = "precipitation_probability", Operator = "lt", Value = 20, Unit = "%" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Evaluate_OR_AllConditionsFalse_ReturnsFalse()
    {
        // Arrange - Cool and high precipitation (no conditions true)
        var weatherData = CreateWeatherData(maxTemp: 70, precipitationProbability: 0.8);
        var rule = CreateWeatherRule("OR",
            new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" },
            new Condition { Metric = "precipitation_probability", Operator = "lt", Value = 20, Unit = "%" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.False(result);
    }

    #endregion

    #region Complex Multi-Condition Tests

    [Fact]
    public void Evaluate_ComplexRule_HotDryWindyWeather_ReturnsTrue()
    {
        // Arrange - Perfect outdoor work weather: hot, dry, not too windy
        var weatherData = CreateWeatherData(maxTemp: 88, precipitationProbability: 0.1, windSpeed: 8);
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" },
            new Condition { Metric = "precipitation_probability", Operator = "lt", Value = 20, Unit = "%" },
            new Condition { Metric = "wind_speed", Operator = "lt", Value = 15, Unit = "mph" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Evaluate_ComplexRule_EitherHotOrWindy_ReturnsTrue()
    {
        // Arrange - Either hot OR windy conditions for different activities
        var weatherData = CreateWeatherData(maxTemp: 70, precipitationProbability: 0.1, windSpeed: 20);
        var rule = CreateWeatherRule("OR",
            new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" },
            new Condition { Metric = "wind_speed", Operator = "gt", Value = 15, Unit = "mph" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result); // Windy condition is true (20 > 15)
    }

    #endregion

    #region Edge Cases and Error Handling

    [Fact]
    public void Evaluate_NullRule_ReturnsFalse()
    {
        // Arrange
        var weatherData = CreateWeatherData();
        WeatherRule? rule = null;

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Evaluate_RuleWithNullTrigger_ReturnsFalse()
    {
        // Arrange
        var weatherData = CreateWeatherData();
        var rule = new WeatherRule
        {
            RuleId = "test",
            Trigger = null
        };

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Evaluate_RuleWithNullConditions_ReturnsFalse()
    {
        // Arrange
        var weatherData = CreateWeatherData();
        var rule = new WeatherRule
        {
            RuleId = "test",
            Trigger = new Trigger
            {
                LogicalOperator = "AND",
                Conditions = null
            }
        };

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Evaluate_RuleWithEmptyConditions_ReturnsFalse()
    {
        // Arrange
        var weatherData = CreateWeatherData();
        var rule = CreateWeatherRule("AND");

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Evaluate_UnknownLogicalOperator_DefaultsToOR()
    {
        // Arrange - Unknown operator should default to OR behavior
        var weatherData = CreateWeatherData(maxTemp: 90, precipitationProbability: 0.8);
        var rule = CreateWeatherRule("UNKNOWN",
            new Condition { Metric = "temperature", Operator = "gt", Value = 85, Unit = "F" },
            new Condition { Metric = "precipitation_probability", Operator = "lt", Value = 20, Unit = "%" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result); // Should behave like OR - temperature condition is true
    }

    #endregion

    #region Real-World Scenario Tests

    [Fact]
    public void Evaluate_OutdoorGardeningWeather_PerfectConditions()
    {
        // Arrange - Great weather for outdoor gardening
        var weatherData = CreateWeatherData(maxTemp: 78, precipitationProbability: 0.0, windSpeed: 3);
        var rule = CreateWeatherRule("AND",
            new Condition { Metric = "temperature", Operator = "gt", Value = 65, Unit = "F" },
            new Condition { Metric = "temperature", Operator = "lt", Value = 85, Unit = "F" },
            new Condition { Metric = "precipitation_probability", Operator = "eq", Value = 0, Unit = "%" },
            new Condition { Metric = "wind_speed", Operator = "lt", Value = 10, Unit = "mph" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Evaluate_IndoorCleaningWeather_RainyDay()
    {
        // Arrange - Rainy day, good for indoor tasks
        var weatherData = CreateWeatherData(maxTemp: 72, precipitationProbability: 0.9, windSpeed: 12);
        var rule = CreateWeatherRule("OR",
            new Condition { Metric = "precipitation_probability", Operator = "gt", Value = 80, Unit = "%" },
            new Condition { Metric = "temperature", Operator = "lt", Value = 50, Unit = "F" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result); // 90% > 80% precipitation probability
    }

    [Fact]
    public void Evaluate_EmergencyPreparation_SevereWeather()
    {
        // Arrange - Severe weather conditions requiring emergency prep
        var weatherData = CreateWeatherData(maxTemp: 95, precipitationProbability: 0.85, windSpeed: 35);
        var rule = CreateWeatherRule("OR",
            new Condition { Metric = "temperature", Operator = "gt", Value = 100, Unit = "F" },
            new Condition { Metric = "wind_speed", Operator = "gt", Value = 30, Unit = "mph" },
            new Condition { Metric = "precipitation_probability", Operator = "gt", Value = 80, Unit = "%" });

        // Act
        var result = _ruleEngine.Evaluate(rule, weatherData);

        // Assert
        Assert.True(result); // Both wind speed and precipitation conditions are true
    }

    #endregion
}