using GroupOneProject.Domain;
using GroupOneProject.DTO;


namespace GroupOneProject.Contracts;

public interface IParticipationRule
{
    string Name { get; }
    ParticipationRuleResult Evaluate(ParticipationRuleContext context);
}