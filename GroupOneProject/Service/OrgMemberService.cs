using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

/// <summary>
/// Provides CRUD operations for an in-memory collection of organization members.
/// </summary>
public class OrgMemberService : IOrgMemberService
{
    private readonly List<OrgMember> _organizationMembers;

    public OrgMemberService(IConfiguration? configuration = null)
    {
        _organizationMembers = new List<OrgMember>();
        var password = configuration?["Demo:OrganizationPassword"];
        if (string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        _organizationMembers.AddRange(
        [
            new OrgMember(
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                OrganizationService.VolunteersId,
                "Volunteers Admin",
                "volunteers-admin@example.com",
                password,
                isOrganizationAdmin: true
            ),
            new OrgMember(
                Guid.Parse("22222222-2222-2222-2222-222222222222"),
                OrganizationService.CareerDevelopmentId,
                "Career Development Demo Member",
                "career-member@example.com",
                password
            ),
            new OrgMember(
                Guid.Parse("33333333-3333-3333-3333-333333333333"),
                OrganizationService.CareerDevelopmentId,
                "Career Development Admin",
                "career.admin@example.com",
                password,
                isOrganizationAdmin: true
            ),
            new OrgMember(
                Guid.Parse("44444444-4444-4444-4444-444444444444"),
                OrganizationService.ChessClubId,
                "Chess Club Admin",
                "checkmate@example.com",
                password,
                isOrganizationAdmin: true
            ),
            new OrgMember(
                Guid.Parse("55555555-5555-5555-5555-555555555555"),
                OrganizationService.CodeEightId,
                "Code Eight Admin",
                "programming@example.com",
                password,
                isOrganizationAdmin: true
            )
        ]);
    }

    public void AddOrgMember(OrgMember orgMember)
    {
        if (orgMember == null)
        {
            throw new ArgumentNullException(nameof(orgMember));
        }

        foreach (OrgMember om in _organizationMembers)
        {
            if (om.OrgMemberId == orgMember.OrgMemberId)
            {
                throw new ArgumentException(
                    "An organization member with this ID already exists.");
            }
        }
        bool emailAlreadyExists = _organizationMembers.Any(existing =>
            string.Equals(
                existing.Email.Trim(),
                orgMember.Email.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (emailAlreadyExists)
        {
            throw new ArgumentException(
                "An organization member with this email already exists.");
        }

        _organizationMembers.Add(orgMember);
    }
    

    public IReadOnlyList<OrgMember> GetAllOrgMembers()
    {
        return _organizationMembers.AsReadOnly();
    }

    public OrgMember FindOrgMember(Guid orgMemberId)
    {
        foreach (OrgMember om in _organizationMembers)
        {
            if (om.OrgMemberId == orgMemberId)
            {
                return om;
            }
        }

        throw new KeyNotFoundException(
            "Organization member not found.");
    }

    public void RemoveOrgMember(Guid orgMemberId)
    {
        OrgMember om = FindOrgMember(orgMemberId);

        _organizationMembers.Remove(om);
    }
}
