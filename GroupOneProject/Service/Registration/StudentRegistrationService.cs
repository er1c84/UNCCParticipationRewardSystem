using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service.Registration;

// Pattern reference and implementation assistance:
// see RegistrationHandler.cs.

internal sealed class StudentRegistrationService
{
    private readonly RegistrationHandler _first;

    public StudentRegistrationService(IStudentService students)
    {
        ArgumentNullException.ThrowIfNull(students);

        _first = new StudentIdHandler();

        _first.SetNext(new StudentNameHandler())
            .SetNext(new UniversityEmailHandler())
            .SetNext(new DuplicateStudentHandler(students))
            .SetNext(new CreateStudentHandler(students));
    }

    public Student Register(StudentRegistrationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return _first.Handle(request);
    }
}