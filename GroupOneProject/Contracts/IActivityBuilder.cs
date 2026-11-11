using GroupOneProject.Domain;

namespace GroupOneProject.Contracts;

/// <summary>
/// Facilitates creation of an Activity using a Builder method
/// </summary>
public interface IActivityBuilder
{
    /// <summary>
    /// Sets the point value of the activity
    /// </summary>
    /// <param name="pointValue">The activity's new point value</param>
    /// /// <exception cref="ArgumentOutOfRangeException">Thrown when the given point value is not within expected range</exception>
    public IActivityBuilder SetPointValue(int pointValue);
    /// <summary>
    /// Sets the start and end times of the activity
    /// </summary>
    /// <param name="startTime">The activity's start time</param>
    /// <param name="endTime">The activity's end time</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the given end time is not later than the start time</exception>
    public IActivityBuilder SetActivityTimes(DateTime startTime, DateTime endTime);
    /// <summary>
    /// Sets the location of the activity
    /// </summary>
    /// <param name="locationInVenue">The activity's location in the venue</param>
    /// <exception cref="ArgumentException"> Thrown when given location is empty. </exception>
    public IActivityBuilder SetLocationInVenue(String locationInVenue);
    /// <summary>
    /// Finishes construction of the activity
    /// </summary>
    public Activity Build();
}