using GroupOneProject.DTO;

namespace GroupOneProject.Contracts;

public interface IAuthenticationService
{
    LoginResponse? Authenticate(string email);
}