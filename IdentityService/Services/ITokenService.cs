using IdentityService.DTOs;
using IdentityService.Models;

namespace IdentityService.Services
{
    public interface ITokenService
    {
        Task<AuthResponse> GenerateTokensAsync(ApplicationUser user, string ipAddress);
        Task<AuthResponse?> RefreshAsync(string refreshToken, string ipAddress);
        Task<bool> RevokeAsync(string refreshToken, string ipAddress);
    }
}
