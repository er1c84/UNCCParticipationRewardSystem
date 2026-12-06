using GroupOneProject.Domain;

namespace GroupOneProject.Contracts;

/// <summary>
/// Facilitates CRUD operations on a collection of Organization objects
/// </summary>
public interface IOrganizationService
{
    /// <summary>
    /// Adds an organization object to the list of organizations
    /// </summary>
    /// <param name="organization">The organization object being added to the list</param>
    /// <exception cref="ArgumentNullException">Thrown when the given organization is null</exception>
    /// <exception cref="ArgumentException">Thrown when the organization name or id already exists in the collection</exception>
    void AddOrganization(Organization organization);
    
    /// <summary>
    /// Returns a copy list of all organization objects
    /// </summary>
    /// <returns> Returns a copy list of all organization objects</returns>
    IReadOnlyList<Organization> GetAllOrganizations();
    
    /// <summary>
    /// Retrieves a specific organization using a unique identifier
    /// </summary>
    /// <param name="organizationId">The unique global identifier (GUID) of the organization.</param>
    /// <returns>The matching <see cref="Organization"/> object.</returns>
    /// <exception cref="KeyNotFoundException">Thrown when a student with the given Guid is not found.</exception>
    Organization FindOrganization(Guid organizationId);

    /// <summary>
    /// Deletes the Organization object correlated to the organizationId from the collection
    /// </summary>
    /// <param name="organizationId">The unique globally unique identifier (GUID) of the organization.</param>
    /// <exception cref="KeyNotFoundException">Thrown when a student with the given Guid is not found.</exception>
    void RemoveOrganization(Guid organizationId);
}
