namespace GroupOneProject.Domain;

/// <summary>
/// Represents an event that can create activities and be associated
/// with one or more campus organizations.
/// </summary>
public class Event
{
    /// <summary>
    /// Gets the unique identifier of the event.
    /// </summary>
    public int EventId { get; }

    /// <summary>
    /// Gets or sets the name of the event.
    /// </summary>
    public string EventName { get; private set; }

    private List<int> OrganizationIds;

    /// <summary>
    /// Initializes a new instance of the <see cref="Event"/> class.
    /// </summary>
    /// <param name="eventId">The unique identifier of the event.</param>
    /// <param name="eventName">The name of the event.</param>
    /// <param name="organizationIds">
    /// The organizations associated with the event.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="eventId"/> is negative or when
    /// <paramref name="organizationIds"/> is empty.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="eventName"/> or
    /// <paramref name="organizationIds"/> is null.
    /// </exception>
    public Event(int eventId, string eventName, List<int> organizationIds)
    {
        if (eventId < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(eventId));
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
        
        CreateActivity("Attend", "Attend the event", EventId);
    }

    /// <summary>
    /// Creates an activity associated with this event.
    /// </summary>
    /// <param name="name">The name of the activity.</param>
    /// <param name="description">A description of the activity.</param>
    /// <param name="pointValue">
    /// The number of points awarded for completing the activity.
    /// </param>
    /// <param name="startTime">The start time of the activity, this is optional.</param>
    /// <param name="endTime">The end time of the activity, this is optional.</param>
    /// <param name="locationInVenue">
    /// The optional location where the activity takes place.
    /// </param>
    /// <returns>
    /// A new <see cref="Activity"/> associated with this event.
    /// </returns>
    public Activity CreateActivity(
        string name,
        string description,
        int? pointValue = null,
        DateTime? startTime = null,
        DateTime? endTime = null,
        string? locationInVenue = null)
    {
        return new Activity(
            EventId,
            pointValue,
            name,
            description,
            startTime,
            endTime,
            locationInVenue
        );
    }
}