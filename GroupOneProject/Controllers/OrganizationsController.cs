using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GroupOneProject.Controllers;

[Route("api/[controller]")]
public class OrganizationsController(IOrganizationService organizations, IOrgMemberService members,
    IAuthenticationService accounts, IEventManager events) : CampusController
{
    [Authorize(Roles = "Student,OrgMember")]
    [HttpGet]
    public IActionResult List()
    {
        var now = DateTime.Now;
        var eventNames = events.GetAllEvents()
            .Where(ev => ev.EndTime > now)
            .OrderBy(ev => ev.StartTime)
            .ThenBy(ev => ev.EventName, StringComparer.OrdinalIgnoreCase)
            .SelectMany(ev => ev.OrganizationIds.Distinct(), (ev, id) => new { OrganizationId = id, ev.EventName })
            .ToLookup(item => item.OrganizationId, item => item.EventName);

        var directory = organizations.GetAllOrganizations()
            .OrderBy(org => org.Name, StringComparer.OrdinalIgnoreCase)
            .Select(org => new
            {
                org.OrganizationId,
                org.Name,
                EventNames = eventNames[org.OrganizationId].ToArray()
            })
            .ToArray();
        return Ok(directory);
    }

    [HttpPost("register")]
    public IActionResult Register(OrganizationRegistrationRequest request)
    {
        var email = request.Email.Trim();
        if (!MailAddress.TryCreate(email, out var address)
            || !string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Enter a valid email address." });

        if (accounts.FindAccount(email) is not null)
            return Conflict(new { message = "An account with this email already exists." });

        var name = request.OrganizationName.Trim();
        if (organizations.GetAllOrganizations().Any(org => org.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            return Conflict(new { message = "An organization with this name already exists." });

        var organization = new Organization(Guid.NewGuid(), name, email);
        var admin = new OrgMember(Guid.NewGuid(), organization.OrganizationId, request.FullName.Trim(), email, request.Password,
            isOrganizationAdmin: true);
        organizations.AddOrganization(organization);
        try
        {
            members.AddOrgMember(admin);
        }
        catch
        {
            organizations.RemoveOrganization(organization.OrganizationId);
            throw;
        }

        return StatusCode(StatusCodes.Status201Created);
    }
}

public record OrganizationRegistrationRequest(
    [Required] string OrganizationName,
    [Required] string FullName,
    [Required] string Email,
    [Required, StringLength(128, MinimumLength = 8)] string Password);
