namespace ProductiveLifeManager.Core.Models
{
    /// <summary>
    /// Represents a weather-based automation rule that triggers task modifications based on weather conditions.
    /// </summary>
    public class WeatherRule : Rule
    {
        /// <summary>
        /// Gets or sets the location (zip code) for which weather data should be retrieved.
        /// </summary>
        public string? Location { get; set; }

        /// <summary>
        /// Gets or sets the weather conditions that must be met for this rule to trigger.
        /// </summary>
        public Trigger? Trigger { get; set; }

        /// <summary>
        /// Gets or sets the action to perform when the trigger conditions are met.
        /// </summary>
        public Action? Action { get; set; }
    }

    /// <summary>
    /// Defines the weather conditions that must be met for a rule to trigger.
    /// </summary>
    public class Trigger
    {
        /// <summary>
        /// Gets or sets the logical operator for combining multiple conditions ("AND" or "OR").
        /// </summary>
        public string? LogicalOperator { get; set; }

        /// <summary>
        /// Gets or sets the array of weather conditions to evaluate.
        /// </summary>
        public Condition[]? Conditions { get; set; }
    }

    /// <summary>
    /// Represents a single weather condition to evaluate (e.g., temperature > 85°F).
    /// </summary>
    public class Condition
    {
        /// <summary>
        /// Gets or sets the weather metric to check (e.g., "temperature", "precipitation_probability").
        /// </summary>
        public string? Metric { get; set; }

        /// <summary>
        /// Gets or sets the comparison operator ("gt" for greater than, "lt" for less than, "eq" for equals).
        /// </summary>
        public string? Operator { get; set; }

        /// <summary>
        /// Gets or sets the numeric value to compare against.
        /// </summary>
        public double Value { get; set; }

        /// <summary>
        /// Gets or sets the unit of measurement (e.g., "F" for Fahrenheit, "%" for percentage).
        /// </summary>
        public string? Unit { get; set; }
    }

    /// <summary>
    /// Defines what action to take when trigger conditions are met.
    /// </summary>
    public class Action
    {
        /// <summary>
        /// Gets or sets the filter criteria for selecting which tasks to modify.
        /// </summary>
        public TaskFilter? TaskFilter { get; set; }

        /// <summary>
        /// Gets or sets the modification to apply to the filtered tasks.
        /// </summary>
        public Modification? Modification { get; set; }
    }

    /// <summary>
    /// Specifies criteria for filtering Todoist tasks.
    /// </summary>
    public class TaskFilter
    {
        /// <summary>
        /// Gets or sets the type of filter (e.g., "tag", "project").
        /// </summary>
        public string? Type { get; set; }

        /// <summary>
        /// Gets or sets the filter value (e.g., tag name, project name).
        /// </summary>
        public string? Value { get; set; }
    }

    /// <summary>
    /// Specifies how to modify tasks when rule conditions are met.
    /// </summary>
    public class Modification
    {
        /// <summary>
        /// Gets or sets the type of modification (e.g., "set_priority", "reschedule").
        /// </summary>
        public string? Type { get; set; }

        /// <summary>
        /// Gets or sets the modification value (e.g., priority level, new due date).
        /// </summary>
        public object? Value { get; set; }
    }
}
