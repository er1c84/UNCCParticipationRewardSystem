namespace GroupOneProject.DTO;

public record LoginResponse(
    string UserId,
    string Name,
    string Email,
    string Role,
    Guid? OrganizationId,
    bool IsOrganizationAdmin = false,
    string? OrganizationName = null
);
