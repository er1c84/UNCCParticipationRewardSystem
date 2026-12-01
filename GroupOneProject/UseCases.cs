
using GroupOneProject.Contracts;
using GroupOneProject.Domain;


namespace GroupOneProject;

public class UseCases
{
    private readonly IEventManager _eventManager;
    private readonly IActivityManager _activityManager;
    private readonly IParticipationService _participationService;
    private readonly IStudentDashboardService _studentDashboardService;
    
    /// <summary>
    /// Takes the objects that implement the needed interface and stores them to be able to run use cases while
    /// making sure functions only have access to what they need.
    /// </summary>
    /// <param name="eventManager">The event manager to use</param>
    /// <param name="activityManager">The activity manager to use</param>
    /// <param name="participationService">The participation service to use</param>
    /// <param name="studentDashboardService">The student dashboard service to use</param>
    public UseCases(
        IEventManager eventManager,
        IActivityManager activityManager,
        IParticipationService participationService,
        IStudentDashboardService studentDashboardService)
    {
        _eventManager = eventManager;
        _activityManager = activityManager;
        _participationService = participationService;
        _studentDashboardService = studentDashboardService;
    }

    /// <summary>
    /// An example of an operation usable through interface IEventManager, which can run CRUD operations on events.
    /// Adds an event through the given event manager.
    /// </summary>
    /// <param name="newEvent">The new event to be stored.</param>
    public void CreateEvent(Event newEvent)
    {
        _eventManager.AddEvent(newEvent);
    }

    // NEW: Student Event Signup through the event manager interface.
    /// <summary>
    /// Registers a student for an event through IEventManager.
    /// </summary>
    /// <param name="eventId">The ID of the event.</param>
    /// <param name="studentId">The ID of the student signing up.</param>
    /// <returns>
    /// True if registration succeeds, false if the student is already registered.
    /// </returns>
    public bool SignUpStudent(Guid eventId, int studentId)
    {
        return _eventManager.SignUpStudent(eventId, studentId);
    }

    // NEW: Retrieves registered students through the event manager interface.
    /// <summary>
    /// Returns the IDs of students signed up for an event.
    /// </summary>
    /// <param name="eventId">The ID of the event.</param>
    /// <returns>A collection of registered student IDs.</returns>
    public IReadOnlyCollection<int> GetSignedUpStudentIds(Guid eventId)
    {
        return _eventManager.GetSignedUpStudentIds(eventId);
    }
    
    /// <summary>
    /// An example of an operation usable through interface IActivityManager, which can run CRUD operations on activities.
    /// Adds an activity through the given activity manager.
    /// </summary>
    /// <param name="eventId">The event's id that the activity is to be added to.</param>
    /// <param name="activity">The activity to add to the event.</param>
    public void AddActivity(Guid eventId, Activity activity)
    {
        _activityManager.AddActivity(eventId, activity);
    }

    /// <summary>
    /// An example of an operation usable through interface IParticipationService, which can run CRUD operations on
    /// participation records. Adds a participation record through the given participation service.
    /// </summary>
    /// <param name="participationRecord">The participation record to be stored.</param>
    public void CreateParticipationRecord(ParticipationRecord participationRecord)
    {
        _participationService.Add(participationRecord);
    }

    /// <summary>
    /// An example of an operation usable through interface IStudentDashboardService, which displays a given student's
    /// dashboard. Displays a dashboard through the given student dashboard service.
    /// </summary>
    /// <param name="studentId">The student whose dashboard should be displayed.</param>
    /// <remarks>Currently writes to console the student's information.</remarks>
    public void DisplayStudentDashboard(int studentId)
    {
        _studentDashboardService.DisplayDashboard(studentId);
    }
    
}
