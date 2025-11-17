using System.ComponentModel.DataAnnotations;

namespace IdentityService.DTOs
{
    public class RegisterRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
        public string? DisplayName { get; set; }
    }
}
