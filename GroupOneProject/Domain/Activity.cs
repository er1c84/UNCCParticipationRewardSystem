using GroupOneProject.Contracts;

namespace GroupOneProject.Domain;

public class Activity
{
    public Guid ActivityId { get; }
    public String Name { get; }
    public String Description { get; }
    public int PointValue { get; }
    public DateTime? StartTime { get; private set;  }
    public DateTime? EndTime { get; private set; }
    public String? LocationInVenue { get; }
    
    public IReadOnlyList<IParticipationRule>  Rules { get; }
    
    /// <summary>
    /// Creates a new Activity.
    /// </summary>
    /// <param name="activityId">The unique global identifier (GUID) of the new activity.</param>
    /// <param name="pointValue">
    /// The points that would be given to a student that participates in the activity. (default=10)
    /// </param>
    /// <param name="name">The name of the activity.</param>
    /// <param name="description">The description of the activity.</param>
    /// <param name="startTime">The start time of the activity.</param>
    /// <param name="endTime">The end time of the activity.</param>
    /// <param name="locationInVenue">The location of the activity within the event.</param>
    /// <param name="rules">The rules that the activity must follow.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when activityId is empty, activity name is empty, activity description is empty,
    /// or if only one activity start or end time is specified.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when event id is less than one, point value is less than 1, or end time is not later than start time.
    /// </exception>
    public Activity(Guid activityId,  String name, String description,  int pointValue = 10,
        DateTime? startTime = null, DateTime? endTime = null,  String? locationInVenue = null, IReadOnlyList<IParticipationRule>? rules = null)
    {
        if (activityId == Guid.Empty)
        {
            throw new ArgumentException("An activity identifier is required.", nameof(activityId));
        }
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Activity name is empty", nameof(name));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Activity description is empty", nameof(description));
        if (pointValue <= 0) throw new ArgumentOutOfRangeException(nameof(pointValue));
        if (startTime != null ^  endTime != null)
        {
            throw new ArgumentException("Activity start and end time both must be specified if one is input", nameof(startTime));
        }
        if (endTime != null && endTime <= startTime) throw new ArgumentOutOfRangeException(nameof(endTime));
        
        ActivityId = activityId;
        PointValue = pointValue;
        Name = name;
        Description = description;
        StartTime = startTime;
        EndTime = endTime;
        LocationInVenue = locationInVenue;
        Rules = (rules ?? Array.Empty<IParticipationRule>()).ToList().AsReadOnly();
    }
    
    /// <summary> Sets activity start and end times. </summary>
    /// <param name="startTime">The start time of the activity.</param>
    /// <param name="endTime">The end time of the activity.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when end time is not later than start time.
    /// </exception>
    public void SetStartAndEndTimes(DateTime startTime, DateTime endTime)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(endTime, startTime, nameof(startTime));
        
        StartTime = startTime;
        EndTime = endTime;
    }
}