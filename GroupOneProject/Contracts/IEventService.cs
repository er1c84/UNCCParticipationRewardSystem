using GroupOneProject.Domain;

namespace GroupOneProject.Contracts;

public interface IEventService
{
    /// <summary> Adds an event to the repository. </summary>
    /// <param name="ev">The event to add to the repository.</param>
    /// <exception cref="ArgumentNullException"> Thrown when <paramref name="ev"/> is null. </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when an event with the given event's id already exists.
    /// </exception>
    public void AddEvent(Event ev);

    /// <summary> Finds an event with a given id. </summary>
    /// <param name="eventId">The id of the wanted event.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when no event with the specified id exists.
    /// </exception>
    public Event GetEvent(Guid eventId);

    /// <summary> Returns a copy list of all event objects. </summary>
    /// <returns> An IReadOnlyList of events. </returns>
    public IReadOnlyList<Event> GetAllEvents();

    /// <summary> Deletes an event with a given id. </summary>
    /// <param name="eventId">The id of the intended event to delete.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when no event with the specified id exists.
    /// </exception>
    public void RemoveEvent(Guid eventId);

    /// <summary> Adds an activity to the repository. </summary>
    /// <param name="eventId">The id of the event the activity is in.</param>
    /// <param name="activity">The activity to add to the repository.</param>
    /// <exception cref="ArgumentNullException"> Thrown when <paramref name="activity"/> is null. </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when an activity with the given activity's id already exists.
    /// </exception>
    public void AddActivity(Guid eventId, Activity activity);

    /// <summary> Finds an activity with a given id. </summary>
    /// <param name="eventId">The id of the event the activity is in.</param>
    /// <param name="activityId">The id of the wanted activity.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when no activity with the specified id exists.
    /// </exception>
    public Activity GetActivity(Guid eventId, Guid activityId);

    /// <summary> Returns a copy list of all activity objects. </summary>
    /// <param name="eventId">The id of the event the activity is in.</param>
    /// <returns> An IReadOnlyList of activities. </returns>
    public IReadOnlyList<Activity> GetAllActivities(Guid eventId);

    /// <summary> Deletes an activity with a given id. </summary>
    /// <param name="eventId">The id of the event the activity is in.</param>
    /// <param name="activityId">The id of the intended activity to delete.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when no event or activity with the specified id exists.
    /// </exception>
    public void RemoveActivity(Guid eventId, Guid activityId);
}