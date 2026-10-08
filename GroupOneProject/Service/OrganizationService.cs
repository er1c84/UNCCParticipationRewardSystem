using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

public class OrganizationService : IOrganizationService
{
    private readonly List<Organization> _organizations;

    public OrganizationService()
    {
        _organizations = new List<Organization>();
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
        }
        
        _organizations.Add(organization);
    }

    public IReadOnlyList<Organization> GetAllOrganizations()
    {
        return _organizations.AsReadOnly();
    }

    public Organization? FindOrganization(Guid organizationId)
    {
        foreach (Organization org in _organizations)
        {
            if (org.OrganizationId == organizationId)
            {
                return org;
            }
        }

        return null;
    }

    public void RemoveOrganization(Guid organizationId)
    {
        Organization? student = FindOrganization(organizationId);

        if (student == null)
        {
            throw new KeyNotFoundException(
                "Organization was not found.");
        }

        _organizations.Remove(student);
    }
}