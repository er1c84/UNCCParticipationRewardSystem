using GroupOneProject.Domain;

namespace GroupOneProject.Contracts;

public interface IEventManager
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

    /// <summary>
    /// Signs a student up for an existing event.
    /// </summary>
    /// <param name="eventId">The ID of the event.</param>
    /// <param name="studentId">The ID of the student signing up.</param>
    /// <returns>
    /// True if signup succeeds, false if the student is already registered.
    /// </returns>
    public bool SignUpStudent(Guid eventId, int studentId);

    /// <summary>
    /// Gets the IDs of students registered for an event.
    /// </summary>
    /// <param name="eventId">The ID of the event.</param>
    /// <returns>A collection of registered student IDs.</returns>
    public IReadOnlyCollection<int> GetSignedUpStudentIds(Guid eventId);
}