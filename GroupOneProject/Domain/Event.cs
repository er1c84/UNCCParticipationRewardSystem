
using GroupOneProject.Contracts;

namespace GroupOneProject.Domain;

/// <summary>
/// Represents an event that can create activities and be associated
/// with one or more campus organizations.
/// </summary>
public class Event : IEventSignup
{
    public Guid EventId { get; }

    public string EventName { get; }

    public List<Guid> OrganizationIds { get; }

    private readonly ActivityRepository _activities;

    // Stores the IDs of students signed up for this event.
    private readonly HashSet<int> _signedUpStudentIds = new();
    
    public DateTime StartTime { get; }
    public DateTime EndTime { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Event"/> class.
    /// </summary>
    /// <param name="eventId">The unique global identifier (GUID) of the new event.</param>
    /// <param name="eventName">The name of the event.</param>
    /// <param name="organizationIds">
    /// The organizations associated with the event.
    /// </param>
    /// <param name="startTime">The start time of the activity.</param>
    /// <param name="endTime">The end time of the activity.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the event identifier is empty.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="organizationIds"/> is empty
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="eventName"/> or <paramref name="organizationIds"/> is null.
    /// </exception>
    public Event(Guid eventId, string eventName, List<Guid> organizationIds, DateTime startTime, DateTime endTime)
    {
        if (eventId == Guid.Empty)
        {
            throw new ArgumentException("An event identifier is required.", nameof(eventId));
        }
        if (String.IsNullOrEmpty(eventName))
        {
            throw new ArgumentNullException(nameof(eventName));
        }

        if (organizationIds == null)
        {
            throw new ArgumentNullException(nameof(organizationIds));
        }

        if (organizationIds.Count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(organizationIds));
        }
        if (endTime <= startTime) throw new ArgumentOutOfRangeException(nameof(endTime));
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(endTime, startTime, nameof(startTime));

        EventId = eventId;
        EventName = eventName;
        OrganizationIds = organizationIds;
        StartTime = startTime;
        EndTime = endTime;

        _activities = new ActivityRepository();
        AddActivity(new ActivityBuilder(Guid.NewGuid(), "Attend", "Attend the event").Build());
    }

    /// <summary>
    /// Signs a student up for this event.
    /// </summary>
    /// <param name="studentId">The ID of the student signing up.</param>
    /// <returns>
    /// True if the student was successfully registered.
    /// False if the student was already registered.
    /// </returns>
    public bool SignUp(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(studentId),
                "Student ID must be a positive number.");
        }

        return _signedUpStudentIds.Add(studentId);
    }

    /// <summary>
    /// Returns a copy of the IDs of all students signed up for this event.
    /// </summary>
    /// <returns>A collection of registered student IDs.</returns>
    public IReadOnlyCollection<int> GetSignedUpStudentIds()
    {
        return _signedUpStudentIds.ToArray();
    }

    /// <summary>
    /// Adds an activity to the repository, checking its times and updating them to match the event if they are null.
    /// </summary>
    /// <param name="activity">The activity to add to the repository.</param>
    /// <exception cref="ArgumentNullException"> Thrown when <paramref name="activity"/> is null. </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when an activity with the given activity's id already exists or start xor end time is null.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when activity times are outside event times.</exception>
    public void AddActivity(Activity activity)
    {
        
        if (activity.StartTime != null ^  activity.EndTime != null)
        {
            throw new ArgumentException("Activity start and end time both must be specified if one is input", nameof(activity.StartTime));
        }

        if (activity.StartTime != null)
        {
            if (activity.StartTime < StartTime || activity.EndTime > EndTime) throw new ArgumentOutOfRangeException(
                nameof(activity), "Activity times must be within event times.");
        }
        else
        {
            activity.SetStartAndEndTimes(StartTime, EndTime);
        }
        _activities.AddActivity(activity);
    }

    /// <summary> Returns a copy list of all activity objects. </summary>
    /// <returns> An IReadOnlyList of activities. </returns>
    public IReadOnlyList<Activity> GetAllActivities() => _activities.GetAll();

    /// <summary> Finds an activity with a given id. </summary>
    /// <param name="activityId">The id of the wanted activity.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when no activity with the specified id exists.
    /// </exception>
    public Activity FindActivity(Guid activityId)
    {
        return _activities.FindActivity(activityId);
    }

    /// <summary> Deletes an activity with a given id. </summary>
    /// <param name="activityId">The id of the intended activity to delete.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when no activity with the specified id exists.
    /// </exception>
    public void RemoveActivity(Guid activityId)
    {
        _activities.RemoveActivity(activityId);
    }


    private class ActivityRepository
    {
        private readonly List<Activity> _activities = new();

        /// <summary> Internal method to find if an activity with a given id exists. </summary>
        /// <param name="activityId">The id of the wanted activity.</param>
        /// <returns> True if the activity exists and false if it does not exist. </returns>
        private Boolean ContainsActivity(Guid activityId)
        {
            foreach (Activity act in _activities)
            {
                if (act.ActivityId == activityId)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary> Adds an activity to the repository. </summary>
        /// <param name="activity">The activity to add to the repository.</param>
        /// <exception cref="ArgumentNullException"> Thrown when <paramref name="activity"/> is null. </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when an activity with the given activity's id already exists.
        /// </exception>
        public void AddActivity(Activity activity)
        {
            if (activity == null) throw new ArgumentNullException(nameof(activity));

            if (ContainsActivity(activity.ActivityId))
            {
                throw new ArgumentException("An activity with this ID already exists.");
            }

            _activities.Add(activity);
        }

        /// <summary> Returns a copy list of all activity objects. </summary>
        /// <returns> An IReadOnlyList of activities. </returns>
        public IReadOnlyList<Activity> GetAll() => _activities.AsReadOnly();

        /// <summary> Finds an activity with a given id. </summary>
        /// <param name="activityId">The id of the wanted activity.</param>
        /// <exception cref="KeyNotFoundException">
        /// Thrown when no activity with the specified id exists.
        /// </exception>
        public Activity FindActivity(Guid activityId)
        {
            foreach (Activity act in _activities)
            {
                if (act.ActivityId == activityId)
                {
                    return act;
                }
            }

            throw new KeyNotFoundException($"Activity {activityId} was not found.");
        }

        /// <summary> Deletes an activity with a given id. </summary>
        /// <param name="activityId">The id of the intended activity to delete.</param>
        /// <exception cref="KeyNotFoundException">
        /// Thrown when no activity with the specified id exists.
        /// </exception>
        public void RemoveActivity(Guid activityId)
        {
            if (!ContainsActivity(activityId))
            {
                throw new KeyNotFoundException($"Activity {activityId} was not found.");
            }
            _activities.Remove(FindActivity(activityId));
        }
    }
}
