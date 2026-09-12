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

    public Activity(int eventId, int pointValue,  String name, String description, 
        DateTime? startTime, DateTime? endTime,  String? locationInVenue)
    {
        EventId = eventId;
        PointValue = pointValue;
        Name = name;
        Description = description;
        StartTime = startTime;
        EndTime = endTime;
        LocationInVenue = locationInVenue;
    }
}