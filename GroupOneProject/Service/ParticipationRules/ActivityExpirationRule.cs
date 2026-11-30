using GroupOneProject.Contracts;
using GroupOneProject.DTO;

namespace GroupOneProject.Service.ParticipationRules;

public sealed class ActivityExpirationRule : IParticipationRule
{
    public string Name => "ActivityExpirationRule";

    public ParticipationRuleResult Evaluate(
        ParticipationRuleContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.Activity.EndTime < context.Timestamp)
        {
            return ParticipationRuleResult.Failure(
                "This activity has expired.");
        }

        return ParticipationRuleResult.Success();
    }
}