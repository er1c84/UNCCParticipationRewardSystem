using Microsoft.AspNetCore.Identity;

namespace GroupOneProject.Domain;

/// <summary>
/// Represents an organization member in the campus achievement system.
/// </summary>
public class OrgMember
{
    public Guid OrgMemberId { get; }
    
    public Guid OrganizationId { get; }

    public string Name { get; }

    public string Email { get; }
    public bool IsOrganizationAdmin { get; }

    private static readonly PasswordHasher<OrgMember> PasswordHasher = new();
    private readonly string? _passwordHash;

    /// <summary>
    /// Creates a new organization member.
    /// </summary>
    /// <param name="orgMemberId">The organization member's unique identifier.</param>
    /// <param name="organizationId">The corresponding organization's unique identifier.</param>
    /// <param name="name">The organization member's name.</param>
    /// <param name="email">The organization member's email address.</param>
    /// <param name="password">The organization member's password.</param>
    /// <param name="isOrganizationAdmin">Defines if the org member is an admin.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the organization member id or organization id are empty.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when name, email, or password is null.
    /// </exception>
    public OrgMember(Guid orgMemberId, Guid organizationId, string name, string email, string password,
        bool isOrganizationAdmin = false)
        : this(orgMemberId, organizationId, name, email, isOrganizationAdmin)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentNullException(nameof(password));
        }

        _passwordHash = PasswordHasher.HashPassword(this, password);
    }

    /// <summary>Creates a member for the email-only demo sign-in.</summary>
    public OrgMember(Guid orgMemberId, Guid organizationId, string name, string email)
        : this(orgMemberId, organizationId, name, email, false)
    {
    }

    internal static OrgMember RestoreAdmin(Guid orgMemberId, Guid organizationId, string name, string email,
        string passwordHash) =>
        new(orgMemberId, organizationId, name, email, isOrganizationAdmin: true, passwordHash: passwordHash);

    private OrgMember(Guid orgMemberId, Guid organizationId, string name, string email,
        bool isOrganizationAdmin, string? passwordHash = null)
    {
        if (orgMemberId == Guid.Empty)
        {
            throw new ArgumentException("Organization member ID cannot be empty.", nameof(orgMemberId));
        }
        
        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException("Organization ID cannot be empty.", nameof(organizationId));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentNullException(nameof(name));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentNullException(nameof(email));
        }
        
        OrgMemberId = orgMemberId;
        OrganizationId = organizationId;
        Name = name;
        Email = email;
        IsOrganizationAdmin = isOrganizationAdmin;
        _passwordHash = passwordHash;
    }
    
    /// <summary>
    /// Validates a given password against the organization member's password.
    /// </summary>
    /// <param name="password">The password to validate.</param>
    /// <returns>Password verification result.</returns>
    public bool ValidatePassword(string? password)
    {
        return _passwordHash is not null && !string.IsNullOrEmpty(password)
            && PasswordHasher.VerifyHashedPassword(this, _passwordHash, password) != PasswordVerificationResult.Failed;
    }
}
