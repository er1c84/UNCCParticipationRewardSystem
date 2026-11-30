namespace GroupOneProject.Contracts;

public class ParticipationRuleResult
{
    public bool IsValid { get; }
    public string? FailureReason { get; }

    private ParticipationRuleResult(bool isValid, string? reason)
    {
        IsValid = isValid;
        FailureReason = reason;
    }

    public static ParticipationRuleResult Success()
    {
        return new ParticipationRuleResult(true, null);
    }

    public static ParticipationRuleResult Failure(string reason)
    {
        return new ParticipationRuleResult(false, reason);
    }
}