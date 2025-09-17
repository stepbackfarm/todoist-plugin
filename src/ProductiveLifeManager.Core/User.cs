namespace ProductiveLifeManager.Core
{
    /// <summary>
    /// Represents a user of the Productive Life Manager system.
    /// Contains user identification and authentication information.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Gets or sets the unique identifier for this user.
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// Gets or sets the user's Todoist API token for authenticating with the Todoist API.
        /// This is stored securely and used for making API calls on behalf of the user.
        /// </summary>
        public string? TodoistApiToken { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when this user account was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
