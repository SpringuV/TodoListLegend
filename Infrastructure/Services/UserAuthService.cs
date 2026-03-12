using Domain.Interfaces.ServiceInterface;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services
{
    /// <summary>
    /// Triển khai IUserAuthService dùng ASP.NET Identity (UserManager).
    /// Tách logic xác thực user ra khỏi IdentityTokenClaimService để đúng Single Responsibility.
    /// </summary>
    public class UserAuthService : IUserAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserAuthService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        // Dùng CheckPasswordAsync thay vì PasswordSignInAsync để tránh tạo Identity.Application cookie.
        // PasswordSignInAsync tự động tạo session cookie (Identity.Application) song song với JWT,
        // gây ra tình trạng xác thực "ẩn" qua cookie mà không cần JWT → không nhất quán với thiết kế.
        public async Task<ValidateUser?> ValidateCredentialsAsync(string userName, string password)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null || !await _userManager.CheckPasswordAsync(user, password))
                return null;

            // Load roles ngay tại đây để tránh query DB lần 2 khi BuildAccessToken
            var roles = await _userManager.GetRolesAsync(user);
            return new ValidateUser(user.Id, user.UserName!, roles.ToList().AsReadOnly());
        }
    }
}
