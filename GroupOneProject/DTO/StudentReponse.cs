namespace GroupOneProject.DTO;

public record StudentResponse(
    int StudentId,
    string Name,
    string Email,
    int Points
);