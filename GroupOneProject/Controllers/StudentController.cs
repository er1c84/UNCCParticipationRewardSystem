using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.DTO;
using GroupOneProject.Service.Registration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GroupOneProject.Controllers;

[Route("api/[controller]")]
public class StudentsController(IStudentService students, IAuthenticationService accounts,
    StudentRegistrationService registration, IParticipationService records,
    IStudentDashboardService statistics, IEventManager events) : CampusController
{
    [HttpPost("register")]
    public IActionResult Register(StudentRegistrationRequest request)
    {
        if (accounts.Authenticate(request.Email)?.Role == "OrgMember")
            return Conflict(new { message = "An account with this email already exists." });

        var student = registration.Register(request);
        return CreatedAtAction(nameof(GetStudent), new { studentId = student.StudentId }, ResponseFor(student));
    }

    [Authorize(Roles = "OrgMember")]
    [HttpGet]
    public IActionResult GetAllStudents() => Ok(students.GetAllStudents().Select(ResponseFor).ToArray());

    [Authorize]
    [HttpGet("{studentId:int}")]
    public IActionResult GetStudent(int studentId)
    {
        if (User.IsInRole("Student") && CurrentStudentId != studentId)
            return Forbid();
        return Ok(ResponseFor(students.FindStudent(studentId)));
    }

    [Authorize(Roles = "Student")]
    [HttpGet("me/dashboard")]
    public IActionResult Dashboard()
    {
        var id = CurrentStudentId;
        var student = students.FindStudent(id);
        var eventNames = events.GetAllEvents().ToDictionary(e => e.EventId, e => e.EventName);
        var history = records.GetAll().Where(record => record.Student.StudentId == id)
            .OrderByDescending(record => record.OccurredAt)
            .Select(record => new
            {
                record.Id,
                eventName = record.EventId is Guid eventId ? eventNames.GetValueOrDefault(eventId) : null,
                activityName = record.Activity.Name,
                occurredAt = record.OccurredAt.ToUniversalTime(),
                record.AwardedPoints
            }).ToArray();
        return Ok(new
        {
            student.Points,
            earnedPoints = records.GetTotalPointsForStudent(id),
            completedActivities = statistics.GetTotalActivitiesCompletedForStudent(id),
            attendedEvents = statistics.GetTotalEventsParticipatedForStudent(id),
            history
        });
    }

    private static StudentResponse ResponseFor(Student student) =>
        new(student.StudentId, student.Name, student.Email, student.Points);
}
