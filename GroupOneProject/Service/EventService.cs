
using GroupOneProject.Contracts;
using GroupOneProject.Domain;


namespace GroupOneProject.Service;


public class EventService : IActivityManager, IEventManager
{
    private readonly List<Event> _events= new();
    
    public EventService()
    {
        var alexOrganizationId = Guid.Parse(
            "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"
        );

        var sarahOrganizationId = Guid.Parse(
            "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"
        );

        _events = new List<Event>
        {
            // Alex's organization: 2 events
            new Event(
                Guid.NewGuid(),
                "Fall Volunteer Fair",
                new List<Guid> { alexOrganizationId },
                DateTime.Today.AddDays(5).AddHours(8),
                DateTime.Today.AddDays(5).AddHours(18)
            ),

            new Event(
                Guid.NewGuid(),
                "Campus Food Drive",
                new List<Guid> { alexOrganizationId },
                DateTime.Today.AddDays(2).AddHours(7),
                DateTime.Today.AddDays(2).AddHours(11)
            ),

            // Sarah's organization: 3 events
            new Event(
                Guid.NewGuid(),
                "Student Leadership Workshop",
                new List<Guid> { sarahOrganizationId },
                DateTime.Today.AddDays(3).AddHours(10),
                DateTime.Today.AddDays(3).AddHours(13)
            ),

            new Event(
                Guid.NewGuid(),
                "Career Development Night",
                new List<Guid> { sarahOrganizationId },
                DateTime.Today.AddDays(4).AddHours(20),
                DateTime.Today.AddDays(4).AddHours(23)
            ),

            new Event(
                Guid.NewGuid(),
                "Community Service Day",
                new List<Guid> { sarahOrganizationId },
                DateTime.Today.AddDays(2).AddHours(8),
                DateTime.Today.AddDays(2).AddHours(20)
            )
        };
    }
    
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
