
namespace GroupOneProject.Domain;

/// <summary>
/// Records one student's participation in one activity at a particular time.
/// </summary>
/// <remarks>
/// Class invariants: the identifier is not empty, the student and activity are present,
/// and the participation time is not in the future.
/// </remarks>
public class ParticipationRecord
{
    /// <summary>
    /// Initializes a participation record in a valid state.
    /// </summary>
    /// <param name="id">The record's stable identifier.</param>
    /// <param name="student">The student who participated.</param>
    /// <param name="activity">The activity the student took part in.</param>
    /// <param name="occurredAt">The date and time at which participation occurred.</param>
    /// <param name="eventId">The ID of the event associated with the activity, when available.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the identifier is empty.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the student or activity is null.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the participation time is in the future or not within activity times.
    /// </exception>
    public ParticipationRecord(
        Guid id,
        Student student,
        Activity activity,
        DateTime occurredAt,
        Guid? eventId = null)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("A participation-record identifier is required.", nameof(id));
        }

        ArgumentNullException.ThrowIfNull(student);
        ArgumentNullException.ThrowIfNull(activity);

        if (occurredAt > DateTime.Now)
        {
            throw new ArgumentOutOfRangeException(
                nameof(occurredAt),
                "Participation cannot be recorded in the future.");
        }
        
        if (activity.StartTime != null && (activity.StartTime > occurredAt || activity.EndTime < occurredAt))
        {
            throw new ArgumentOutOfRangeException( nameof(activity),"Participation not within activity times");
        }

        // NEW: Validate the event ID when one is provided.
        if (eventId == Guid.Empty)
        {
            throw new ArgumentException(
                "An event identifier cannot be empty.",
                nameof(eventId));
        }

        Id = id;
        Student = student;
        Activity = activity;
        OccurredAt = occurredAt;

        // NEW: Store the associated event ID.
        EventId = eventId;
    }

    /// <summary>
    /// Gets the stable identifier used by repositories.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Gets the student composed into this participation record.
    /// </summary>
    public Student Student { get; }

    /// <summary>
    /// Gets the activity composed into this participation record.
    /// </summary>
    public Activity Activity { get; }

    /// <summary>
    /// Gets the time at which the participation occurred.
    /// </summary>
    public DateTime OccurredAt { get; }

    /// <summary>
    /// Gets the points currently supplied by the activity.
    /// </summary>
    public int AwardedPoints => Activity.PointValue;

    /// <summary>
    /// Gets the event associated with this participation record.
    /// </summary>
    public Guid? EventId { get; }

    /// <summary>
    /// Returns a concise record description for console output.
    /// </summary>
    /// <returns>The student, Activity, date, time, and awarded points.</returns>
    public override string ToString()
    {
        String time = OccurredAt.ToString("HH:mm");
        return $"{Student.Name} | {Activity.Name} | {OccurredAt.Date} | {time} | " +
               $"{AwardedPoints} points";
    }
}
