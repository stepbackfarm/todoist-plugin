namespace ProductiveLifeManager.Core.Models
{
    /// <summary>
    /// Base class for automation rules in the Productive Life Manager.
    /// Represents the common properties shared by all rule types.
    /// </summary>
    public class Rule
    {
        /// <summary>
        /// Gets or sets the unique identifier for this rule.
        /// </summary>
        public string? RuleId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who owns this rule.
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// Gets or sets the type of rule (e.g., "weather", "idle_time").
        /// </summary>
        public string? RuleType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this rule is active and should be evaluated.
        /// </summary>
        public bool IsEnabled { get; set; }
    }
}
