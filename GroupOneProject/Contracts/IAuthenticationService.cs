using GroupOneProject.DTO;

namespace GroupOneProject.Contracts;

public interface IAuthenticationService
{
    LoginResponse? FindAccount(string email);
    LoginResponse? Authenticate(string email, string? password);
}
