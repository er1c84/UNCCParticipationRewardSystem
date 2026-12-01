using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.DTO;

namespace GroupOneProject.Service;

public class RecordParticipation
{
    IParticipationService _participationService;
    IStudentService _studentService;
    IEventManager  _eventManager;
    
    public RecordParticipation(IEventManager eventManager ,IParticipationService participationService, IStudentService studentService)
    {
        _participationService = participationService;
        _studentService = studentService;
        _eventManager = eventManager;
    }

    public bool HandleRecordTransaction(Guid eventId, Guid activityId, int studentId)
    {

        var student = _studentService.FindStudent(studentId);
        var targetEvent = _eventManager.GetEvent(eventId);
        
        // Guard check for existence.
        if (student == null || targetEvent == null)
        {
            return false;
        }

        var activity = targetEvent.FindActivity(activityId);
        if (activity == null)
        {
            return false;
        }
        
        ParticipationRuleContext context = new ParticipationRuleContext(student, activity, DateTime.Now);
        
        foreach (var rule in activity.Rules)
        {
            var result = rule.Evaluate(context);

            if (!result.IsValid)
                return false;
        }

        ParticipationRecord record = new ParticipationRecord(
            Guid.NewGuid(),
            student,
            activity,
            DateTime.Now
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
            return false;
        }
        
        return true;
    }
}