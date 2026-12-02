using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Service;
using GroupOneProject.Service.ParticipationRules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GroupOneProject.Controllers;

[Authorize]
[Route("api/[controller]")]
public class EventsController(IEventManager events, IActivityManager activities,
    IParticipationService records, IStudentService students, RecordParticipation participation,
    IOrganizationService organizations) : CampusController
{
    [HttpGet]
    public IActionResult List()
    {
        var organizer = User.IsInRole("OrgMember");
        var studentId = organizer ? (int?)null : CurrentStudentId;
        var checkIns = organizer ? records.GetAll().ToLookup(r => r.EventId) : null;
        var hostNames = organizations.GetAllOrganizations().ToDictionary(org => org.OrganizationId, org => org.Name);
        var list = events.GetAllEvents()
            .Where(e => !organizer || e.OrganizationIds.Contains(CurrentOrganizationId))
            .Select(e =>
            {
                var roster = events.GetSignedUpStudentIds(e.EventId);
                return new
                {
                    e.EventId, e.EventName,
                    organizationNames = e.OrganizationIds.Where(hostNames.ContainsKey).Select(id => hostNames[id]).ToArray(),
                    startTime = e.StartTime.ToUniversalTime(), endTime = e.EndTime.ToUniversalTime(),
                    registrationCount = roster.Count,
                    registered = studentId.HasValue && roster.Contains(studentId.Value),
                    registeredStudentIds = organizer ? roster.ToArray() : null,
                    checkInCount = checkIns?[e.EventId].Count(),
                    activities = activities.GetAllActivities(e.EventId).Select(a => new
                    {
                        a.ActivityId, a.Name, a.Description, a.PointValue, a.LocationInVenue,
                        startTime = a.StartTime?.ToUniversalTime(), endTime = a.EndTime?.ToUniversalTime(),
                        rules = a.Rules.Select(rule => rule.Name).ToArray()
                    }).ToArray()
                };
            }).ToArray();
        return Ok(list);
    }

    [Authorize(Roles = "OrgMember")]
    [HttpGet("organization/{organizationId:guid}")]
    public IActionResult GetOrganizationEvents(Guid organizationId)
    {
        if (organizationId != CurrentOrganizationId) return Forbid();
        return Ok(events.GetAllEvents().Where(e => e.OrganizationIds.Contains(organizationId))
            .Select(e => new { e.EventId, e.EventName }).ToArray());
    }

    [Authorize(Policy = AdminPolicy)]
    [HttpPost]
    public IActionResult Create(EventRequest input)
    {
        if (input.StartTime is not DateTimeOffset start || input.EndTime is not DateTimeOffset end)
            return BadRequest(new { message = "Enter both a start and an end time." });
        if (end <= start)
            return BadRequest(new { message = "End time must be after start time." });

        var ev = new Event(Guid.NewGuid(), input.Name.Trim(), [CurrentOrganizationId], start.LocalDateTime, end.LocalDateTime);
        events.AddEvent(ev);
        return Ok(new { ev.EventId, ev.EventName });
    }

    [Authorize(Policy = AdminPolicy)]
    [HttpDelete("{eventId:guid}")]
    public IActionResult Remove(Guid eventId)
    {
        if (!OwnsEvent(eventId)) return Forbid();
        events.RemoveEvent(eventId);
        return NoContent();
    }

    [Authorize(Roles = "Student")]
    [HttpPost("{eventId:guid}/registrations")]
    public IActionResult SignUp(Guid eventId)
    {
        var student = students.FindStudent(CurrentStudentId);
        return events.SignUpStudent(eventId, student.StudentId) ? NoContent()
            : Conflict(new { message = "You are already registered for this event." });
    }

    [Authorize(Roles = "OrgMember")]
    [HttpPost("{eventId:guid}/activities")]
    public IActionResult AddActivity(Guid eventId, ActivityRequest input)
    {
        if (!OwnsEvent(eventId)) return Forbid();
        var builder = new ActivityBuilder(Guid.NewGuid(), input.Name.Trim(), input.Description.Trim());
        if (input.PointValue.HasValue) builder.SetPointValue(input.PointValue.Value);
        if (input.StartTime.HasValue != input.EndTime.HasValue)
            return BadRequest(new { message = "Enter both a start and an end time." });
        if (input.StartTime is DateTimeOffset start && input.EndTime is DateTimeOffset end)
            builder.SetActivityTimes(start.LocalDateTime, end.LocalDateTime);
        if (!string.IsNullOrWhiteSpace(input.Location)) builder.SetLocationInVenue(input.Location.Trim());
        if (input.PreventDuplicates) builder.AddRule(new NoDuplicateActivityRule(records));
        if (input.CheckExpiration) builder.AddRule(new ActivityExpirationRule());
        var activity = builder.Build();
        activities.AddActivity(eventId, activity);
        return Ok(new { activity.ActivityId });
    }

    [Authorize(Roles = "OrgMember")]
    [HttpDelete("{eventId:guid}/activities/{activityId:guid}")]
    public IActionResult RemoveActivity(Guid eventId, Guid activityId)
    {
        if (!OwnsEvent(eventId)) return Forbid();
        activities.RemoveActivity(eventId, activityId);
        return NoContent();
    }

    [Authorize(Roles = "OrgMember")]
    [HttpPost("{eventId:guid}/activities/{activityId:guid}/participation")]
    public IActionResult Record(Guid eventId, Guid activityId, AttendanceRequest input)
    {
        if (!OwnsEvent(eventId)) return Forbid();
        var result = participation.Record(eventId, activityId, input.StudentId);
        return result.IsValid ? NoContent() : Conflict(new { message = result.FailureReason });
    }

    private bool OwnsEvent(Guid eventId) => events.GetEvent(eventId).OrganizationIds.Contains(CurrentOrganizationId);
}

public record EventRequest(
    string Name,
    DateTimeOffset? StartTime,
    DateTimeOffset? EndTime
);
public record ActivityRequest(string Name, string Description, int? PointValue, string? Location,
    DateTimeOffset? StartTime, DateTimeOffset? EndTime, bool PreventDuplicates, bool CheckExpiration);
public record AttendanceRequest(int StudentId);
