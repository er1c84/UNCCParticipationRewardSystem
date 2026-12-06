using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

public class OrganizationService : IOrganizationService
{
    internal static readonly Guid VolunteersId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    internal static readonly Guid CareerDevelopmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    internal static readonly Guid ChessClubId = Guid.Parse("b7f8370e-6fc5-49db-ac81-c61bc215c6b9");
    internal static readonly Guid CodeEightId = Guid.Parse("c73f670b-51b6-4c32-ae4b-cff69b42ea1d");

    private readonly List<Organization> _organizations;

    public OrganizationService()
    {
        _organizations =
        [
            new Organization(VolunteersId, "UNCC Volunteers", "volunteers-admin@example.com"),
            new Organization(CareerDevelopmentId, "Career Development", "career-member@example.com"),
            new Organization(ChessClubId, "Chess Club", "checkmate@example.com"),
            new Organization(CodeEightId, "Code Eight", "programming@example.com")
        ];
    }

    public void AddOrganization(Organization organization)
    {
        if (organization == null)
        {
            throw new ArgumentNullException(nameof(organization));
        }
        
        foreach (Organization org in _organizations)
        {
            if (org.OrganizationId == organization.OrganizationId)
            {
                throw new ArgumentException(
                    "An organization with this ID already exists.");
            }
            if (string.Compare(org.Name, organization.Name, StringComparison.OrdinalIgnoreCase) == 0)
            {
                throw new ArgumentException(
                    "An organization with this name already exists.");
            }
        }
        
        _organizations.Add(organization);
    }

    public IReadOnlyList<Organization> GetAllOrganizations()
    {
        return _organizations.AsReadOnly();
    }

    public Organization FindOrganization(Guid organizationId)
    {
        foreach (Organization org in _organizations)
        {
            if (org.OrganizationId == organizationId)
            {
                return org;
            }
        }

        throw new KeyNotFoundException(
            "Organization was not found.");
    }

    public void RemoveOrganization(Guid organizationId)
    {
        Organization student = FindOrganization(organizationId);

        _organizations.Remove(student);
    }
}
