namespace EventEase.Services
{
    /// <summary>
    /// Tracks user session data and registrations for the current browser session.
    /// </summary>
    public class UserSessionService
    {
        private readonly HashSet<int> _registeredEventIds = new();

        public string? UserName { get; private set; }
        public string? Email { get; private set; }

        public void SetUserProfile(string? name, string? email)
        {
            UserName = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        }

        public void AddRegistration(int eventId)
        {
            if (eventId > 0)
            {
                _registeredEventIds.Add(eventId);
            }
        }

        public bool IsRegistered(int eventId) => eventId > 0 && _registeredEventIds.Contains(eventId);

        public int RegisteredCount => _registeredEventIds.Count;

        public IReadOnlyCollection<int> RegisteredEventIds => _registeredEventIds;
    }
}
