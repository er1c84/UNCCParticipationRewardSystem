using GroupOneProject.Contracts;
using GroupOneProject.DTO;


namespace GroupOneProject.Service.ParticipationRules;

public sealed class NoDuplicateActivityRule : IParticipationRule
{
    public string Name => "NoDuplicateActivityRule";
    
    private readonly IParticipationService _participationService;

    public NoDuplicateActivityRule(
        IParticipationService participationService)
    {
        ArgumentNullException.ThrowIfNull(participationService);
        _participationService = participationService;
    }

    public ParticipationRuleResult Evaluate(
        ParticipationRuleContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        bool alreadyCompleted = _participationService.GetAll()
            .Any(record =>
                record.Student.StudentId == context.Student.StudentId &&
                record.Activity.ActivityId == context.Activity.ActivityId);

        if (alreadyCompleted)
        {
            return ParticipationRuleResult.Failure(
                "Student has already completed this activity.");
        }

        return ParticipationRuleResult.Success();
    }
}