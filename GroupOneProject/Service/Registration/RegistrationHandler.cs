using GroupOneProject.Domain;

namespace GroupOneProject.Service.Registration;

// Chain of Responsibility — Gamma et al., pp. 223–232.
// ChatGPT helped develop
// the student-registration handler chain.

internal abstract class RegistrationHandler
{
    private RegistrationHandler? _next;

    public RegistrationHandler SetNext(RegistrationHandler next)
    {
        ArgumentNullException.ThrowIfNull(next);

        _next = next;
        return next;
    }

    public abstract Student Handle(StudentRegistrationRequest request);

    protected Student Forward(StudentRegistrationRequest request)
    {
        if (_next is null)
        {
            throw new InvalidOperationException(
                "Registration chain is incomplete: no account-creation handler.");
        }

        return _next.Handle(request);
    }
}