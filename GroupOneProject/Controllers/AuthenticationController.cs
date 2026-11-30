using GroupOneProject.Contracts;
using GroupOneProject.DTO;
using Microsoft.AspNetCore.Mvc;

namespace GroupOneProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthenticationController(
        IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var result = _authenticationService.Authenticate(request.Email);

        if (result == null)
        {
            return Unauthorized(new
            {
                message = "No account was found with that email address."
            });
        }

        return Ok(result);
    }
}