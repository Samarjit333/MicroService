using System.ComponentModel.DataAnnotations;

namespace IdentityService.DTOs
{
    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        public string Password { get; set; } = null!;
        public string? IpAddress { get; set; }
    }
}
