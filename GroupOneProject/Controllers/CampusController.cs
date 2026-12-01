using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GroupOneProject.Controllers;

[ApiController]
public abstract class CampusController : ControllerBase
{
    public const string AdminPolicy = "OrganizationAdmin";
    public const string OrganizationClaim = "OrganizationId";

    protected int CurrentStudentId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    protected Guid CurrentOrganizationId => Guid.Parse(User.FindFirstValue(OrganizationClaim)!);
}

// The demo repositories share mutable lists. Keep each request's checks, updates and
// response snapshot together until the repositories support database transactions.
internal sealed class InMemoryRequestFilter : IAsyncActionFilter
{
    private readonly SemaphoreSlim gate = new(1, 1);

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        await gate.WaitAsync(context.HttpContext.RequestAborted);
        try
        {
            var result = await next();
            ObjectResult? problem = result.Exception switch
            {
                KeyNotFoundException ex => new NotFoundObjectResult(new { message = ex.Message }),
                ArgumentException ex => new BadRequestObjectResult(new { message = ex.Message }),
                OverflowException => new BadRequestObjectResult(new { message = "This amount is too large." }),
                InvalidOperationException ex => new ConflictObjectResult(new { message = ex.Message }),
                _ => null
            };
            if (problem is not null)
            {
                result.Result = problem;
                result.ExceptionHandled = true;
            }
        }
        finally
        {
            gate.Release();
        }
    }
}
