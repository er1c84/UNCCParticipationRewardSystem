using System.ComponentModel.DataAnnotations;

namespace GroupOneProject.DTO;

public record LoginRequest(string Email, [StringLength(128)] string? Password = null);
