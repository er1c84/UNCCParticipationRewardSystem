
using GroupOneProject.Contracts;
using GroupOneProject.Domain;


namespace GroupOneProject.Service;


public class EventService : IActivityManager, IEventManager
{
    private readonly List<Event> _events= new();
    
    /// <inheritdoc />
    public void AddEvent(Event ev){
        
        if (ev == null)
        {
            throw new ArgumentNullException(nameof(ev));
        }

        if (ContainsEvent(ev.EventId))
        {
            throw new ArgumentException("An event with this ID already exists.");
        }
        _events.Add(ev);
    }
    
    /// <inheritdoc />
    public Event GetEvent(Guid eventId)
    {
        foreach (Event ev in _events)
        {
            if (ev.EventId == eventId)
            {
                return ev;
            }
        }

        throw new KeyNotFoundException("Event not found");
    }
    
    /// <inheritdoc />
    public IReadOnlyList<Event> GetAllEvents()
    {
        return _events.AsReadOnly();
    }
    
    /// <inheritdoc />
    public void RemoveEvent(Guid eventId)
    {
        if (!ContainsEvent(eventId))
        {
            throw new KeyNotFoundException("Student was not found.");
        }

        _events.Remove(GetEvent(eventId));
    }

    // NEW: Register a student for an event through the service.
    /// <inheritdoc />
    public bool SignUpStudent(Guid eventId, int studentId)
    {
        Event ev = GetEvent(eventId);
        return ev.SignUp(studentId);
    }

    // NEW: Retrieve students registered for an event.
    /// <inheritdoc />
    public IReadOnlyCollection<int> GetSignedUpStudentIds(Guid eventId)
    {
        Event ev = GetEvent(eventId);
        return ev.GetSignedUpStudentIds();
    }
    
    /// <inheritdoc />
    public void AddActivity(Guid eventId, Activity activity){
        if (!ContainsEvent(eventId))
        {
            throw new KeyNotFoundException("Event not found.");
        }

        GetEvent(eventId).AddActivity(activity);
    }
    
    /// <inheritdoc />
    public Activity GetActivity(Guid eventId, Guid activityId)
    {
        if (!ContainsEvent(eventId))
        {
            throw new KeyNotFoundException("Event not found.");
        }
        
        return GetEvent(eventId).FindActivity(activityId);
    }
    
    /// <inheritdoc />
    public IReadOnlyList<Activity> GetAllActivities(Guid eventId)
    {
        if (!ContainsEvent(eventId))
        {
            throw new KeyNotFoundException("Event not found.");
        }

        return GetEvent(eventId).GetAllActivities();
    }
    
    /// <inheritdoc />
    public void RemoveActivity(Guid eventId, Guid activityId)
    {
        if (!ContainsEvent(eventId))
        {
            throw new KeyNotFoundException("Event not found.");
        }

        GetEvent(eventId).RemoveActivity(activityId);
    }
    
    /// <summary> Private method to find if an event with a given id exists. </summary>
    /// <param name="eventId">The id of the wanted event.</param>
    /// <returns> True if the event exists and false if it does not exist. </returns>
    private Boolean ContainsEvent(Guid eventId)
    {
        foreach (Event ev in _events)
        {
            if (ev.EventId == eventId)
            {
                return true;
            }
        }

        return false;
    }
}
