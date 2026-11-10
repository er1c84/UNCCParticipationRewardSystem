using System.Net.Mail;
using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service.Registration;

// Pattern reference and implementation assistance:
// see RegistrationHandler.cs.

internal sealed class StudentIdHandler : RegistrationHandler
{
    public override Student Handle(StudentRegistrationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.StudentId <= 0)
        {
            throw new ArgumentException(
                "Student ID must be a positive integer.");
        }

        return Forward(request);
    }
}

internal sealed class StudentNameHandler : RegistrationHandler
{
    public override Student Handle(StudentRegistrationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException(
                "Student name is required.");
        }

        return Forward(request);
    }
}

internal sealed class UniversityEmailHandler : RegistrationHandler
{
    public override Student Handle(StudentRegistrationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!MailAddress.TryCreate(
                request.Email, out MailAddress? address)
            || !string.Equals(
                address.Address,
                request.Email,
                StringComparison.OrdinalIgnoreCase)
            || !string.Equals(
                address.Host,
                "charlotte.edu",
                StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(address.User))
        {
            throw new ArgumentException(
                "Enter a valid @charlotte.edu email address.");
        }

        return Forward(request);
    }
}

internal sealed class DuplicateStudentHandler : RegistrationHandler
{
    private readonly IStudentService _students;

    public DuplicateStudentHandler(IStudentService students)
    {
        ArgumentNullException.ThrowIfNull(students);
        _students = students;
    }

    public override Student Handle(StudentRegistrationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        bool alreadyExists = _students.GetAllStudents().Any(
            student => student.StudentId == request.StudentId
                || string.Equals(
                    student.Email.Trim(),
                    request.Email,
                    StringComparison.OrdinalIgnoreCase));

        if (alreadyExists)
        {
            throw new ArgumentException(
                "An account with this student ID or email already exists.");
        }

        return Forward(request);
    }
}

internal sealed class CreateStudentHandler : RegistrationHandler
{
    private readonly IStudentService _students;

    public CreateStudentHandler(IStudentService students)
    {
        ArgumentNullException.ThrowIfNull(students);
        _students = students;
    }

    public override Student Handle(StudentRegistrationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        Student student = new Student(
            request.StudentId,
            request.Name,
            request.Email);

        _students.AddStudent(student);

        return student;
    }
}