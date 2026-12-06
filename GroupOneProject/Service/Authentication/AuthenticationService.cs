using GroupOneProject.Contracts;
using GroupOneProject.DTO;

namespace GroupOneProject.Service.Authentication;

public class AuthenticationService : IAuthenticationService
{
    private readonly IStudentService _studentService;
    private readonly IOrgMemberService _orgMemberService;
    private readonly IOrganizationService _organizations;

    public AuthenticationService(
        IStudentService studentService,
        IOrgMemberService orgMemberService,
        IOrganizationService organizations)
    {
        _studentService = studentService;
        _orgMemberService = orgMemberService;
        _organizations = organizations;
    }

    public LoginResponse? Authenticate(string email, string? password)
    {
        var account = FindAccount(email);
        if (account is null) return null;
        if (account.Role.Equals("Student")) return account;

        var orgMember = _orgMemberService.FindOrgMember(Guid.Parse(account.UserId));
        return orgMember.ValidatePassword(password) ? account : null;
    }

    public LoginResponse? FindAccount(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        email = email.Trim();

        var student = _studentService.GetAllStudents()
            .FirstOrDefault(s =>
                s.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        if (student != null)
        {
            return new LoginResponse(
                student.StudentId.ToString(),
                student.Name,
                student.Email,
                "Student",
                null
            );
        }

        var orgMember = _orgMemberService.GetAllOrgMembers()
            .FirstOrDefault(m =>
                m.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        if (orgMember != null)
        {
            return new LoginResponse(
                orgMember.OrgMemberId.ToString(),
                orgMember.Name,
                orgMember.Email,
                "OrgMember",
                orgMember.OrganizationId,
                orgMember.IsOrganizationAdmin,
                _organizations.FindOrganization(orgMember.OrganizationId).Name
            );
        }

        return null;
    }
}
