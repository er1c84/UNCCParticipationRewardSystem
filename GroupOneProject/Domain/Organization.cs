namespace GroupOneProject.Domain;

public class Organization
{
    public Guid OrganizationId { get; }
    public string Name { get; }
    public string Email { get; }
    
    /// <summary>
    /// Creates a new valid organization.
    /// </summary>
    /// <param name="organizationId">The organization's unique identifier.</param>
    /// <param name="name">The organization's name.</param>
    /// <param name="email">The organization's email address.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the organization identifier is empty.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="name"/> or <paramref name="email"/> is null.
    /// </exception>
    public Organization(Guid organizationId, string name, string email){
        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException("An organization identifier is required.", nameof(organizationId));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentNullException(nameof(name));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentNullException(nameof(email));
        }

        OrganizationId = organizationId;
        Name = name;
        Email = email;
    }
}