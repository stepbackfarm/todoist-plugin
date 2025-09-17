namespace ProductiveLifeManager.Core.Models
{
    public class Rule
    {
        public string? RuleId { get; set; }
        public string? UserId { get; set; }
        public string? RuleType { get; set; }
        public bool IsEnabled { get; set; }
    }
}
