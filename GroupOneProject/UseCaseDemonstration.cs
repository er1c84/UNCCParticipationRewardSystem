using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Service;

namespace GroupOneProject;

public class UseCaseDemonstration
{
    public static void Main()
    {
        StudentService studentService = new StudentService();
        ParticipationRecordService participationRecordService = new ParticipationRecordService();
        EventService eventService = new EventService();
        OrganizationService organizationService = new OrganizationService();

        IEventManager eventManager = eventService;
        IActivityManager activityManager = eventService;
        IParticipationService participationService = participationRecordService;
        IStudentDashboardService studentDashboardService = participationRecordService;
        
        UseCases useCases = new UseCases(eventManager, activityManager, participationService, studentDashboardService);
        
        Student student1 = new Student(
            1001,
            "er1c84",
            "redacted-7021fab7d7@example.com");
        
        Student student2 = new Student(
            1002,
            "Contributor 1",
            "redacted-4a57730dd2@example.com");
        
    }
}