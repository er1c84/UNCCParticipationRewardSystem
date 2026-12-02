using GroupOneProject.Contracts;
using GroupOneProject.Controllers;
using GroupOneProject.Service;
using GroupOneProject.Service.Authentication;
using GroupOneProject.Service.Registration;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;

namespace GroupOneProject;

public class Program
{
    public static void Main(string[] args)
    {
        var startedAt = DateTime.Now;
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers(options => options.Filters.Add(new InMemoryRequestFilter()));

        // Sessions expire with the in-memory accounts when the demo restarts.
        builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "campus.session";
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
            });
        builder.Services.AddAuthorization(options => options.AddPolicy(CampusController.AdminPolicy,
            policy => policy.RequireRole("OrgMember").RequireClaim(CampusController.AdminPolicy, "true")));

        builder.Services.AddSingleton<IStudentService, StudentService>();
        builder.Services.AddSingleton<IOrganizationService, OrganizationService>();
        builder.Services.AddSingleton<IOrgMemberService, OrgMemberService>();
        builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();
        builder.Services.AddSingleton<StudentRegistrationService>();
        builder.Services.AddSingleton<ParticipationRecordService>();
        builder.Services.AddSingleton<IParticipationService>(p => p.GetRequiredService<ParticipationRecordService>());
        builder.Services.AddSingleton<IStudentDashboardService>(p => p.GetRequiredService<ParticipationRecordService>());
        builder.Services.AddSingleton(services =>
            new EventService(services.GetRequiredService<IParticipationService>(), startedAt));
        builder.Services.AddSingleton<IEventManager>(p => p.GetRequiredService<EventService>());
        builder.Services.AddSingleton<IActivityManager>(p => p.GetRequiredService<EventService>());
        builder.Services.AddSingleton<RecordParticipation>();
        builder.Services.AddSingleton<IRewardService, RewardService>();
        builder.Services.AddSingleton<EmailService>();
        builder.Services.AddSingleton<RewardFulfiller>();
        builder.Services.AddSingleton<RewardClaimCoordinator>();

        builder.Services.AddCors(options => options.AddPolicy("ReactFrontend", policy =>
            policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
        var app = builder.Build();
        app.UseCors("ReactFrontend");
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}
