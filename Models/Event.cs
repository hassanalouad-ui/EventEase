namespace EventEase.Models
{
    /// <summary>
    /// Represents an event in the EventEase application
    /// </summary>
    public class Event
    {
        /// <summary>
        /// Unique identifier for the event
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the event
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Date and time when the event takes place
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Location where the event will be held
        /// </summary>
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Detailed description of the event
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Category of the event (e.g., Corporate, Social, Conference)
        /// </summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Maximum number of attendees allowed
        /// </summary>
        public int Capacity { get; set; }

        /// <summary>
        /// Number of currently registered attendees
        /// </summary>
        public int RegisteredAttendees { get; set; }
    }
}
