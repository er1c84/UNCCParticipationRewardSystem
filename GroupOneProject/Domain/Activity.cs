namespace GroupOneProject.Domain;

public class Activity
{
    public int EventId { get; private set; }
    public int PointValue { get; private set; }
    public String Name { get; private set; }
    public String Description { get; private set; }
    public DateTime? StartTime { get; private set; }
    public DateTime? EndTime { get; private set; }
    public String? LocationInVenue { get; private set; }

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