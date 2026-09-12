namespace GroupOneProject.Domain;

public class Event
{
    
    int EventId { get; }
    public string EventName { get; private set; }
    private List<int> Organizations;

    Event(int eventId, string eventName, List<int> organizations)
    {
        if (eventId < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(eventId));
        }

        if (String.IsNullOrEmpty(eventName))
        {
            throw new ArgumentNullException(nameof(eventName));
        }

        if (organizations == null)
        {
            throw new ArgumentNullException(nameof(organizations));
        }

        if (organizations.Count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(organizations));
        }

        EventId = eventId;
        EventName = eventName;
        Organizations = organizations;
    }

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