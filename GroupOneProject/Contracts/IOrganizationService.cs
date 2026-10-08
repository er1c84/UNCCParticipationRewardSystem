using GroupOneProject.Domain;

namespace GroupOneProject.Contracts;

/// <summary>
/// Facilitates CRUD operations on a collection of Organization objects
/// </summary>
interface IOrganizationService
{
    /// <summary>
    /// Adds an organization object to the list of organizations
    /// </summary>
    /// <param name="organization">The organization object being added to the list</param>
    /// <exception cref="ArgumentException">Thrown when the organization already exists in the collection</exception>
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
    /// <returns>The matching <see cref="Organization"/> object, or <see langword="null"/> if not found.</returns>
    /// <exception cref="ArgumentException">Thrown when the organizationId is empty.</exception>
    Organization? FindOrganization(Guid organizationId);

    /// <summary>
    /// Deletes the Organization object correlated to the organizationId from the collection
    /// </summary>
    /// <param name="organizationId">The unique globally unique identifier (GUID) of the organization.</param>
    /// <exception cref="ArgumentException">Thrown when the organizationId is empty.</exception>
    void RemoveOrganization(Guid organizationId);
}