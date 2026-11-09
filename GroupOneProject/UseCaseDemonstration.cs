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
        
        //Evans Pattern
        RecordParticipation recordParticipation = new RecordParticipation(eventManager, participationService, studentService);
        
        UseCases useCases = new UseCases(eventManager, activityManager, participationService, studentDashboardService);
        
        Student student1 = new Student(
            1001,
            "er1c84",
            "redacted-4b897ff162@example.com");
        
        Student student2 = new Student(
            1002,
            "Contributor 1",
            "redacted-3b0bdd2d16@example.com");
        
        studentService.AddStudent(student1);
        studentService.AddStudent(student2);

        Organization chessClub = new Organization(
            Guid.NewGuid(), 
            "Chess Club", 
            "redacted-f82b63d530@example.com");
        
        Organization codeNine = new Organization(
            Guid.NewGuid(), 
            "Code Nine", 
            "redacted-bf2ccfaeee@example.com");
        
        organizationService.AddOrganization(chessClub);
        organizationService.AddOrganization(codeNine);
        
        Console.WriteLine("=== CREATED STUDENTS AND ORGANIZATIONS ===");
        Console.WriteLine("Students:");
        foreach (Student student in studentService.GetAllStudents())
        {
            Console.WriteLine(student.Name);
        }
        
        Console.WriteLine("\nOrganizations:");
        foreach (Organization organization in organizationService.GetAllOrganizations())
        {
            Console.WriteLine(organization.Name);
        }

        Console.WriteLine("\n=== USE CASE 1: CREATING EVENTS ===");
        
        Event chessMeet = new Event(
            Guid.NewGuid(),
            "Chess Meet",
            new List<Guid>([chessClub.OrganizationId]));
        
        Event hackathon = new Event(
            Guid.NewGuid(),
            "Hackathon",
            new List<Guid>([codeNine.OrganizationId]));
        
        // Event chessBotContest = new Event(
        //     Guid.NewGuid(),
        //     "Chess Bot Contest",
        //     new List<Guid>([codeNine.OrganizationId, chessClub.OrganizationId]));
        
        useCases.CreateEvent(chessMeet);
        useCases.CreateEvent(hackathon);
        // useCases.CreateEvent(chessBotContest);

        foreach (Event ev in eventService.GetAllEvents())
        {
            Console.WriteLine(ev.EventName);
        }
        Console.WriteLine();
        
        Console.WriteLine("=== USE CASE 2: CREATING ACTIVITIES ===");
        
        Activity attendChessMeet = chessMeet.GetAllActivities()[0];
        Activity gameWin = new Activity(
            Guid.NewGuid(), 
            "Game Win", 
            "Win a chess game", 
            60);
        Activity reviewGame = new Activity(
            Guid.NewGuid(), 
            "Review Game", 
            "Review a chess game", 
            30);
        Activity gameLoss = new Activity(
            Guid.NewGuid(), 
            "Game Loss", 
            "Lose a chess game", 
            10);

        useCases.AddActivity(chessMeet.EventId,  gameWin);
        useCases.AddActivity(chessMeet.EventId,  reviewGame);
        useCases.AddActivity(chessMeet.EventId,  gameLoss);

        Activity attendHackathon = hackathon.GetAllActivities()[0];
        Activity firstPlace = new Activity(
            Guid.NewGuid(),
            "First Place",
            "Place first in the hackathon",
            200);
        Activity secondPlace = new Activity(
            Guid.NewGuid(),
            "Second Place",
            "Place second in the hackathon",
            120);
        Activity thirdPlace = new Activity(
            Guid.NewGuid(),
            "Third Place",
            "Place third in the hackathon",
            80);
        
        useCases.AddActivity(hackathon.EventId, firstPlace);
        useCases.AddActivity(hackathon.EventId, secondPlace);
        useCases.AddActivity(hackathon.EventId, thirdPlace);

        foreach (Event ev in eventService.GetAllEvents())
        {
            Console.WriteLine(ev.EventName + ":");
            foreach (Activity activity in ev.GetAllActivities())
            {
                Console.WriteLine(activity.Name + ": " + activity.PointValue + " points");
            }
            Console.WriteLine();
        }
        
        Console.WriteLine("=== USE CASE 3: CREATING PARTICIPATION RECORDS ===");
        
        
        recordParticipation.HandleRecordTransaction(chessMeet.EventId,  attendChessMeet.ActivityId, student1.StudentId);
        recordParticipation.HandleRecordTransaction(chessMeet.EventId,  gameWin.ActivityId, student1.StudentId);
        recordParticipation.HandleRecordTransaction(chessMeet.EventId,  gameWin.ActivityId, student1.StudentId);
        recordParticipation.HandleRecordTransaction(hackathon.EventId,  attendHackathon.ActivityId, student2.StudentId);
        recordParticipation.HandleRecordTransaction(hackathon.EventId,  thirdPlace.ActivityId, student2.StudentId);
        
        // ParticipationRecord s1AttendsChessMeet = new ParticipationRecord(
        //     Guid.NewGuid(),
        //     student1,
        //     attendChessMeet,
        //     new DateTime(2026, 5, 15, 9, 0, 0));
        // ParticipationRecord s1WinsAGame = new ParticipationRecord(
        //     Guid.NewGuid(),
        //     student1,
        //     gameWin,
        //     new DateTime(2026, 5, 15, 9, 30, 0));
        // ParticipationRecord s1WinsAnotherGame = new ParticipationRecord(
        //     Guid.NewGuid(),
        //     student1,
        //     gameWin,
        //     new DateTime(2026, 5, 15, 10, 45, 0));
        //
        // ParticipationRecord s2AttendsHackathon = new ParticipationRecord(
        //     Guid.NewGuid(),
        //     student2,
        //     attendHackathon,
        //     new DateTime(2026, 7, 8, 10, 0, 0));
        // ParticipationRecord s2GetsThird = new ParticipationRecord(
        //     Guid.NewGuid(),
        //     student2,
        //     thirdPlace,
        //     new DateTime(2026, 7, 9, 1, 0, 0));
        
        // useCases.CreateParticipationRecord(s1AttendsChessMeet);
        // useCases.CreateParticipationRecord(s1WinsAGame);
        // useCases.CreateParticipationRecord(s1WinsAnotherGame);
        // useCases.CreateParticipationRecord(s2AttendsHackathon);
        // useCases.CreateParticipationRecord(s2GetsThird);
        
        Console.WriteLine("=== USE CASE 4: DISPLAYING STUDENT DASHBOARD ===\n");
        studentDashboardService.DisplayDashboard(student1.StudentId);
        Console.WriteLine();
        studentDashboardService.DisplayDashboard(student2.StudentId);
    }
}