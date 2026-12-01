using GroupOneProject.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace GroupOneProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventManager _eventManager;

    public EventsController(IEventManager eventManager)
    {
        _eventManager = eventManager;
    }

    [HttpGet("organization/{organizationId:guid}")]
    public IActionResult GetOrganizationEvents(Guid organizationId)
    {
        var events = _eventManager.GetAllEvents()
            .Where(e => e.OrganizationIds.Contains(organizationId))
            .Select(e => new
            {
                e.EventId,
                e.EventName
            })
            .ToList();

        return Ok(events);
    }
}
