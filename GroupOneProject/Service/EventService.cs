
using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Service.ParticipationRules;


namespace GroupOneProject.Service;


public class EventService : IActivityManager, IEventManager
{
    private readonly List<Event> _events;
    
    public EventService(IParticipationService records, DateTime startedAt)
    {
        var today = startedAt.Date;
        var volunteerHosts = OrganizationService.VolunteersId;
        var careerDevelopment = OrganizationService.CareerDevelopmentId;

        _events = new List<Event>
        {
            // Alex's organization: 2 events
            new Event(
                Guid.NewGuid(),
                "Fall Volunteer Fair",
                [volunteerHosts],
                today.AddDays(5).AddHours(8),
                today.AddDays(5).AddHours(18)
            ),

            new Event(
                Guid.NewGuid(),
                "Campus Food Drive",
                [volunteerHosts],
                today.AddDays(2).AddHours(7),
                today.AddDays(2).AddHours(11)
            ),

            // Sarah's organization: 3 events
            new Event(
                Guid.NewGuid(),
                "Student Leadership Workshop",
                [careerDevelopment],
                today.AddDays(3).AddHours(10),
                today.AddDays(3).AddHours(13)
            ),

            new Event(
                Guid.NewGuid(),
                "Career Development Night",
                [careerDevelopment],
                today.AddDays(4).AddHours(20),
                today.AddDays(4).AddHours(23)
            ),

            new Event(
                Guid.NewGuid(),
                "Community Service Day",
                [careerDevelopment],
                today.AddDays(2).AddHours(8),
                today.AddDays(2).AddHours(20)
            )
        };

        var codeEight = OrganizationService.CodeEightId;
        var chessClub = OrganizationService.ChessClubId;
        IParticipationRule[] oneCompletion = [new NoDuplicateActivityRule(records)];

        var hackathonDay = today.AddDays(2);
        var hackathon = new Event(Guid.NewGuid(), "Hackathon", [codeEight],
            hackathonDay.AddHours(8), hackathonDay.AddHours(20));
        hackathon.AddActivity(new Activity(Guid.NewGuid(), "First place", "Place first in the hackathon", 200,
            rules: oneCompletion));
        hackathon.AddActivity(new Activity(Guid.NewGuid(), "Second place", "Place second in the hackathon", 120,
            rules: oneCompletion));
        hackathon.AddActivity(new Activity(Guid.NewGuid(), "Third place", "Place third in the hackathon", 80,
            rules: oneCompletion));

        var tournamentDay = today.AddDays(9);
        var tournament = new Event(Guid.NewGuid(), "Chess Bot Tournament", [codeEight, chessClub],
            tournamentDay.AddHours(12), tournamentDay.AddHours(14));
        tournament.AddActivity(new Activity(Guid.NewGuid(), "Match win", "Win a chess match", 30));
        tournament.AddActivity(new Activity(Guid.NewGuid(), "Tournament win", "Win a chess match", 100,
            rules: oneCompletion));

        var practice = new Event(Guid.NewGuid(), "Chess Practice", [chessClub], startedAt, startedAt.AddHours(3));
        practice.AddActivity(new Activity(Guid.NewGuid(), "Game analysis", "Analyze a chess game", 10));
        var speakerStart = startedAt.AddHours(1);
        practice.AddActivity(new Activity(Guid.NewGuid(), "Guest speaker", "Listen to the guest speaker", 30,
            speakerStart, speakerStart.AddMinutes(30), rules: oneCompletion));

        _events.AddRange([hackathon, tournament, practice]);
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
