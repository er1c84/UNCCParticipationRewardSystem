using GroupOneProject.Domain;

namespace GroupOneProject.Contracts;

/// <summary>
/// Facilitates CRUD operations on a collection of OrgMember objects
/// </summary>
public interface IOrgMemberService
{
    /// <summary>
    /// Adds a OrgMember object to the list of OrgMembers
    /// </summary>
    /// <param name="orgMember">The OrgMember object being added to the list</param>
    /// <exception cref="ArgumentException">Thrown when the OrgMember already exists in the collection</exception>
    void AddOrgMember(OrgMember orgMember);
    
    /// <summary>
    /// Returns a copy list of all OrgMember objects
    /// </summary>
    /// <returns> Returns a copy list of all OrgMember objects</returns>
    IReadOnlyList<OrgMember> GetAllOrgMembers();
    
    /// <summary>
    /// Retrieves a specific OrgMember using a unique identifier
    /// </summary>
    /// <param name="orgMemberId">The unique OrgMember identifier.</param>
    /// <returns>The matching <see cref="OrgMember"/> object.</returns>
    /// <exception cref="KeyNotFoundException">Thrown when a OrgMember with the given Guid is not found.</exception>
    OrgMember FindOrgMember(Guid orgMemberId);

    /// <summary>
    /// Deletes the OrgMember object correlated to the OrgMemberId from the collection
    /// </summary>
    /// <param name="orgMemberId">The unique OrgMember identifier.</param>
    /// <exception cref="KeyNotFoundException">Thrown when a OrgMember with the given Guid is not found.</exception>
    void RemoveOrgMember(Guid orgMemberId);
}