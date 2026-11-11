using GroupOneProject.Contracts;

namespace GroupOneProject.Domain;

public class ActivityBuilder : IActivityBuilder
{
    private Guid _activityId;
    private String _name;
    private String _description;
    private int _pointValue = 10;
    private DateTime? _startTime;
    private DateTime? _endTime;
    private String? _locationInVenue;
        
    /// <summary>
    /// Instantiates an ActivityBuilder with required fields.
    /// </summary>
    /// <param name="activityId">The unique global identifier (GUID) of the new activity.</param>
    /// <param name="name">The name of the activity.</param>
    /// <param name="description">The description of the activity.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when activityId is empty, activity name is empty, or activity description is empty.
    /// </exception>
    public ActivityBuilder(Guid activityId, String name, String description)
    {
        if (activityId == Guid.Empty)
        {
            throw new ArgumentException("An activity identifier is required.", nameof(activityId));
        }
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Activity name is empty", nameof(name));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Activity description is empty", nameof(description));
        
        _activityId = activityId;
        _name = name;
        _description = description;
    }

    public IActivityBuilder SetPointValue(int pointValue)
    {
        if (pointValue <= 0) throw new ArgumentOutOfRangeException(nameof(pointValue));
        _pointValue = pointValue;
        return this;
    }
        
    public IActivityBuilder SetActivityTimes(DateTime startTime, DateTime endTime)
    {
        if (endTime <= startTime) throw new ArgumentOutOfRangeException(nameof(endTime));
        _startTime = startTime;
        _endTime = endTime;
        return this;
    }

    public IActivityBuilder SetLocationInVenue(String locationInVenue)
    {
        if (string.IsNullOrWhiteSpace(locationInVenue)) throw new ArgumentException("Location given is empty", nameof(locationInVenue));
        _locationInVenue = locationInVenue;
        return this;
    }
        
    public Activity Build()
    {
        return new Activity(
            _activityId,
            _name,
            _description,
            _pointValue,
            _startTime,
            _endTime,
            _locationInVenue);
    }
}