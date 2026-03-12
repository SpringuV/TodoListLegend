using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Core.Constants;
using Domain.Extensions;
using Domain.Interfaces.ServiceInterface;
using Infrastructure.Authorization;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services
{
    public class IdentityTokenClaimService : ITokenClaimsService
    {
        private readonly AppIdentityDbContext _dbContext;

        public IdentityTokenClaimService(AppIdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ValidateUser đã chứa sẵn Id, UserName và Roles từ UserAuthService
        // → không cần FindByName hay GetRoles thêm lần nào nữa
        public async Task<TokenResult> GetTokenAsync(ValidateUser user)
        {
            var accessToken = BuildAccessToken(user.Id, user.UserName, user.Roles);
            var refreshToken = await CreateRefreshTokenAsync(user.Id);
            return new TokenResult(accessToken, refreshToken);
        }

        public async Task<TokenResult?> RefreshAsync(string refreshToken)
        {
            // ThenInclude load roles cùng 1 query → không cần GetRolesAsync riêng
            var stored = await _dbContext.RefreshTokens
                .Include(t => t.User)
                    .ThenInclude(u => u.UserRoles)
                .SingleOrDefaultAsync(t => t.Token == refreshToken);

            if (stored is null || stored.IsRevoked || stored.ExpiresAt < DateTime.UtcNow)
                return null;

            // Revoke token cũ (rotation: mỗi lần refresh sẽ cấp token mới, token cũ bị hủy)
            stored.IsRevoked = true;

            // Lấy role names từ UserRoles đã include sẵn → không cần query DB thêm
            var roleIds = stored.User.UserRoles.Select(ur => ur.RoleId).ToList();
            var roleNames = await _dbContext.Roles
                .Where(r => roleIds.Contains(r.Id))
                .Select(r => r.Name!)
                .ToListAsync();

            var accessToken = BuildAccessToken(stored.UserId, stored.User.UserName!, roleNames.AsReadOnly());
            var newRefreshToken = await CreateRefreshTokenAsync(stored.UserId);

            await _dbContext.SaveChangesAsync();

            return new TokenResult(accessToken, newRefreshToken);
        }

        public async Task RevokeAsync(string refreshToken)
        {
            var stored = await _dbContext.RefreshTokens
                .SingleOrDefaultAsync(t => t.Token == refreshToken);

            if (stored is not null && !stored.IsRevoked)
            {
                stored.IsRevoked = true;
                await _dbContext.SaveChangesAsync();
            }
        }

        // ── Private helpers ──────────────────────────────────────────────

        // sync vì roles đã được load sẵn từ ValidateUser, không cần GetRolesAsync → không cần async
        private string BuildAccessToken(string userId, string userName, IReadOnlyList<string> roles)
        {
            var key = Encoding.ASCII.GetBytes(AuthorizationConstants.JWT_SECRET_KEY);

            // "sub" (subject) = chuẩn JWT, lưu userId → dùng để identify user trong DB
            // "name"          = userName, khớp với NameClaimType = "name" trong TokenValidationParameters
            //                   → User.Identity.Name sẽ trả về đúng userName
            // "role"          = khớp với RoleClaimType = "role" → [Authorize(Roles=...)] hoạt động
            var claims = new List<Claim>
            {
                new("sub", userId),
                new("name", userName)
            };
            foreach (var role in roles)
                claims.Add(new Claim("role", role));

            var now = DateTime.Now.TodayInVietName();
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = Constants.JWT_ISSUER,
                Subject = new ClaimsIdentity(claims),
                Expires = now.AddHours(Constants.TOKEN_EXPIRE_HOURS),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var handler = new JwtSecurityTokenHandler();
            return handler.WriteToken(handler.CreateToken(descriptor));
        }

        private async Task<string> CreateRefreshTokenAsync(string userId)
        {
            // Token ngẫu nhiên 64 bytes — Base64URL (không có +, /, = → an toàn trong cookie/URL)
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');

            _dbContext.RefreshTokens.Add(new RefreshToken
            {
                Token = token,
                UserId = userId,
                ExpiresAt = DateTime.UtcNow.AddDays(Constants.REFRESH_TOKEN_EXPIRE_DAYS),
                IsRevoked = false,
                CreatedAt = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync();
            return token;
        }
    }
}
