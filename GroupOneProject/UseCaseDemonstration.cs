using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Service;
using GroupOneProject.Service.Registration;

namespace GroupOneProject;

public class UseCaseDemonstration
{
    public static void Main(string[] args)
    {
        // er1c84 - Memo 3-2.
        // Implementation assistance is attributed in RegistrationHandler.cs.
        if (args.Contains("--register"))
        {
            RunInteractiveRegistration();
            return;
        }

        if (args.Contains("--registration-demo"))
        {
            RunRegistrationDemo(new StudentService());
            return;
        }

        StudentService studentService = new StudentService();
        ParticipationRecordService participationRecordService =
            new ParticipationRecordService();
        EventService eventService = new EventService();
        OrganizationService organizationService = new OrganizationService();

        IEventManager eventManager = eventService;
        IActivityManager activityManager = eventService;
        IParticipationService participationService = participationRecordService;
        IStudentDashboardService studentDashboardService =
            participationRecordService;

        UseCases useCases = new UseCases(
            eventManager,
            activityManager,
            participationService,
            studentDashboardService);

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

        foreach (Organization organization
                 in organizationService.GetAllOrganizations())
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

        useCases.CreateEvent(chessMeet);
        useCases.CreateEvent(hackathon);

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

        useCases.AddActivity(chessMeet.EventId, gameWin);
        useCases.AddActivity(chessMeet.EventId, reviewGame);
        useCases.AddActivity(chessMeet.EventId, gameLoss);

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
                Console.WriteLine(
                    activity.Name + ": " +
                    activity.PointValue + " points");
            }

            Console.WriteLine();
        }

        Console.WriteLine(
            "=== USE CASE 3: CREATING PARTICIPATION RECORDS ===");

        ParticipationRecord s1AttendsChessMeet = new ParticipationRecord(
            Guid.NewGuid(),
            student1,
            attendChessMeet,
            new DateTime(2026, 5, 15, 9, 0, 0));

        ParticipationRecord s1WinsAGame = new ParticipationRecord(
            Guid.NewGuid(),
            student1,
            gameWin,
            new DateTime(2026, 5, 15, 9, 30, 0));

        ParticipationRecord s1WinsAnotherGame = new ParticipationRecord(
            Guid.NewGuid(),
            student1,
            gameWin,
            new DateTime(2026, 5, 15, 10, 45, 0));

        ParticipationRecord s2AttendsHackathon = new ParticipationRecord(
            Guid.NewGuid(),
            student2,
            attendHackathon,
            new DateTime(2026, 7, 8, 10, 0, 0));

        ParticipationRecord s2GetsThird = new ParticipationRecord(
            Guid.NewGuid(),
            student2,
            thirdPlace,
            new DateTime(2026, 7, 9, 1, 0, 0));

        useCases.CreateParticipationRecord(s1AttendsChessMeet);
        useCases.CreateParticipationRecord(s1WinsAGame);
        useCases.CreateParticipationRecord(s1WinsAnotherGame);
        useCases.CreateParticipationRecord(s2AttendsHackathon);
        useCases.CreateParticipationRecord(s2GetsThird);

        Console.WriteLine(
            "=== USE CASE 4: DISPLAYING STUDENT DASHBOARD ===\n");

        useCases.DisplayStudentDashboard(student1.StudentId);
        Console.WriteLine();
        useCases.DisplayStudentDashboard(student2.StudentId);

        Console.WriteLine(
            "\n=== USE CASE 5: REGISTER STUDENT ACCOUNT ===");

        RunRegistrationDemo(studentService);
    }
    // Pattern reference: Service/Registration/RegistrationHandler.cs.

    private static void RunInteractiveRegistration()
    {
        StudentService students = new StudentService();

        StudentRegistrationService registration =
            new StudentRegistrationService(students);

        Console.WriteLine("REGISTER STUDENT ACCOUNT");
        Console.WriteLine(
            "Accounts are stored for this session. " +
            "Enter q at Student ID to exit.");

        while (true)
        {
            Console.Write("\nStudent ID: ");
            string? input = Console.ReadLine();

            if (input is null
                || input.Equals("q", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (!int.TryParse(input, out int studentId))
            {
                Console.WriteLine(
                    "Rejected: Student ID must be an integer.");
                continue;
            }

            Console.Write("Name: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("University email: ");
            string email = Console.ReadLine() ?? string.Empty;

            try
            {
                Student student = registration.Register(
                    new StudentRegistrationRequest(
                        studentId,
                        name,
                        email));

                Console.WriteLine(
                    $"Registered: {student.StudentId} | " +
                    $"{student.Name} | {student.Email} | " +
                    $"Points: {student.Points}");

                Console.WriteLine(
                    "Registration complete. Log in separately " +
                    "when the login feature is available.");
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine(
                    $"Rejected: {exception.Message}");
            }
        }
    }

    private static void RunRegistrationDemo(IStudentService students)
    {
        StudentRegistrationService registration =
            new StudentRegistrationService(students);

        Console.WriteLine(
            "CHAIN OF RESPONSIBILITY REGISTRATION DEMO");

        Student student = registration.Register(
            new StudentRegistrationRequest(
                3001,
                " er1c84 ",
                " redacted-79f592e46d@example.com "));

        if (student.Points != 0
            || students.FindStudent(3001) != student
            || student.Name != "er1c84"
            || student.Email != "redacted-79f592e46d@example.com")
        {
            throw new InvalidOperationException(
                "Successful registration did not preserve its requirements.");
        }

        Console.WriteLine(
            $"SUCCESS: {student.StudentId} | " +
            $"{student.Name} | {student.Email} | " +
            $"Points: {student.Points}");

        ExpectRejection(
            "Invalid ID",
            new StudentRegistrationRequest(
                0,
                "Avery",
                "redacted-bde2f0169e@example.com"));

        ExpectRejection(
            "Blank name",
            new StudentRegistrationRequest(
                3002,
                "   ",
                "redacted-bde2f0169e@example.com"));

        ExpectRejection(
            "Wrong email domain",
            new StudentRegistrationRequest(
                3002,
                "Avery",
                "redacted-3865a3c785@example.com"));

        ExpectRejection(
            "Malformed email",
            new StudentRegistrationRequest(
                3002,
                "Avery",
                "@charlotte.edu"));

        ExpectRejection(
            "Duplicate ID",
            new StudentRegistrationRequest(
                3001,
                "Another Student",
                "redacted-d186e3add2@example.com"));

        ExpectRejection(
            "Duplicate email, different case",
            new StudentRegistrationRequest(
                3002,
                "Avery",
                "redacted-79f592e46d@example.com"));

        Console.WriteLine(
            "PASS: Total stored accounts after all rejected requests: " +
            students.GetAllStudents().Count);

        void ExpectRejection(
            string label,
            StudentRegistrationRequest request)
        {
            int before = students.GetAllStudents().Count;

            try
            {
                registration.Register(request);
            }
            catch (ArgumentException exception)
            {
                if (students.GetAllStudents().Count != before)
                {
                    throw new InvalidOperationException(
                        "A rejected registration changed storage.");
                }

                Console.WriteLine(
                    $"REJECTED ({label}): {exception.Message}");

                return;
            }

            throw new InvalidOperationException(
                $"Expected rejection: {label}");
        }
    }
}