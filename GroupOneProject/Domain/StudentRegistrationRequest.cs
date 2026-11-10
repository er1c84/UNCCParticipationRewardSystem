namespace GroupOneProject.Domain;

/// <summary>
/// Holds submitted registration information and trims surrounding spaces.
/// </summary>
public class StudentRegistrationRequest
{
    public int StudentId { get; }

    public string Name { get; }

    public string Email { get; }

    public StudentRegistrationRequest(
        int studentId,
        string name,
        string email)
    {
        StudentId = studentId;
        Name = name?.Trim() ?? string.Empty;
        Email = email?.Trim() ?? string.Empty;
    }
}