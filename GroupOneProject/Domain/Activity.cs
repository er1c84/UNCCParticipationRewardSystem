using GroupOneProject.Contracts;

namespace GroupOneProject.Domain;

public class Activity
{
    public Guid ActivityId { get; }
    public String Name { get; }
    public String Description { get; }
    public int PointValue { get; }
    public DateTime? StartTime { get; }
    public DateTime? EndTime { get; }
    public String? LocationInVenue { get; }
    
    /// <summary>
    /// Creates a new Activity.
    /// </summary>
    /// <param name="activityId">The unique global identifier (GUID) of the new activity.</param>
    /// <param name="name">The name of the activity.</param>
    /// <param name="description">The description of the activity.</param>
    /// <param name="pointValue">
    /// The points that would be given to a student that participates in the activity. (default=10)
    /// </param>
    /// <param name="startTime">The start time of the activity.</param>
    /// <param name="endTime">The end time of the activity.</param>
    /// <param name="locationInVenue">The location of the activity within the event.</param>
    public Activity(Guid activityId,  String name, String description,  int pointValue = 10,
        DateTime? startTime = null, DateTime? endTime = null,  String? locationInVenue = null)
    {
        ActivityId = activityId;
        PointValue = pointValue;
        Name = name;
        Description = description;
        StartTime = startTime;
        EndTime = endTime;
        LocationInVenue = locationInVenue;
    }

    /// <summary>
    /// Instantiates an ActivityBuilder with required fields.
    /// </summary>
    /// <param name="activityId">The unique global identifier (GUID) of the new activity.</param>
    /// <param name="name">The name of the activity.</param>
    /// <param name="description">The description of the activity.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when activityId is empty, activity name is empty, or activity description is empty.
    /// </exception>
    public ActivityBuilder Builder(Guid activityId, String name, String description)
    {
        return new ActivityBuilder(activityId, name, description);
    }
    
}