using System.Security.Claims;
using GroupOneProject.DTO;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CampusAuthentication = GroupOneProject.Contracts.IAuthenticationService;

namespace GroupOneProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController(CampusAuthentication authentication) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var account = authentication.Authenticate(request.Email, request.Password);
        if (account is null)
            return Unauthorized(new { message = "Email or password is incorrect." });

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, account.UserId),
            new(ClaimTypes.Email, account.Email),
            new(ClaimTypes.Role, account.Role)
        };
        if (account.OrganizationId is Guid organizationId)
            claims.Add(new Claim(CampusController.OrganizationClaim, organizationId.ToString()));
        if (account.IsOrganizationAdmin)
            claims.Add(new Claim(CampusController.AdminPolicy, "true"));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true });
        return Ok(account);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult CurrentUser()
    {
        var account = authentication.FindAccount(User.FindFirstValue(ClaimTypes.Email)!);
        return account is null ? Unauthorized() : Ok(account);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }
}
