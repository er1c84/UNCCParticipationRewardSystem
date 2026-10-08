namespace GroupOneProject.Domain;

/// <summary>
/// Represents an event that can create activities and be associated
/// with one or more campus organizations.
/// </summary>
public class Event
{
    public Guid EventId { get; }

    public string EventName { get; }

    private List<Guid> OrganizationIds;
    
    private readonly ActivityRepository _activities;

    /// <summary>
    /// Initializes a new instance of the <see cref="Event"/> class.
    /// </summary>
    /// <param name="eventId">The unique global identifier (GUID) of the new event.</param>
    /// <param name="eventName">The name of the event.</param>
    /// <param name="organizationIds">
    /// The organizations associated with the event.
    /// </param>
    /// <exception cref="ArgumentException">
    /// Thrown when the event identifier is empty.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="organizationIds"/> is empty
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="eventName"/> or <paramref name="organizationIds"/> is null.
    /// </exception>
    public Event(Guid eventId, string eventName, List<Guid> organizationIds)
    {
        if (eventId == Guid.Empty)
        {
            throw new ArgumentException("An event identifier is required.", nameof(eventId));
        }
        if (String.IsNullOrEmpty(eventName))
        {
            throw new ArgumentNullException(nameof(eventName));
        }

        if (organizationIds == null)
        {
            throw new ArgumentNullException(nameof(organizationIds));
        }

        if (organizationIds.Count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(organizationIds));
        }

        EventId = eventId;
        EventName = eventName;
        OrganizationIds = organizationIds;

        _activities = new ActivityRepository();
        _activities.AddActivity(new Activity(EventId, Guid.NewGuid(), "Attend", "Attend the event"));
    }
    
    /// <summary> Adds an activity to the repository. </summary>
    /// <param name="activity">The activity to add to the repository.</param>
    public void AddActivity(Activity activity)
    {
        _activities.AddActivity(activity);
    }

    /// <summary> Returns a copied iterable list of activities. </summary>
    /// <returns> An IReadOnlyList of activities. </returns>
    public IReadOnlyList<Activity> GetAllActivities() => _activities.GetAll();
    
    /// <summary> Finds an activity with a given id. </summary>
    /// <param name="activityId">The id of the wanted activity.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when no activity with the specified id exists.
    /// </exception>
    public Activity FindActivity(Guid activityId)
    {
        return _activities.FindActivity(activityId);
    }
    
    /// <summary> Deletes an activity with a given id. </summary>
    /// <param name="activityId">The id of the intended activity to delete.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when no activity with the specified id exists.
    /// </exception>
    public void RemoveActivity(Guid activityId)
    {
        _activities.RemoveActivity(activityId);
    }

    
    private class ActivityRepository
    {
        private readonly List<Activity> _activities = new();
        
        /// <summary> Adds an activity to the repository. </summary>
        /// <param name="activity">The activity to add to the repository.</param>
        /// <exception cref="ArgumentNullException"> Thrown when <paramref name="activity"/> is null. </exception>
        public void AddActivity(Activity activity)
        {
            if (activity == null) throw new ArgumentNullException(nameof(activity));
            _activities.Add(activity);
        }

        /// <summary> Returns a copied iterable list of activities. </summary>
        /// <returns> An IReadOnlyList of activities. </returns>
        public IReadOnlyList<Activity> GetAll() => _activities.ToList();
        
        /// <summary> Finds an activity with a given id. </summary>
        /// <param name="activityId">The id of the wanted activity.</param>
        /// <exception cref="KeyNotFoundException">
        /// Thrown when no activity with the specified id exists.
        /// </exception>
        public Activity FindActivity(Guid activityId)
        {
            foreach (Activity act in _activities)
            {
                if (act.ActivityId == activityId)
                {
                    return act;
                }
            }

            throw new KeyNotFoundException($"Activity {activityId} was not found.");
        }

        /// <summary> Deletes an activity with a given id. </summary>
        /// <param name="activityId">The id of the intended activity to delete.</param>
        /// <exception cref="KeyNotFoundException">
        /// Thrown when no activity with the specified id exists.
        /// </exception>
        public void RemoveActivity(Guid activityId)
        {
            Activity activity = FindActivity(activityId);
            _activities.Remove(activity);
        }
    }
}