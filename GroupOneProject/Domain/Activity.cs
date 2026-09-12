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
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Activity description is empty", nameof(description));
        EventId = eventId;
        if (pointValue >= 1) PointValue = pointValue ?? 0;
        else PointValue = 10;
        
        Name = name;
        Description = description;
        StartTime = startTime;
        EndTime = endTime;
        LocationInVenue = locationInVenue;
    }
}