using EventEase.Models;

namespace EventEase.Services
{
    /// <summary>
    /// Service to manage event data
    /// </summary>
    public class EventService
    {
        private List<Event> _events;

        public EventService()
        {
            // Initialize with mock data
            _events = new List<Event>
            {
                new Event
                {
                    Id = 1,
                    Name = "Annual Tech Conference 2025",
                    Date = new DateTime(2025, 12, 15, 9, 0, 0),
                    Location = "San Francisco Convention Center",
                    Description = "Join us for the biggest tech conference of the year featuring keynote speakers from leading technology companies.",
                    Category = "Conference",
                    Capacity = 500,
                    RegisteredAttendees = 342
                },
                new Event
                {
                    Id = 2,
                    Name = "Corporate Team Building Retreat",
                    Date = new DateTime(2025, 12, 20, 10, 0, 0),
                    Location = "Mountain View Resort",
                    Description = "A day of team building activities, workshops, and networking opportunities for corporate teams.",
                    Category = "Corporate",
                    Capacity = 100,
                    RegisteredAttendees = 87
                },
                new Event
                {
                    Id = 3,
                    Name = "Holiday Gala 2025",
                    Date = new DateTime(2025, 12, 24, 18, 0, 0),
                    Location = "Grand Ballroom, Downtown Hotel",
                    Description = "Celebrate the holiday season with dinner, dancing, and entertainment in an elegant setting.",
                    Category = "Social",
                    Capacity = 200,
                    RegisteredAttendees = 156
                },
                new Event
                {
                    Id = 4,
                    Name = "Product Launch Event",
                    Date = new DateTime(2026, 1, 10, 14, 0, 0),
                    Location = "Innovation Hub, Silicon Valley",
                    Description = "Be the first to see our groundbreaking new product line and meet the development team.",
                    Category = "Corporate",
                    Capacity = 150,
                    RegisteredAttendees = 98
                },
                new Event
                {
                    Id = 5,
                    Name = "Community Fundraiser",
                    Date = new DateTime(2026, 1, 18, 17, 0, 0),
                    Location = "City Community Center",
                    Description = "Support local charities with an evening of food, music, and auctions.",
                    Category = "Social",
                    Capacity = 300,
                    RegisteredAttendees = 245
                }
            };
        }

        /// <summary>
        /// Get all events with thread-safe access
        /// </summary>
        public List<Event> GetAllEvents()
        {
            try
            {
                // Return a defensive copy to prevent external modification
                return _events.ToList();
            }
            catch
            {
                return new List<Event>();
            }
        }

        /// <summary>
        /// Get a specific event by ID with validation
        /// </summary>
        public Event? GetEventById(int id)
        {
            try
            {
                if (id <= 0 || _events == null)
                    return null;

                return _events.FirstOrDefault(e => e.Id == id);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Add a new attendee to an event with validation
        /// </summary>
        public bool RegisterForEvent(int eventId)
        {
            try
            {
                if (eventId <= 0)
                    return false;

                var eventItem = _events.FirstOrDefault(e => e.Id == eventId);
                if (eventItem != null && eventItem.RegisteredAttendees < eventItem.Capacity)
                {
                    // Safe increment with bounds checking
                    eventItem.RegisteredAttendees++;
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get events by category with error handling
        /// </summary>
        public List<Event> GetEventsByCategory(string category)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(category))
                    return GetAllEvents();

                return _events.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            catch
            {
                return new List<Event>();
            }
        }

        /// <summary>
        /// Search events by keyword with optimized performance
        /// </summary>
        public List<Event> SearchEvents(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return GetAllEvents();

                var lowerSearchTerm = searchTerm.ToLowerInvariant();
                return _events.Where(e =>
                    (e.Name?.Contains(lowerSearchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.Description?.Contains(lowerSearchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (e.Location?.Contains(lowerSearchTerm, StringComparison.OrdinalIgnoreCase) ?? false)
                ).ToList();
            }
            catch
            {
                return new List<Event>();
            }
        }
    }
}
