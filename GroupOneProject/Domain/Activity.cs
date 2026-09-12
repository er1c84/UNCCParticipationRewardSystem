namespace GroupOneProject.Domain;

public class Activity
{
    /// <summary>Publicly gets the associated unique event id.</summary>
    public int EventId { get; private set; }
    /// <summary>Publicly gets the point value of the activity</summary>
    public int PointValue { get; private set; }
    /// <summary>Publicly gets the activity name.</summary>
    public String Name { get; private set; }
    /// <summary>Publicly gets the activity description.</summary>
    public String Description { get; private set; }
    /// <summary>Publicly gets the activity start time.</summary>
    public DateTime? StartTime { get; private set; }
    /// <summary>Publicly gets the activity end time.</summary>
    public DateTime? EndTime { get; private set; }
    /// <summary>Publicly gets the location in the venue.</summary>
    public String? LocationInVenue { get; private set; }
    
    /// <summary>
    /// Creates a new Activity.
    /// </summary>
    /// <param name="eventId">The unique global identifier (GUID) of the event.</param>
    /// <param name="pointValue">The points that would be given to a student that participates in the activity.</param>
    /// <param name="name">The name of the activity.</param>
    /// <param name="description">The description of the activity.</param>
    /// <param name="startTime">The start time of the activity.</param>
    /// <param name="endTime">The end time of the activity.</param>
    /// <param name="locationInVenue">The location of the activity within the event.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when activity name is empty, activity description is empty,
    /// or if only one activity start or end time is specified.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when event id is less than one, point value is less than 1, or end time is not later than start time.
    /// </exception>
    public Activity(int eventId, int? pointValue,  String name, String description, 
        DateTime? startTime, DateTime? endTime,  String? locationInVenue)
    {
        if (eventId <= 0) throw new ArgumentOutOfRangeException(nameof(eventId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Activity name is empty", nameof(name));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Activity description is empty", nameof(description));
        if (pointValue <= 0) throw new ArgumentOutOfRangeException(nameof(pointValue));
        if (startTime != null ^  endTime != null)
        {
            throw new ArgumentException("Activity start and end time both must be specified if one is input", nameof(startTime));
        }
        if (endTime != null && endTime <= startTime) throw new ArgumentOutOfRangeException(nameof(endTime));
        
        EventId = eventId;
        PointValue = pointValue ?? 10;
        Name = name;
        Description = description;
        StartTime = startTime;
        EndTime = endTime;
        LocationInVenue = locationInVenue;
    }
}