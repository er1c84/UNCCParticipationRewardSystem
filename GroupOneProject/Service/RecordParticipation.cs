using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.DTO;

namespace GroupOneProject.Service;

public class RecordParticipation
{
    private readonly IParticipationService _participationService;
    private readonly IStudentService _studentService;
    private readonly IEventManager _eventManager;
    
    public RecordParticipation(IEventManager eventManager ,IParticipationService participationService, IStudentService studentService)
    {
        _participationService = participationService;
        _studentService = studentService;
        _eventManager = eventManager;
    }

    public bool HandleRecordTransaction(Guid eventId, Guid activityId, int studentId) =>
        Record(eventId, activityId, studentId).IsValid;

    public ParticipationRuleResult Record(Guid eventId, Guid activityId, int studentId)
    {
        var student = _studentService.FindStudent(studentId);
        var targetEvent = _eventManager.GetEvent(eventId);
        var activity = targetEvent.FindActivity(activityId);
        var now = DateTime.Now;
        var context = new ParticipationRuleContext(student, activity, now);
        
        foreach (var rule in activity.Rules)
        {
            var result = rule.Evaluate(context);

            if (!result.IsValid)
                return result;
        }

        ParticipationRecord record = new ParticipationRecord(
            Guid.NewGuid(),
            student,
            activity,
            now,
            eventId
        );

        // Persist record to repository.
        _participationService.Add(record);

        // Credit points and handle rollback on failure.
        try
        {
            _studentService.UpdateStudentPoints(studentId, activity.PointValue);
        }
        catch (Exception)
        {
            // Compensating Rollback: Remove record if adding points failed.
            _participationService.Delete(record.Id);
            return ParticipationRuleResult.Failure("The points could not be credited. Attendance was not recorded.");
        }
        
        return ParticipationRuleResult.Success();
    }
}
