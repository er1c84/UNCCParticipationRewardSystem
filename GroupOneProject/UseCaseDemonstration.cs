
using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Service;
using GroupOneProject.Service.ParticipationRules;
using GroupOneProject.Service.Registration;
using Microsoft.Extensions.Configuration;

namespace GroupOneProject;

public class UseCaseDemonstration
{
    // public static void Main()
    // {
    //     StudentService studentService = new StudentService();
    //     ParticipationRecordService participationRecordService = new ParticipationRecordService();
    //     EventService eventService = new EventService();
    //     OrganizationService organizationService = new OrganizationService();
    //
    //     IEventManager eventManager = eventService;
    //     IActivityManager activityManager = eventService;
    //     IParticipationService participationService = participationRecordService;
    //     IStudentDashboardService studentDashboardService = participationRecordService;
    //     
    //     RecordParticipation recordParticipation = new RecordParticipation(
    //         eventManager,
    //         participationService,
    //         studentService);
    //
    //     UseCases useCases = new UseCases(eventManager, activityManager, participationService, studentDashboardService);
    //
    //     Student student1 = new Student(
    //         1001,
    //         "er1c84",
    //         "redacted-4b897ff162@example.com");
    //
    //     Student student2 = new Student(
    //         1002,
    //         "Contributor 1",
    //         "redacted-3b0bdd2d16@example.com");
    //
    //     studentService.AddStudent(student1);
    //     studentService.AddStudent(student2);
    //
    //     Organization chessClub = new Organization(
    //         Guid.NewGuid(),
    //         "Chess Club",
    //         "redacted-f82b63d530@example.com");
    //
    //     Organization codeNine = new Organization(
    //         Guid.NewGuid(),
    //         "Code Nine",
    //         "redacted-bf2ccfaeee@example.com");
    //
    //     organizationService.AddOrganization(chessClub);
    //     organizationService.AddOrganization(codeNine);
    //
    //     Console.WriteLine("=== CREATED STUDENTS AND ORGANIZATIONS ===");
    //     Console.WriteLine("Students:");
    //
    //     foreach (Student student in studentService.GetAllStudents())
    //     {
    //         Console.WriteLine(student.Name);
    //     }
    //
    //     Console.WriteLine("\nOrganizations:");
    //
    //     foreach (Organization organization in organizationService.GetAllOrganizations())
    //     {
    //         Console.WriteLine(organization.Name);
    //     }
    //
    //     Console.WriteLine("\n=== USE CASE 1: CREATING EVENTS ===");
    //
    //     Event chessMeet = new Event(
    //         Guid.NewGuid(),
    //         "Chess Meet",
    //         new List<Guid>([chessClub.OrganizationId]));
    //
    //     Event hackathon = new Event(
    //         Guid.NewGuid(),
    //         "Hackathon",
    //         new List<Guid>([codeNine.OrganizationId]));
    //
    //     // Event chessBotContest = new Event(
    //     //     Guid.NewGuid(),
    //     //     "Chess Bot Contest",
    //     //     new List<Guid>([codeNine.OrganizationId, chessClub.OrganizationId]));
    //
    //     useCases.CreateEvent(chessMeet);
    //     useCases.CreateEvent(hackathon);
    //     // useCases.CreateEvent(chessBotContest);
    //
    //     foreach (Event ev in eventService.GetAllEvents())
    //     {
    //         Console.WriteLine(ev.EventName);
    //     }
    //
    //     Console.WriteLine();
    //
    //     Console.WriteLine("=== USE CASE 2: CREATING ACTIVITIES ===");
    //
    //     Activity attendChessMeet = chessMeet.GetAllActivities()[0];
    //
    //     Activity gameWin = new ActivityBuilder(
    //             Guid.NewGuid(),
    //             "Game Win",
    //             "Win a chess game")
    //         .SetPointValue(60)
    //         .AddRule(new NoDuplicateActivityRule(participationService))
    //         .Build();
    //
    //     Activity reviewGame = new ActivityBuilder(
    //             Guid.NewGuid(), 
    //             "Review Game", 
    //             "Review a chess game")
    //         .SetPointValue(30)
    //         .Build();
    //
    //     Activity gameLoss = new ActivityBuilder(
    //             Guid.NewGuid(), 
    //             "Game Loss", 
    //             "Lose a chess game")
    //         .SetPointValue(10)
    //         .Build();
    //
    //     useCases.AddActivity(chessMeet.EventId, gameWin);
    //     useCases.AddActivity(chessMeet.EventId, reviewGame);
    //     useCases.AddActivity(chessMeet.EventId, gameLoss);
    //
    //     Activity attendHackathon = hackathon.GetAllActivities()[0];
    //
    //     Activity firstPlace = new ActivityBuilder(
    //             Guid.NewGuid(),
    //             "First Place",
    //             "Place first in the hackathon")
    //         .SetPointValue(200)
    //         .SetActivityTimes(
    //             new DateTime(2026, 7, 8, 9, 0, 0),
    //             new DateTime(2026, 7, 8, 17, 0, 0))
    //         .AddRule(new ActivityExpirationRule())
    //         .Build();
    //
    //     Activity secondPlace = new ActivityBuilder(
    //             Guid.NewGuid(),
    //             "Second Place",
    //             "Place second in the hackathon")
    //         .SetPointValue(120)
    //         .Build();
    //
    //     Activity thirdPlace = new ActivityBuilder(
    //             Guid.NewGuid(),
    //             "Third Place",
    //             "Place third in the hackathon")
    //         .SetPointValue(80)
    //         .Build();
    //
    //     useCases.AddActivity(hackathon.EventId, firstPlace);
    //     useCases.AddActivity(hackathon.EventId, secondPlace);
    //     useCases.AddActivity(hackathon.EventId, thirdPlace);
    //
    //     foreach (Event ev in eventService.GetAllEvents())
    //     {
    //         Console.WriteLine(ev.EventName + ":");
    //
    //         foreach (Activity activity in ev.GetAllActivities())
    //         {
    //             Console.WriteLine(activity.Name + ": " + activity.PointValue + " points");
    //         }
    //
    //         Console.WriteLine();
    //     }
    //
    //     Console.WriteLine("=== USE CASE 3: CREATING PARTICIPATION RECORDS ===");
    //
    //     ParticipationRecord s1AttendsChessMeet = new ParticipationRecord(
    //         Guid.NewGuid(),
    //         student1,
    //         attendChessMeet,
    //         new DateTime(2026, 5, 15, 9, 0, 0));
    //
    //     ParticipationRecord s1WinsAGame = new ParticipationRecord(
    //         Guid.NewGuid(),
    //         student1,
    //         gameWin,
    //         new DateTime(2026, 5, 15, 9, 30, 0));
    //
    //     ParticipationRecord s1WinsAnotherGame = new ParticipationRecord(
    //         Guid.NewGuid(),
    //         student1,
    //         gameWin,
    //         new DateTime(2026, 5, 15, 10, 45, 0));
    //
    //     ParticipationRecord s2AttendsHackathon = new ParticipationRecord(
    //         Guid.NewGuid(),
    //         student2,
    //         attendHackathon,
    //         new DateTime(2026, 7, 8, 10, 0, 0));
    //
    //     ParticipationRecord s2GetsThird = new ParticipationRecord(
    //         Guid.NewGuid(),
    //         student2,
    //         thirdPlace,
    //         new DateTime(2026, 7, 9, 1, 0, 0));
    //
    //     useCases.CreateParticipationRecord(s1AttendsChessMeet);
    //     useCases.CreateParticipationRecord(s1WinsAGame);
    //     useCases.CreateParticipationRecord(s1WinsAnotherGame);
    //     useCases.CreateParticipationRecord(s2AttendsHackathon);
    //     useCases.CreateParticipationRecord(s2GetsThird);
    //     
    //     Console.WriteLine("\n=== USE CASE 3B: TESTING PARTICIPATION RULES ===");
    //     
    //     // First attempt: should succeed
    //     bool firstAttempt = recordParticipation.HandleRecordTransaction(
    //         chessMeet.EventId,
    //         gameWin.ActivityId,
    //         student2.StudentId);
    //
    //     Console.WriteLine($"First attempt: {firstAttempt}");
    //
    //     // Second attempt: should fail because of NoDuplicateActivityRule
    //     bool secondAttempt = recordParticipation.HandleRecordTransaction(
    //         chessMeet.EventId,
    //         gameWin.ActivityId,
    //         student2.StudentId);
    //
    //     Console.WriteLine($"Second attempt: {secondAttempt}");
    //
    //     Console.WriteLine("=== USE CASE 4: DISPLAYING STUDENT DASHBOARD ===\n");
    //     useCases.DisplayStudentDashboard(student1.StudentId);
    //     Console.WriteLine();
    //     useCases.DisplayStudentDashboard(student2.StudentId);
    //
    //     RunRegistrationDemo(studentService);
    //
    //     Console.WriteLine("=== USE CASE 6: STUDENT CLAIMING REWARD ===\n");
    //     IConfiguration configuration = new ConfigurationBuilder()
    //         .SetBasePath(AppContext.BaseDirectory)
    //         .AddJsonFile("appsettings.json", optional: false)
    //         .Build();
    //     IRewardService rewardService = new RewardService();
    //     EmailService emailService = new EmailService(configuration);
    //     RewardFulfiller rewardFulfiller = new RewardFulfiller(emailService);
    //     RewardClaimCoordinator rewardClaimCoordinator =
    //         new RewardClaimCoordinator(rewardService, studentService, rewardFulfiller);
    //
    //     //Change this students email to your email to verify the email has been received
    //     Student testStudent = new Student(80010101, "Test Student", "redacted-6ab4b8b1ef@example.com");
    //     Reward testReward = new Reward(Guid.NewGuid(), "T-Shirt", 50, 20);
    //     studentService.AddStudent(testStudent);
    //     studentService.UpdateStudentPoints(testStudent.StudentId, 100);
    //     rewardService.AddReward(testReward);
    //
    //     if (rewardClaimCoordinator.ClaimReward(testReward.RewardID, testStudent.StudentId))
    //     {
    //         Console.WriteLine("Reward successfully claimed! Check the students email.");
    //     }
    //     else
    //     {
    //         Console.WriteLine("Reward not claimed.");
    //     }
    // }
    //
    // // Pattern reference and implementation assistance: see RegistrationHandler.cs.
    // private static void RunRegistrationDemo(IStudentService students)
    // {
    //     StudentRegistrationService registration =
    //         new StudentRegistrationService(students);
    //
    //     Console.WriteLine("\n=== USE CASE 5: REGISTER STUDENT ACCOUNT ===");
    //
    //     Student student = registration.Register(
    //         new StudentRegistrationRequest(
    //             3001,
    //             " er1c84 ",
    //             " redacted-79f592e46d@example.com "));
    //
    //     if (student.Points != 0
    //         || student.Name != "er1c84"
    //         || student.Email != "redacted-79f592e46d@example.com"
    //         || students.FindStudent(3001) != student)
    //     {
    //         throw new InvalidOperationException(
    //             "Successful registration did not preserve its requirements.");
    //     }
    //
    //     Console.WriteLine(
    //         $"SUCCESS: {student.StudentId} | {student.Name} | " +
    //         $"{student.Email} | Points: {student.Points}");
    //
    //     ExpectRejection(
    //         "Invalid ID",
    //         new StudentRegistrationRequest(
    //             0, "Avery", "redacted-bde2f0169e@example.com"));
    //
    //     ExpectRejection(
    //         "Blank name",
    //         new StudentRegistrationRequest(
    //             3002, "   ", "redacted-bde2f0169e@example.com"));
    //
    //     ExpectRejection(
    //         "Wrong email domain",
    //         new StudentRegistrationRequest(
    //             3002, "Avery", "redacted-3865a3c785@example.com"));
    //
    //     ExpectRejection(
    //         "Malformed email",
    //         new StudentRegistrationRequest(
    //             3002, "Avery", "@charlotte.edu"));
    //
    //     ExpectRejection(
    //         "Duplicate ID",
    //         new StudentRegistrationRequest(
    //             3001, "Another Student", "redacted-d186e3add2@example.com"));
    //
    //     ExpectRejection(
    //         "Duplicate email, different case",
    //         new StudentRegistrationRequest(
    //             3002, "Avery", "redacted-79f592e46d@example.com"));
    //
    //     Console.WriteLine(
    //         "PASS: Total stored accounts after all rejected requests: " +
    //         students.GetAllStudents().Count);
    //
    //     void ExpectRejection(
    //         string label,
    //         StudentRegistrationRequest request)
    //     {
    //         int before = students.GetAllStudents().Count;
    //         bool rejected = false;
    //
    //         try
    //         {
    //             registration.Register(request);
    //         }
    //         catch (ArgumentException exception)
    //         {
    //             rejected = true;
    //
    //             Console.WriteLine(
    //                 $"REJECTED ({label}): {exception.Message}");
    //         }
    //
    //         if (!rejected)
    //         {
    //             throw new InvalidOperationException(
    //                 $"Expected rejection: {label}");
    //         }
    //
    //         if (students.GetAllStudents().Count != before)
    //         {
    //             throw new InvalidOperationException(
    //                 "A rejected registration changed storage.");
    //         }
    //     }
    // }
}
