namespace ProductiveLifeManager.Core.Models
{
    public class WeatherRule : Rule
    {
        public string? Location { get; set; }
        public Trigger? Trigger { get; set; }
        public Action? Action { get; set; }
    }

    public class Trigger
    {
        public string? LogicalOperator { get; set; }
        public Condition[]? Conditions { get; set; }
    }

    public class Condition
    {
        public string? Metric { get; set; }
        public string? Operator { get; set; }
        public double Value { get; set; }
        public string? Unit { get; set; }
    }

    public class Action
    {
        public TaskFilter? TaskFilter { get; set; }
        public Modification? Modification { get; set; }
    }

    public class TaskFilter
    {
        public string? Type { get; set; }
        public string? Value { get; set; }
    }

    public class Modification
    {
        public string? Type { get; set; }
        public object? Value { get; set; }
    }
}
