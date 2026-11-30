using GroupOneProject.Domain;

namespace GroupOneProject.DTO;

public record ParticipationRuleContext(
    Student Student,
    Activity Activity,
    DateTime Timestamp
);