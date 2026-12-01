using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

/// <summary>
/// Provides CRUD operations for an in-memory collection of organization members.
/// </summary>
public class OrgMemberService : IOrgMemberService
{
    private readonly List<OrgMember> _organizationMembers;

    public OrgMemberService()
    {
        _organizationMembers = new List<OrgMember>
        {
            new OrgMember(
                Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                "Alex Johnson",
                "volunteers-admin@example.com",
                "password",
                isOrganizationAdmin: true
            ),

            new OrgMember(
                Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                "Sarah Williams",
                "career-member@example.com",
                "password"
            )
        };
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
