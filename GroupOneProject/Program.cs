using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Service;
using GroupOneProject.Service.Authentication;

namespace GroupOneProject;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();

        // Students
        builder.Services.AddSingleton<IStudentService, StudentService>();
        
        builder.Services.AddSingleton<IOrgMemberService, OrgMemberService>();
        
        builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();

        // Participation
        builder.Services.AddSingleton<ParticipationRecordService>();

        builder.Services.AddSingleton<IParticipationService>(
            provider => provider.GetRequiredService<ParticipationRecordService>());

        builder.Services.AddSingleton<IStudentDashboardService>(
            provider => provider.GetRequiredService<ParticipationRecordService>());

        // Events and Activities
        builder.Services.AddSingleton<EventService>();

        builder.Services.AddSingleton<IEventManager>(
            provider => provider.GetRequiredService<EventService>());

        builder.Services.AddSingleton<IActivityManager>(
            provider => provider.GetRequiredService<EventService>());
        
        // Remaining services go here
        
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("ReactFrontend", policy =>
            {
                policy.WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        var app = builder.Build();
        
        app.UseCors("ReactFrontend");

        app.MapControllers();

        app.Run();
        
    }
}