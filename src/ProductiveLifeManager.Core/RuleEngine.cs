using ProductiveLifeManager.Core.Models;
using System.Linq;
using System.Text.Json;

namespace ProductiveLifeManager.Core
{
    /// <summary>
    /// Evaluates weather-based rules against current weather data to determine if actions should be triggered.
    /// </summary>
    public class RuleEngine
    {
        /// <summary>
        /// Evaluates a weather rule against the provided weather data.
        /// </summary>
        /// <param name="rule">The weather rule to evaluate, containing trigger conditions and actions.</param>
        /// <param name="weatherData">The weather data JSON document from the OpenWeatherMap API.</param>
        /// <returns>True if all rule conditions are met and the rule should trigger; otherwise, false.</returns>
        public bool Evaluate(WeatherRule rule, JsonDocument weatherData)
        {
            if (rule?.Trigger?.Conditions == null || rule.Trigger.Conditions.Length == 0)
            {
                return false;
            }

            var results = new List<bool>();
            foreach (var condition in rule.Trigger.Conditions)
            {
                var weatherValue = GetWeatherValue(weatherData, condition.Metric);
                results.Add(Compare(weatherValue, condition.Operator, condition.Value));
            }

            if (rule.Trigger.LogicalOperator == "AND")
            {
                return results.All(r => r);
            }
            else
            {
                return results.Any(r => r);
            }
        }

        private double GetWeatherValue(JsonDocument weatherData, string metric)
        {
            var dailyForecast = weatherData.RootElement.GetProperty("daily")[0];
            switch (metric)
            {
                case "temperature":
                    return dailyForecast.GetProperty("temp").GetProperty("max").GetDouble();
                case "precipitation_probability":
                    return dailyForecast.GetProperty("pop").GetDouble() * 100; // Convert to percentage
                case "wind_speed":
                    return dailyForecast.GetProperty("wind_speed").GetDouble();
                default:
                    return 0;
            }
        }

        private bool Compare(double weatherValue, string op, double ruleValue)
        {
            switch (op)
            {
                case "gt": return weatherValue > ruleValue;
                case "lt": return weatherValue < ruleValue;
                case "eq": return weatherValue == ruleValue;
                default: return false;
            }
        }
    }
}
