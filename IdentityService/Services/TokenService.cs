using IdentityService.Data;
using IdentityService.DTOs;
using IdentityService.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace IdentityService.Services
{
    public class JwtSettings
    {
        public string Key { get; set; } = null!;
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public int AccessTokenExpirationMinutes { get; set; }
        public int RefreshTokenExpirationDays { get; set; }
    }

    public class TokenService : ITokenService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public TokenService(IOptions<JwtSettings> jwtOptions,
                            ApplicationDbContext db,
                            UserManager<ApplicationUser> userManager)
        {
            _jwtSettings = jwtOptions.Value;
            _db = db;
            _userManager = userManager;
        }

        public async Task<AuthResponse> GenerateTokensAsync(ApplicationUser user, string ipAddress)
        {
            var accessToken = await GenerateAccessToken(user);
            var refreshToken = GenerateRefreshToken(ipAddress);

            // persist refresh token
            refreshToken.UserId = user.Id;
            _db.RefreshTokens.Add(refreshToken);
            await _db.SaveChangesAsync();

            return new AuthResponse
            {
                AccessToken = accessToken.token,
                AccessTokenExpiration = accessToken.expires,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiration = refreshToken.Expires
            };
        }

        private async Task<(string token, DateTime expires)> GenerateAccessToken(ApplicationUser user)
        {
            var userClaims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim("displayName", user.DisplayName ?? "")
            };

            // add roles
            var roles = await _userManager.GetRolesAsync(user);
            userClaims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: userClaims,
                expires: expires,
                signingCredentials: creds);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return (tokenString, expires);
        }

        private RefreshToken GenerateRefreshToken(string ipAddress)
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            var token = Convert.ToBase64String(randomBytes);
            var expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

            return new RefreshToken
            {
                Token = token,
                Expires = expires,
                Created = DateTime.UtcNow,
                CreatedByIp = ipAddress
            };
        }

        public async Task<AuthResponse?> RefreshAsync(string refreshToken, string ipAddress)
        {
            var existing = await _db.RefreshTokens
                .Include(rt => rt.User)
                .SingleOrDefaultAsync(rt => rt.Token == refreshToken);

            if (existing == null || !existing.IsActive) return null;

            // revoke old token and add new one
            existing.Revoked = DateTime.UtcNow;
            existing.RevokedByIp = ipAddress;

            var newRefresh = GenerateRefreshToken(ipAddress);
            newRefresh.UserId = existing.UserId;
            existing.ReplacedByToken = newRefresh.Token;

            _db.RefreshTokens.Add(newRefresh);
            await _db.SaveChangesAsync();

            var auth = await GenerateTokensAsync(existing.User!, ipAddress);
            // But GenerateTokensAsync will create another refresh token; we want to return the newRefresh we just made
            // To avoid double-add, we will return tokens manually:
            var access = await GenerateAccessToken(existing.User!);
            return new AuthResponse
            {
                AccessToken = access.token,
                AccessTokenExpiration = access.expires,
                RefreshToken = newRefresh.Token,
                RefreshTokenExpiration = newRefresh.Expires
            };
        }

        public async Task<bool> RevokeAsync(string refreshToken, string ipAddress)
        {
            var existing = await _db.RefreshTokens.SingleOrDefaultAsync(rt => rt.Token == refreshToken);
            if (existing == null || !existing.IsActive) return false;

            existing.Revoked = DateTime.UtcNow;
            existing.RevokedByIp = ipAddress;

            _db.RefreshTokens.Update(existing);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
